// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions;
using NUnit.Framework;

namespace Microting.EformAngularFrontendBase.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class GroupPermissionTests : DbTestFixture
{
    [Test]
    public async Task GroupPermission_Create_DoesCreate()
    {
        // Arrange - Create Permission and SecurityGroup first
        var permissionType = new PermissionType { Name = Guid.NewGuid().ToString() };
        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var permission = new Permission
        {
            PermissionName = Guid.NewGuid().ToString(),
            ClaimName = Guid.NewGuid().ToString(),
            PermissionTypeId = permissionType.Id
        };
        DbContext.Permissions.Add(permission);
        await DbContext.SaveChangesAsync();

        var securityGroup = new SecurityGroup { Name = Guid.NewGuid().ToString() };
        DbContext.SecurityGroups.Add(securityGroup);
        await DbContext.SaveChangesAsync();

        var groupPermission = new GroupPermission
        {
            PermissionId = permission.Id,
            SecurityGroupId = securityGroup.Id
        };

        // Act
        DbContext.GroupPermissions.Add(groupPermission);
        await DbContext.SaveChangesAsync();

        var dbGroupPermission = await DbContext.GroupPermissions.AsNoTracking().FirstAsync();

        // Assert
        Assert.That(dbGroupPermission, Is.Not.Null);
        Assert.That(dbGroupPermission.Id, Is.EqualTo(groupPermission.Id));
        Assert.That(dbGroupPermission.PermissionId, Is.EqualTo(permission.Id));
        Assert.That(dbGroupPermission.SecurityGroupId, Is.EqualTo(securityGroup.Id));
    }

    [Test]
    public async Task GroupPermission_Update_DoesUpdate()
    {
        // Arrange - Create Permission and SecurityGroup first
        var permissionType = new PermissionType { Name = Guid.NewGuid().ToString() };
        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var permission1 = new Permission
        {
            PermissionName = Guid.NewGuid().ToString(),
            ClaimName = Guid.NewGuid().ToString(),
            PermissionTypeId = permissionType.Id
        };
        var permission2 = new Permission
        {
            PermissionName = Guid.NewGuid().ToString(),
            ClaimName = Guid.NewGuid().ToString(),
            PermissionTypeId = permissionType.Id
        };
        DbContext.Permissions.AddRange(permission1, permission2);
        await DbContext.SaveChangesAsync();

        var securityGroup = new SecurityGroup { Name = Guid.NewGuid().ToString() };
        DbContext.SecurityGroups.Add(securityGroup);
        await DbContext.SaveChangesAsync();

        var groupPermission = new GroupPermission
        {
            PermissionId = permission1.Id,
            SecurityGroupId = securityGroup.Id
        };

        DbContext.GroupPermissions.Add(groupPermission);
        await DbContext.SaveChangesAsync();

        var groupPermissionId = groupPermission.Id;

        // Act
        groupPermission.PermissionId = permission2.Id;
        await DbContext.SaveChangesAsync();

        var dbGroupPermission = await DbContext.GroupPermissions.AsNoTracking()
            .FirstAsync(gp => gp.Id == groupPermissionId);

        // Assert
        Assert.That(dbGroupPermission, Is.Not.Null);
        Assert.That(dbGroupPermission.Id, Is.EqualTo(groupPermission.Id));
        Assert.That(dbGroupPermission.PermissionId, Is.EqualTo(permission2.Id));
    }

    [Test]
    public async Task GroupPermission_Delete_DoesDelete()
    {
        // Arrange - Create Permission and SecurityGroup first
        var permissionType = new PermissionType { Name = Guid.NewGuid().ToString() };
        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var permission = new Permission
        {
            PermissionName = Guid.NewGuid().ToString(),
            ClaimName = Guid.NewGuid().ToString(),
            PermissionTypeId = permissionType.Id
        };
        DbContext.Permissions.Add(permission);
        await DbContext.SaveChangesAsync();

        var securityGroup = new SecurityGroup { Name = Guid.NewGuid().ToString() };
        DbContext.SecurityGroups.Add(securityGroup);
        await DbContext.SaveChangesAsync();

        var groupPermission = new GroupPermission
        {
            PermissionId = permission.Id,
            SecurityGroupId = securityGroup.Id
        };

        DbContext.GroupPermissions.Add(groupPermission);
        await DbContext.SaveChangesAsync();

        // Act
        DbContext.GroupPermissions.Remove(groupPermission);
        await DbContext.SaveChangesAsync();

        var dbGroupPermissions = await DbContext.GroupPermissions.AsNoTracking().ToListAsync();

        // Assert
        Assert.That(dbGroupPermissions.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GroupPermission_AsNoTracking_ReturnsCorrectValues()
    {
        // Arrange - Create Permission and SecurityGroup first
        var permissionType = new PermissionType { Name = Guid.NewGuid().ToString() };
        DbContext.PermissionTypes.Add(permissionType);
        await DbContext.SaveChangesAsync();

        var permission = new Permission
        {
            PermissionName = Guid.NewGuid().ToString(),
            ClaimName = Guid.NewGuid().ToString(),
            PermissionTypeId = permissionType.Id
        };
        DbContext.Permissions.Add(permission);
        await DbContext.SaveChangesAsync();

        var securityGroup = new SecurityGroup { Name = Guid.NewGuid().ToString() };
        DbContext.SecurityGroups.Add(securityGroup);
        await DbContext.SaveChangesAsync();

        var groupPermission = new GroupPermission
        {
            PermissionId = permission.Id,
            SecurityGroupId = securityGroup.Id
        };

        DbContext.GroupPermissions.Add(groupPermission);
        await DbContext.SaveChangesAsync();
        
        var expectedId = groupPermission.Id;

        // Act
        await using var newContext = GetContext(ConnectionString);
        var dbGroupPermission = await newContext.GroupPermissions.AsNoTracking()
            .FirstOrDefaultAsync(gp => gp.PermissionId == permission.Id && gp.SecurityGroupId == securityGroup.Id);

        // Assert
        Assert.That(dbGroupPermission, Is.Not.Null);
        Assert.That(dbGroupPermission.Id, Is.EqualTo(expectedId));
        Assert.That(dbGroupPermission.PermissionId, Is.EqualTo(permission.Id));
        Assert.That(dbGroupPermission.SecurityGroupId, Is.EqualTo(securityGroup.Id));
    }
    
    private BaseDbContext GetContext(string connectionStr)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BaseDbContext>();
        optionsBuilder.UseMySql(connectionStr, new MariaDbServerVersion(
            ServerVersion.AutoDetect(connectionStr)));
        return new BaseDbContext(optionsBuilder.Options);
    }
}
