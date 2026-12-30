// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using System.Linq;
    using Const;
    using Entities.Menu;
    using Microsoft.EntityFrameworkCore;

    public static class MenuItemSeed
    {
        public static ModelBuilder AddDefaultMenu(this ModelBuilder modelBuilder)
        {
            var entities = DefaultMenuStorage.GetDefaultMenu().Select(x => new MenuItem
            {
                Id = x.Id,
                Name = x.Name,
                Link = x.Link,
                E2EId = x.E2EId,
                MenuTemplateId = x.MenuTemplateId,
                Type = x.Type,
                Position = x.Position,
                ParentId = x.ParentId,
                IsInternalLink = true
            });

            modelBuilder.Entity<MenuItem>().HasData(entities);
            return modelBuilder;
        }
    }
}