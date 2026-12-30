// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using System.Collections.Generic;
    using System.Linq;
    using Const;
    using eFormApi.BasePn.Infrastructure.Consts;
    using Entities.Menu;
    using Microsoft.EntityFrameworkCore;

    public static class MenuItemEnglishTranslationsSeed
    {
        public static ModelBuilder AddDefaultMenuEnglishTranslations(this ModelBuilder modelBuilder)
        {
            var translation = DefaultMenuStorage.GetDefaultMenu()
                .SelectMany(x => x.Translations)
                .ToList();
            var entities = new List<MenuItemTranslation>()
            {
                new MenuItemTranslation
                {
                    Id = 1,
                    Name = "My eForms",
                    MenuItemId = MenuTemplateIds.MyEforms
                },
                new MenuItemTranslation
                {
                    Id = 2,
                    Name = "Device Users",
                    MenuItemId = MenuTemplateIds.DeviceUsers
                },
                new MenuItemTranslation
                {
                    Id = 3,
                    Name = "Advanced",
                    MenuItemId = MenuTemplateIds.Advanced
                },
                new MenuItemTranslation
                {
                    Id = 4,
                    Name = "Sites",
                    MenuItemId = MenuTemplateIds.Sites
                },
                new MenuItemTranslation
                {
                    Id = 5,
                    Name = "Workers",
                    MenuItemId = MenuTemplateIds.Workers
                },
                new MenuItemTranslation
                {
                    Id = 6,
                    Name = "Units",
                    MenuItemId = MenuTemplateIds.Units
                },
                new MenuItemTranslation
                {
                    Id = 7,
                    Name = "Searchable list",
                    MenuItemId = MenuTemplateIds.SearchableList
                },
                new MenuItemTranslation
                {
                    Id = 8,
                    Name = "Selectable list",
                    MenuItemId = MenuTemplateIds.SelectableList
                },
                new MenuItemTranslation
                {
                    Id = 9,
                    Name = "Application settings",
                    MenuItemId = MenuTemplateIds.ApplicationSettings
                },
                new MenuItemTranslation
                {
                    Id = 10,
                    Name = "Plugins",
                    MenuItemId = MenuTemplateIds.PluginsSettings
                },
                new MenuItemTranslation
                {
                    Id = 11,
                    Name = "Folders",
                    MenuItemId = MenuTemplateIds.Folders
                },
                new MenuItemTranslation
                {
                    Id = 12,
                    Name = "Email recipients",
                    MenuItemId = MenuTemplateIds.EmailRecipients
                }
            };

            foreach (var menuTranslation in entities)
            {
                menuTranslation.LocaleName = LocaleNames.English;
                menuTranslation.Language = LanguageNames.English;
            }

            modelBuilder.Entity<MenuItemTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
    
}
