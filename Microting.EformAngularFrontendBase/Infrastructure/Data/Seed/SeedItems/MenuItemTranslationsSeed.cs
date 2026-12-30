// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using System.Linq;
    using Const;
    using Entities.Menu;
    using Microsoft.EntityFrameworkCore;

    public static class MenuItemTranslationsSeed
    {
        public static ModelBuilder AddDefaultMenuTranslations(this ModelBuilder modelBuilder)
        {
            var entities = DefaultMenuStorage.GetDefaultMenu()
                .SelectMany(x => x.Translations)
                .ToArray();

            modelBuilder.Entity<MenuItemTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
}
