using System.Diagnostics;
using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PetAdoption.Api.Animals;
using PetAdoption.Core.Animals;
using Xunit.Abstractions;

namespace PetAdoption.Tests.Animals;

/// <summary>
/// ANM-NFR-01 (PET-7): with 100 synthetic animals, after one unmeasured
/// warm-up request, at least 95 of 100 sequential GET /api/animals requests
/// succeed within 2 seconds each. Writes count, median, p95 and max.
/// </summary>
[Trait("Category", "NFR")]
public class AnimalListPerformanceTests(ITestOutputHelper output)
{
    private const int AnimalCount = 100;
    private const int RequestCount = 100;
    private const int RequiredWithinLimit = 95;
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(2);

    [Fact]
    public async Task AnimalList_With100Animals_95Of100RequestsSucceedWithin2Seconds()
    {
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
                builder.UseSetting(AnimalSeedData.SeedSettingKey, "false"));
        var service = factory.Services.GetRequiredService<AnimalService>();
        for (var i = 1; i <= AnimalCount; i++)
        {
            await service.CreateAsync(
                $"Test Animal {i:000}",
                i % 2 == 0 ? "Dog" : "Cat",
                i % 15,
                "Fake animal for the ANM-NFR-01 timing run.");
        }

        using var client = factory.CreateClient();
        using (var warmUp = await client.GetAsync("/api/animals"))
        {
            warmUp.EnsureSuccessStatusCode();
        }

        var durations = new List<TimeSpan>(RequestCount);
        var withinLimit = 0;
        for (var i = 0; i < RequestCount; i++)
        {
            var started = Stopwatch.GetTimestamp();
            using var response = await client.GetAsync("/api/animals");
            var body = await response.Content.ReadAsStringAsync();
            var elapsed = Stopwatch.GetElapsedTime(started);
            durations.Add(elapsed);
            if (response.StatusCode == HttpStatusCode.OK
                && body.StartsWith('[')
                && elapsed <= Limit)
            {
                withinLimit++;
            }
        }

        var sorted = durations.Order().ToArray();
        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"ANM-NFR-01: {withinLimit}/{RequestCount} OK within {Limit.TotalSeconds:0} s; " +
            $"median {Percentile(sorted, 50):0.00} ms, p95 {Percentile(sorted, 95):0.00} ms, " +
            $"max {sorted[^1].TotalMilliseconds:0.00} ms ({AnimalCount} animals, 1 warm-up)"));

        Assert.True(
            withinLimit >= RequiredWithinLimit,
            $"Only {withinLimit} of {RequestCount} requests succeeded within {Limit.TotalSeconds} s.");
    }

    private static double Percentile(TimeSpan[] sorted, int percentile)
    {
        var index = (int)Math.Ceiling(percentile / 100.0 * sorted.Length) - 1;
        return sorted[Math.Clamp(index, 0, sorted.Length - 1)].TotalMilliseconds;
    }
}
