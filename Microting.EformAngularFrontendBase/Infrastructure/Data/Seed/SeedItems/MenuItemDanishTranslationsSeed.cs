// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using System.Collections.Generic;
    using Const;
    using eFormApi.BasePn.Infrastructure.Consts;
    using Entities.Menu;
    using Microsoft.EntityFrameworkCore;

    public static class MenuItemDanishTranslationsSeed
    {
        public static ModelBuilder AddDefaultMenuDanishTranslations(this ModelBuilder modelBuilder)
        {
            var entities = new List<MenuItemTranslation>()
            {
                new MenuItemTranslation
                {
                    Id = 14,
                    Name = "Mine eForms",
                    MenuItemId = MenuTemplateIds.MyEforms
                },
                new MenuItemTranslation
                {
                    Id = 15,
                    Name = "Mobilbrugere",
                    MenuItemId = MenuTemplateIds.DeviceUsers
                },
                new MenuItemTranslation
                {
                    Id = 16,
                    Name = "Admin",
                    MenuItemId = MenuTemplateIds.Advanced
                },
                new MenuItemTranslation
                {
                    Id = 17,
                    Name = "Lokationer",
                    MenuItemId = MenuTemplateIds.Sites
                },
                new MenuItemTranslation
                {
                    Id = 18,
                    Name = "Medarbejder",
                    MenuItemId = MenuTemplateIds.Workers
                },
                new MenuItemTranslation
                {
                    Id = 19,
                    Name = "Enheder",
                    MenuItemId = MenuTemplateIds.Units
                },
                new MenuItemTranslation
                {
                    Id = 20,
                    Name = "Søgbar Lister",
                    MenuItemId = MenuTemplateIds.SearchableList
                },
                new MenuItemTranslation
                {
                    Id = 21,
                    Name = "Valgbar Liste",
                    MenuItemId = MenuTemplateIds.SelectableList
                },
                new MenuItemTranslation
                {
                    Id = 22,
                    Name = "Applikationsindstillinger",
                    MenuItemId = MenuTemplateIds.ApplicationSettings
                },
                new MenuItemTranslation
                {
                    Id = 23,
                    Name = "Plugins",
                    MenuItemId = MenuTemplateIds.PluginsSettings
                },
                new MenuItemTranslation
                {
                    Id = 24,
                    Name = "Folders",
                    MenuItemId = MenuTemplateIds.Folders
                },
                new MenuItemTranslation
                {
                    Id = 25,
                    Name = "E-mail-modtagere",
                    MenuItemId = MenuTemplateIds.EmailRecipients
                }
            };

            foreach (var menuTranslation in entities)
            {
                menuTranslation.LocaleName = LocaleNames.Danish;
                menuTranslation.Language = LanguageNames.Danish;
            }

            modelBuilder.Entity<MenuItemTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
}
