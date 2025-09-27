using KvizWebServer.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

public class QuizHubDbContextFactory : IDesignTimeDbContextFactory<QuizHubDbContext>
{
    public QuizHubDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                                                      .AddJsonFile("appsettings.json")
                                                      .Build();

        var connectionString = configuration.GetConnectionString("webprojekat");

        var optionsBuilder = new DbContextOptionsBuilder<QuizHubDbContext>();

        optionsBuilder.UseMySql(
                        connectionString,
                        ServerVersion.AutoDetect(connectionString)
        );

        return new QuizHubDbContext(optionsBuilder.Options);
    }
}