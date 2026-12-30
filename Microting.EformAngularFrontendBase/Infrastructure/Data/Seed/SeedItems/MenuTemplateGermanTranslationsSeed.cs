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

    public static class MenuTemplateGermanTranslationsSeed
    {
        public static ModelBuilder AddMenuTemplateGermanTranslations(this ModelBuilder modelBuilder)
        {
            var entities = new List<MenuTemplateTranslation>()
            {
                new MenuTemplateTranslation
                {
                    Id = 25,
                    Name = "Meine eForms",
                    MenuTemplateId = MenuTemplateIds.MyEforms
                },
                new MenuTemplateTranslation
                {
                    Id = 26,
                    Name = "Gerätebenutzer ",
                    MenuTemplateId = MenuTemplateIds.DeviceUsers
                },
                new MenuTemplateTranslation
                {
                    Id = 27,
                    Name = "Fortgeschritten",
                    MenuTemplateId = MenuTemplateIds.Advanced
                },
                new MenuTemplateTranslation
                {
                    Id = 28,
                    Name = "Standorte",
                    MenuTemplateId = MenuTemplateIds.Sites
                },
                new MenuTemplateTranslation
                {
                    Id = 29,
                    Name = "Mitarbeiter",
                    MenuTemplateId = MenuTemplateIds.Workers
                },
                new MenuTemplateTranslation
                {
                    Id = 30,
                    Name = "Einheiten",
                    MenuTemplateId = MenuTemplateIds.Units
                },
                new MenuTemplateTranslation
                {
                    Id = 31,
                    Name = "Durchsuchbare Listen",
                    MenuTemplateId = MenuTemplateIds.SearchableList
                },
                new MenuTemplateTranslation
                {
                    Id = 32,
                    Name = "Auswählbare Liste",
                    MenuTemplateId = MenuTemplateIds.SelectableList
                },
                new MenuTemplateTranslation
                {
                    Id = 33,
                    Name = "Anwendungseinstellungen",
                    MenuTemplateId = MenuTemplateIds.ApplicationSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 34,
                    Name = "Plugins",
                    MenuTemplateId = MenuTemplateIds.PluginsSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 35,
                    Name = "Folders",
                    MenuTemplateId = MenuTemplateIds.Folders
                },
                new MenuTemplateTranslation
                {
                    Id = 36,
                    Name = "E-Mail-Empfänger",
                    MenuTemplateId = MenuTemplateIds.EmailRecipients
                },
                new MenuTemplateTranslation
                {
                    Id = 39,
                    Name = "CMS",
                    MenuTemplateId = MenuTemplateIds.CmsManager
                }
            };

            foreach (var menuTranslation in entities)
            {
                menuTranslation.LocaleName = LocaleNames.German;
                menuTranslation.Language = LanguageNames.German;
            }

            modelBuilder.Entity<MenuTemplateTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
}