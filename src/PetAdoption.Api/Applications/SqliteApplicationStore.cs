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
                applications.Add(new AdoptionApplication(
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    DateTimeOffset.ParseExact(reader.GetString(4), "O", CultureInfo.InvariantCulture))
                {
                    Status = reader.GetString(5)
                });
            }

            return applications;
        }
    }

    public void Add(AdoptionApplication application)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO AdoptionApplications (Id, AnimalId, ContactEmail, Reason, SubmittedAt, Status)
            VALUES ($id, $animalId, $contactEmail, $reason, $submittedAt, $status);
            """;
        command.Parameters.AddWithValue("$id", application.Id);
        command.Parameters.AddWithValue("$animalId", application.AnimalId);
        command.Parameters.AddWithValue("$contactEmail", application.ContactEmail);
        command.Parameters.AddWithValue("$reason", application.Reason);
        command.Parameters.AddWithValue("$submittedAt", application.SubmittedAt.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$status", application.Status);
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        try
        {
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
