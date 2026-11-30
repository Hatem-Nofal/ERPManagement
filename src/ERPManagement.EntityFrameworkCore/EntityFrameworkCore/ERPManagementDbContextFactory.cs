using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ERPManagement.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class ERPManagementDbContextFactory : IDesignTimeDbContextFactory<ERPManagementDbContext>
{
    public ERPManagementDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        ERPManagementEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<ERPManagementDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new ERPManagementDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ERPManagement.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
