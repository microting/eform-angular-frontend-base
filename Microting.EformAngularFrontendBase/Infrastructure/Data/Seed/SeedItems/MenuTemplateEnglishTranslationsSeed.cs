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

    public static class MenuTemplateEnglishTranslationsSeed
    {
        public static ModelBuilder AddMenuTemplateEnglishTranslations(this ModelBuilder modelBuilder)
        {
            var entities = new List<MenuTemplateTranslation>()
            {
                new MenuTemplateTranslation
                {
                    Id = 1,
                    Name = "My eForms",
                    MenuTemplateId = MenuTemplateIds.MyEforms
                },
                new MenuTemplateTranslation
                {
                    Id = 2,
                    Name = "Device Users",
                    MenuTemplateId = MenuTemplateIds.DeviceUsers
                },
                new MenuTemplateTranslation
                {
                    Id = 3,
                    Name = "Advanced",
                    MenuTemplateId = MenuTemplateIds.Advanced
                },
                new MenuTemplateTranslation
                {
                    Id = 4,
                    Name = "Sites",
                    MenuTemplateId = MenuTemplateIds.Sites
                },
                new MenuTemplateTranslation
                {
                    Id = 5,
                    Name = "Workers",
                    MenuTemplateId = MenuTemplateIds.Workers
                },
                new MenuTemplateTranslation
                {
                    Id = 6,
                    Name = "Units",
                    MenuTemplateId = MenuTemplateIds.Units
                },
                new MenuTemplateTranslation
                {
                    Id = 7,
                    Name = "Searchable list",
                    MenuTemplateId = MenuTemplateIds.SearchableList
                },
                new MenuTemplateTranslation
                {
                    Id = 8,
                    Name = "Selectable list",
                    MenuTemplateId = MenuTemplateIds.SelectableList
                },
                new MenuTemplateTranslation
                {
                    Id = 9,
                    Name = "Application settings",
                    MenuTemplateId = MenuTemplateIds.ApplicationSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 10,
                    Name = "Plugins",
                    MenuTemplateId = MenuTemplateIds.PluginsSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 11,
                    Name = "Folders",
                    MenuTemplateId = MenuTemplateIds.Folders
                },
                new MenuTemplateTranslation
                {
                    Id = 12,
                    Name = "Email recipients",
                    MenuTemplateId = MenuTemplateIds.EmailRecipients
                },
                new MenuTemplateTranslation
                {
                    Id = 37,
                    Name = "CMS",
                    MenuTemplateId = MenuTemplateIds.CmsManager
                }
            };

            foreach (var menuTranslation in entities)
            {
                menuTranslation.LocaleName = LocaleNames.English;
                menuTranslation.Language = LanguageNames.English;
            }

            modelBuilder.Entity<MenuTemplateTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
}