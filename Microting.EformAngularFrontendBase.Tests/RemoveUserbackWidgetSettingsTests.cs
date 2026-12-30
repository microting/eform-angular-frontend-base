// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems;
using NUnit.Framework;

namespace Microting.EformAngularFrontendBase.Tests;

/// <summary>
/// The Userback widget was removed from the product, so its two configuration rows must
/// neither be seeded nor survive a migrate of an existing database.
/// </summary>
[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class RemoveUserbackWidgetSettingsTests : DbTestFixture
{
    private const string MigrationBeforeRemoval = "20260917085145_AddIsActiveToUser";

    private static readonly string[] UserbackKeys =
    {
        "ApplicationSettings:IsUserbackWidgetEnabled",
        "ApplicationSettings:UserbackToken"
    };

    private Task<string[]> UserbackKeysInDb() =>
        DbContext.ConfigurationValues.AsNoTracking()
            .Where(x => UserbackKeys.Contains(x.Id))
            .Select(x => x.Id)
            .ToArrayAsync();

    [Test]
    public void ConfigurationSeed_DoesNotContainUserbackSettings()
    {
        var seededUserbackKeys = ConfigurationSeed.Data
            .Select(x => x.Id)
            .Where(id => id.Contains("Userback"))
            .ToArray();

        Assert.That(seededUserbackKeys, Is.Empty);
    }

    [Test]
    public async Task Migrate_RemovesUserbackSettingsFromAnExistingDatabase()
    {
        var migrator = DbContext.GetService<IMigrator>();

        // Arrange - step back to the schema an existing installation has today
        await migrator.MigrateAsync(MigrationBeforeRemoval);
        Assert.That(await UserbackKeysInDb(), Is.EquivalentTo(UserbackKeys),
            "Down should restore both rows");

        var restoredToken = await DbContext.ConfigurationValues.AsNoTracking()
            .SingleAsync(x => x.Id == "ApplicationSettings:UserbackToken");
        Assert.That(restoredToken.Value, Is.Empty, "Down must not restore a token value");

        // Act
        await migrator.MigrateAsync();

        // Assert
        Assert.That(await UserbackKeysInDb(), Is.Empty);
    }
}
