using System.Globalization;
using Microsoft.Data.Sqlite;
using PetAdoption.Core.Applications;

namespace PetAdoption.Api.Applications;

internal sealed class SqliteApplicationStore : IApplicationStore
{
    private readonly string connectionString;

    public SqliteApplicationStore(string databasePath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Pooling = false
        }.ToString();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS AdoptionApplications (
                Id TEXT NOT NULL PRIMARY KEY,
                AnimalId TEXT NOT NULL,
                ContactEmail TEXT NOT NULL,
                Reason TEXT NOT NULL,
                SubmittedAt TEXT NOT NULL,
                Status TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    public IReadOnlyCollection<AdoptionApplication> Applications
    {
        get
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, AnimalId, ContactEmail, Reason, SubmittedAt, Status
                FROM AdoptionApplications;
                """;

            using var reader = command.ExecuteReader();
            var applications = new List<AdoptionApplication>();
            while (reader.Read())
            {
                applications.Add(ReadApplication(reader));
            }

            return applications;
        }
    }

    public AdoptionApplication? Get(Guid id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, AnimalId, ContactEmail, Reason, SubmittedAt, Status
            FROM AdoptionApplications
            WHERE Id = $id;
            """;
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadApplication(reader) : null;
    }

    public bool TryUpdateStatus(AdoptionApplication application, string target)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE AdoptionApplications SET Status = $target
            WHERE Id = $id AND Status = $expected;
            """;
        command.Parameters.AddWithValue("$id", application.Id);
        command.Parameters.AddWithValue("$expected", application.Status);
        command.Parameters.AddWithValue("$target", target);
        return command.ExecuteNonQuery() == 1;
    }

    public bool TryAdd(AdoptionApplication application)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        // SQLite serializes the duplicate check and insert as one write statement.
        command.CommandText = """
            INSERT INTO AdoptionApplications (Id, AnimalId, ContactEmail, Reason, SubmittedAt, Status)
            SELECT $id, $animalId, $contactEmail, $reason, $submittedAt, $status
            WHERE $status NOT IN ($submitted, $underReview)
               OR NOT EXISTS (
                   SELECT 1
                   FROM AdoptionApplications
                   WHERE AnimalId = $animalId COLLATE NOCASE
                     AND ContactEmail = $contactEmail COLLATE APPLICANT_EMAIL
                     AND Status IN ($submitted, $underReview)
               );
            """;
        command.Parameters.AddWithValue("$id", application.Id);
        command.Parameters.AddWithValue("$animalId", application.AnimalId);
        command.Parameters.AddWithValue("$contactEmail", application.ContactEmail);
        command.Parameters.AddWithValue("$reason", application.Reason);
        command.Parameters.AddWithValue("$submittedAt", application.SubmittedAt.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$status", application.Status);
        command.Parameters.AddWithValue("$submitted", ApplicationStatus.Submitted);
        command.Parameters.AddWithValue("$underReview", ApplicationStatus.UnderReview);
        return command.ExecuteNonQuery() == 1;
    }

    private static AdoptionApplication ReadApplication(SqliteDataReader reader) => new(
        reader.GetGuid(0),
        reader.GetGuid(1),
        reader.GetString(2),
        reader.GetString(3),
        DateTimeOffset.ParseExact(reader.GetString(4), "O", CultureInfo.InvariantCulture))
    {
        Status = reader.GetString(5)
    };

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        try
        {
            connection.CreateCollation("APPLICANT_EMAIL", (left, right) =>
                string.Compare(left, right, StringComparison.OrdinalIgnoreCase));
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
