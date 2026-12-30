// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Reports;
using NUnit.Framework;

namespace Microting.EformAngularFrontendBase.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[TestFixture]
public class EformReportElementTests : DbTestFixture
{
    [Test]
    public async Task EformReportElement_Create_DoesCreate()
    {
        // Arrange - Create EformReport first
        var eformReport = new EformReport { TemplateId = 1, Description = "Test Report" };
        DbContext.EformReports.Add(eformReport);
        await DbContext.SaveChangesAsync();

        var eformReportElement = new EformReportElement
        {
            ElementId = 1,
            EformReportId = eformReport.Id
        };

        // Act
        DbContext.EformReportElements.Add(eformReportElement);
        await DbContext.SaveChangesAsync();

        var dbEformReportElement = await DbContext.EformReportElements.AsNoTracking().FirstAsync();

        // Assert
        Assert.That(dbEformReportElement, Is.Not.Null);
        Assert.That(dbEformReportElement.Id, Is.EqualTo(eformReportElement.Id));
        Assert.That(dbEformReportElement.ElementId, Is.EqualTo(eformReportElement.ElementId));
        Assert.That(dbEformReportElement.EformReportId, Is.EqualTo(eformReport.Id));
    }

    [Test]
    public async Task EformReportElement_Update_DoesUpdate()
    {
        // Arrange - Create EformReport first
        var eformReport = new EformReport { TemplateId = 1, Description = "Test Report" };
        DbContext.EformReports.Add(eformReport);
        await DbContext.SaveChangesAsync();

        var eformReportElement = new EformReportElement
        {
            ElementId = 1,
            EformReportId = eformReport.Id
        };

        DbContext.EformReportElements.Add(eformReportElement);
        await DbContext.SaveChangesAsync();

        var oldElementId = eformReportElement.ElementId;
        var eformReportElementId = eformReportElement.Id;

        // Act
        eformReportElement.ElementId = 2;
        await DbContext.SaveChangesAsync();

        var dbEformReportElement = await DbContext.EformReportElements.AsNoTracking()
            .FirstAsync(ere => ere.Id == eformReportElementId);

        // Assert
        Assert.That(dbEformReportElement, Is.Not.Null);
        Assert.That(dbEformReportElement.Id, Is.EqualTo(eformReportElement.Id));
        Assert.That(dbEformReportElement.ElementId, Is.Not.EqualTo(oldElementId));
        Assert.That(dbEformReportElement.ElementId, Is.EqualTo(2));
    }

    [Test]
    public async Task EformReportElement_Delete_DoesDelete()
    {
        // Arrange - Create EformReport first
        var eformReport = new EformReport { TemplateId = 1, Description = "Test Report" };
        DbContext.EformReports.Add(eformReport);
        await DbContext.SaveChangesAsync();

        var eformReportElement = new EformReportElement
        {
            ElementId = 1,
            EformReportId = eformReport.Id
        };

        DbContext.EformReportElements.Add(eformReportElement);
        await DbContext.SaveChangesAsync();

        // Act
        DbContext.EformReportElements.Remove(eformReportElement);
        await DbContext.SaveChangesAsync();

        var dbEformReportElements = await DbContext.EformReportElements.AsNoTracking().ToListAsync();

        // Assert
        Assert.That(dbEformReportElements.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task EformReportElement_AsNoTracking_ReturnsCorrectValues()
    {
        // Arrange - Create EformReport first
        var eformReport = new EformReport { TemplateId = 1, Description = "Test Report" };
        DbContext.EformReports.Add(eformReport);
        await DbContext.SaveChangesAsync();

        var eformReportElement = new EformReportElement
        {
            ElementId = 1,
            EformReportId = eformReport.Id
        };

        DbContext.EformReportElements.Add(eformReportElement);
        await DbContext.SaveChangesAsync();
        
        var expectedId = eformReportElement.Id;
        var expectedElementId = eformReportElement.ElementId;

        // Act
        await using var newContext = GetContext(ConnectionString);
        var dbEformReportElement = await newContext.EformReportElements.AsNoTracking()
            .FirstOrDefaultAsync(ere => ere.ElementId == expectedElementId && ere.EformReportId == eformReport.Id);

        // Assert
        Assert.That(dbEformReportElement, Is.Not.Null);
        Assert.That(dbEformReportElement.Id, Is.EqualTo(expectedId));
        Assert.That(dbEformReportElement.ElementId, Is.EqualTo(expectedElementId));
        Assert.That(dbEformReportElement.EformReportId, Is.EqualTo(eformReport.Id));
    }
    
    private BaseDbContext GetContext(string connectionStr)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BaseDbContext>();
        optionsBuilder.UseMySql(connectionStr, new MariaDbServerVersion(
            ServerVersion.AutoDetect(connectionStr)));
        return new BaseDbContext(optionsBuilder.Options);
    }
}
