// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using NUnit.Framework;
using Testcontainers.MariaDb;

namespace Microting.EformAngularFrontendBase.Tests;

[TestFixture]
public abstract class DbTestFixture
{
#pragma warning disable NUnit1032
    private readonly MariaDbContainer _mariadbTestcontainer = new MariaDbBuilder()
        .WithDatabase("eform-angular-test")
        .WithUsername("root")
        .WithPassword("secretpassword")
        .WithImage("mariadb:10.8")
        .Build();
#pragma warning restore NUnit1032

    protected BaseDbContext DbContext;
    protected string ConnectionString;

    private BaseDbContext GetContext(string connectionStr)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BaseDbContext>();
        optionsBuilder.UseMySql(connectionStr, new MariaDbServerVersion(
            ServerVersion.AutoDetect(connectionStr)));
        
        var dbContext = new BaseDbContext(optionsBuilder.Options);
        dbContext.Database.Migrate();
        
        return dbContext;
    }

    [SetUp]
    public async Task Setup()
    {
        Console.WriteLine($"{DateTime.Now} : Starting MariaDb Container...");
        await _mariadbTestcontainer.StartAsync();
        Console.WriteLine($"{DateTime.Now} : Started MariaDb Container");
        
        ConnectionString = _mariadbTestcontainer.GetConnectionString();
        DbContext = GetContext(ConnectionString);
        DbContext.Database.SetCommandTimeout(300);

        await DoSetup();
    }

    [TearDown]
    public async Task TearDown()
    {
        Console.WriteLine($"{DateTime.Now} : TearDown...");
        await ClearDb();
        await DbContext.DisposeAsync();
        await _mariadbTestcontainer.StopAsync();
    }

    private async Task ClearDb()
    {
        Console.WriteLine($"{DateTime.Now} : ClearDb...");
        
        // Clear all tables in reverse order of dependencies
        var tableNames = new[]
        {
            "MenuItemTranslations",
            "MenuTemplateTranslations",
            "MenuItemSecurityGroups",
            "MenuTemplatePermissions",
            "MenuItems",
            "MenuTemplates",
            "CasePostEmailRecipients",
            "CasePostEmailTags",
            "CasePosts",
            "EmailTagRecipients",
            "EmailRecipients",
            "EmailTags",
            "EformReportDataItems",
            "EformReportElements",
            "EformReports",
            "EformPermissions",
            "EformInGroups",
            "GroupPermissions",
            "SecurityGroupUsers",
            "SecurityGroups",
            "Permissions",
            "PermissionTypes",
            "SavedTags",
            "EformPlugins",
            "ConfigurationValues",
            "AspNetUsers"
        };

        foreach (var tableName in tableNames)
        {
            try
            {
                await DbContext.Database.ExecuteSqlRawAsync(
                    $"SET FOREIGN_KEY_CHECKS = 0; TRUNCATE TABLE `{tableName}`; SET FOREIGN_KEY_CHECKS = 1;");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not truncate {tableName}: {ex.Message}");
            }
        }
    }

#pragma warning disable 1998
    public virtual async Task DoSetup()
    {
    }
#pragma warning restore 1998
}
