// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Mailing;
using NUnit.Framework;

namespace Microting.EformAngularFrontendBase.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class EmailRecipientTests : DbTestFixture
{
    [Test]
    public async Task EmailRecipient_Create_DoesCreate()
    {
        // Arrange
        var emailRecipient = new EmailRecipient
        {
            Name = Guid.NewGuid().ToString(),
            Email = $"{Guid.NewGuid()}@test.com"
        };

        // Act
        DbContext.EmailRecipients.Add(emailRecipient);
        await DbContext.SaveChangesAsync();

        var dbEmailRecipient = await DbContext.EmailRecipients.AsNoTracking().FirstAsync();

        // Assert
        Assert.That(dbEmailRecipient, Is.Not.Null);
        Assert.That(dbEmailRecipient.Id, Is.EqualTo(emailRecipient.Id));
        Assert.That(dbEmailRecipient.Name, Is.EqualTo(emailRecipient.Name));
        Assert.That(dbEmailRecipient.Email, Is.EqualTo(emailRecipient.Email));
    }

    [Test]
    public async Task EmailRecipient_Update_DoesUpdate()
    {
        // Arrange
        var emailRecipient = new EmailRecipient
        {
            Name = Guid.NewGuid().ToString(),
            Email = $"{Guid.NewGuid()}@test.com"
        };

        DbContext.EmailRecipients.Add(emailRecipient);
        await DbContext.SaveChangesAsync();

        var oldName = emailRecipient.Name;
        var emailRecipientId = emailRecipient.Id;

        // Act
        emailRecipient.Name = Guid.NewGuid().ToString();
        emailRecipient.Email = $"{Guid.NewGuid()}@updated.com";
        await DbContext.SaveChangesAsync();

        var dbEmailRecipient = await DbContext.EmailRecipients.AsNoTracking()
            .FirstAsync(er => er.Id == emailRecipientId);

        // Assert
        Assert.That(dbEmailRecipient, Is.Not.Null);
        Assert.That(dbEmailRecipient.Id, Is.EqualTo(emailRecipient.Id));
        Assert.That(dbEmailRecipient.Name, Is.Not.EqualTo(oldName));
        Assert.That(dbEmailRecipient.Name, Is.EqualTo(emailRecipient.Name));
        Assert.That(dbEmailRecipient.Email, Is.EqualTo(emailRecipient.Email));
    }

    [Test]
    public async Task EmailRecipient_Delete_DoesDelete()
    {
        // Arrange
        var emailRecipient = new EmailRecipient
        {
            Name = Guid.NewGuid().ToString(),
            Email = $"{Guid.NewGuid()}@test.com"
        };

        DbContext.EmailRecipients.Add(emailRecipient);
        await DbContext.SaveChangesAsync();

        // Act
        DbContext.EmailRecipients.Remove(emailRecipient);
        await DbContext.SaveChangesAsync();

        var dbEmailRecipients = await DbContext.EmailRecipients.AsNoTracking().ToListAsync();

        // Assert
        Assert.That(dbEmailRecipients.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task EmailRecipient_AsNoTracking_ReturnsCorrectValues()
    {
        // Arrange
        var emailRecipient = new EmailRecipient
        {
            Name = Guid.NewGuid().ToString(),
            Email = $"{Guid.NewGuid()}@test.com"
        };

        DbContext.EmailRecipients.Add(emailRecipient);
        await DbContext.SaveChangesAsync();
        
        var expectedId = emailRecipient.Id;
        var expectedEmail = emailRecipient.Email;

        // Act
        await using var newContext = GetContext(ConnectionString);
        var dbEmailRecipient = await newContext.EmailRecipients.AsNoTracking()
            .FirstOrDefaultAsync(er => er.Email == expectedEmail);

        // Assert
        Assert.That(dbEmailRecipient, Is.Not.Null);
        Assert.That(dbEmailRecipient.Id, Is.EqualTo(expectedId));
        Assert.That(dbEmailRecipient.Email, Is.EqualTo(expectedEmail));
    }
    
    private BaseDbContext GetContext(string connectionStr)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BaseDbContext>();
        optionsBuilder.UseMySql(connectionStr, new MariaDbServerVersion(
            ServerVersion.AutoDetect(connectionStr)));
        return new BaseDbContext(optionsBuilder.Options);
    }
}
