// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions;
using NUnit.Framework;

namespace Microting.EformAngularFrontendBase.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class PermissionTypeTests : DbTestFixture
{
    [Test]
    public async Task PermissionType_Create_DoesCreate()
    {
        // Arrange
        var permissionType = new PermissionType
        {
            Name = Guid.NewGuid().ToString()
        };

        // Act
        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var dbPermissionType = await DbContext.PermissionTypes.AsNoTracking().FirstAsync();

        // Assert
        Assert.That(dbPermissionType, Is.Not.Null);
        Assert.That(dbPermissionType.Id, Is.EqualTo(permissionType.Id));
        Assert.That(dbPermissionType.Name, Is.EqualTo(permissionType.Name));
        Assert.That(dbPermissionType.CreatedAt.ToString(), Is.EqualTo(permissionType.CreatedAt.ToString()));
    }

    [Test]
    public async Task PermissionType_Update_DoesUpdate()
    {
        // Arrange
        var permissionType = new PermissionType
        {
            Name = Guid.NewGuid().ToString()
        };

        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var oldName = permissionType.Name;
        var permissionTypeId = permissionType.Id;

        // Act
        permissionType.Name = Guid.NewGuid().ToString();
        await DbContext.SaveChangesAsync();

        var dbPermissionType = await DbContext.PermissionTypes.AsNoTracking()
            .FirstAsync(pt => pt.Id == permissionTypeId);

        // Assert
        Assert.That(dbPermissionType, Is.Not.Null);
        Assert.That(dbPermissionType.Id, Is.EqualTo(permissionType.Id));
        Assert.That(dbPermissionType.Name, Is.Not.EqualTo(oldName));
        Assert.That(dbPermissionType.Name, Is.EqualTo(permissionType.Name));
    }

    [Test]
    public async Task PermissionType_Delete_DoesDelete()
    {
        // Arrange
        var permissionType = new PermissionType
        {
            Name = Guid.NewGuid().ToString()
        };

        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        // Act
        DbContext.PermissionTypes.Remove(permissionType);
        await DbContext.SaveChangesAsync();

        var dbPermissionTypes = await DbContext.PermissionTypes.AsNoTracking().ToListAsync();

        // Assert
        Assert.That(dbPermissionTypes.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task PermissionType_AsNoTracking_ReturnsCorrectValues()
    {
        // Arrange
        var permissionType = new PermissionType
        {
            Name = Guid.NewGuid().ToString()
        };

        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();
        
        var expectedId = permissionType.Id;
        var expectedName = permissionType.Name;
        var expectedCreatedAt = permissionType.CreatedAt;
        var expectedUpdatedAt = permissionType.UpdatedAt;

        // Act - Create a new context to test AsNoTracking behavior
        await using var newContext = GetContext(ConnectionString);
        var dbPermissionType = await newContext.PermissionTypes.AsNoTracking().FirstOrDefaultAsync(p => p.Name == expectedName);

        // Assert - AsNoTracking should return same values as we stored
        Assert.That(dbPermissionType, Is.Not.Null);
        Assert.That(dbPermissionType.Id, Is.EqualTo(expectedId));
        Assert.That(dbPermissionType.Name, Is.EqualTo(expectedName));
        Assert.That(dbPermissionType.CreatedAt.ToString(), Is.EqualTo(expectedCreatedAt.ToString()));
        Assert.That(dbPermissionType.UpdatedAt?.ToString(), Is.EqualTo(expectedUpdatedAt?.ToString()));
    }
    
    private BaseDbContext GetContext(string connectionStr)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BaseDbContext>();
        optionsBuilder.UseMySql(connectionStr, new MariaDbServerVersion(
            ServerVersion.AutoDetect(connectionStr)));
        return new BaseDbContext(optionsBuilder.Options);
    }
}
