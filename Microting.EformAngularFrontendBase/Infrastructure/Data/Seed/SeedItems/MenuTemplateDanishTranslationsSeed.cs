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

    public static class MenuTemplateDanishTranslationsSeed
    {
        public static ModelBuilder AddMenuTemplateDanishTranslations(this ModelBuilder modelBuilder)
        {
            var entities = new List<MenuTemplateTranslation>()
            {
                new MenuTemplateTranslation
                {
                    Id = 13,
                    Name = "Mine eForms",
                    MenuTemplateId = MenuTemplateIds.MyEforms
                },
                new MenuTemplateTranslation
                {
                    Id = 14,
                    Name = "Mobilbrugere",
                    MenuTemplateId = MenuTemplateIds.DeviceUsers
                },
                new MenuTemplateTranslation
                {
                    Id = 15,
                    Name = "Admin",
                    MenuTemplateId = MenuTemplateIds.Advanced
                },
                new MenuTemplateTranslation
                {
                    Id = 16,
                    Name = "Lokationer",
                    MenuTemplateId = MenuTemplateIds.Sites
                },
                new MenuTemplateTranslation
                {
                    Id = 17,
                    Name = "Medarbejder",
                    MenuTemplateId = MenuTemplateIds.Workers
                },
                new MenuTemplateTranslation
                {
                    Id = 18,
                    Name = "Enheder",
                    MenuTemplateId = MenuTemplateIds.Units
                },
                new MenuTemplateTranslation
                {
                    Id = 19,
                    Name = "Søgbar Lister",
                    MenuTemplateId = MenuTemplateIds.SearchableList
                },
                new MenuTemplateTranslation
                {
                    Id = 20,
                    Name = "Valgbar Liste",
                    MenuTemplateId = MenuTemplateIds.SelectableList
                },
                new MenuTemplateTranslation
                {
                    Id = 21,
                    Name = "Applikationsindstillinger",
                    MenuTemplateId = MenuTemplateIds.ApplicationSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 22,
                    Name = "Plugins",
                    MenuTemplateId = MenuTemplateIds.PluginsSettings
                },
                new MenuTemplateTranslation
                {
                    Id = 23,
                    Name = "Folders",
                    MenuTemplateId = MenuTemplateIds.Folders
                },
                new MenuTemplateTranslation
                {
                    Id = 24,
                    Name = "E-mail-modtagere",
                    MenuTemplateId = MenuTemplateIds.EmailRecipients
                },
                new MenuTemplateTranslation
                {
                    Id = 38,
                    Name = "CMS",
                    MenuTemplateId = MenuTemplateIds.CmsManager
                }
            };

            foreach (var menuTranslation in entities)
            {
                menuTranslation.LocaleName = LocaleNames.Danish;
                menuTranslation.Language = LanguageNames.Danish;
            }

            modelBuilder.Entity<MenuTemplateTranslation>().HasData(entities);
            return modelBuilder;
        }
    }
}