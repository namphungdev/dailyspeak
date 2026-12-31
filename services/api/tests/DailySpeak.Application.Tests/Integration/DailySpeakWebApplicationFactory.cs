using DailySpeak.Infra.Data;
using DailySpeak.Infra.Data.Seeding;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace DailySpeak.Application.Tests.Integration;

[CollectionDefinition("IntegrationTests")]
public class IntegrationTestCollection : ICollectionFixture<DailySpeakWebApplicationFactory>
{
}

public class DailySpeakWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string DefaultLocalTestConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=DailySpeak_Test;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("TEST_DB_CONNECTION_STRING")
            ?? DefaultLocalTestConnectionString;

        var dbPass = Environment.GetEnvironmentVariable("TEST_DB_PASSWORD");
        if (!string.IsNullOrEmpty(dbPass))
        {
            var csBuilder = new SqlConnectionStringBuilder(connectionString);
            csBuilder["Password"] = dbPass;
            connectionString = csBuilder.ConnectionString;
        }

        builder.UseEnvironment("Testing");
        builder.UseSetting("Database:Provider", "MSSQL");
        builder.UseSetting("Database:SeedCurriculum", "true");
        builder.UseSetting("ConnectionStrings:Default", connectionString);
        builder.UseSetting("Jwt:Issuer", "DailySpeak.Test");
        builder.UseSetting("Jwt:Audience", "DailySpeak.Test");
        builder.UseSetting("Jwt:AccessKey", "DailySpeakTestAccessKey_AtLeast32CharsLong!");
        builder.UseSetting("Jwt:RefreshKey", "DailySpeakTestRefreshKey_AtLeast32CharsLong!");
    }

    public async Task VerifyIdempotentDoubleSeedingAsync()
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await CurriculumSeeder.SeedAsync(dbContext);
        await TestingFixtureSeeder.SeedAsync(dbContext);
    }
}
