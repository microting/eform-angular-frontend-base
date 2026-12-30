// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed
{
    using Microsoft.EntityFrameworkCore;
    using SeedItems;

    public static class EformSeed
    {
        public static ModelBuilder SeedLatest(this ModelBuilder modelBuilder)
        {
            modelBuilder.AddPermissionTypes()
                .AddDefaultSecurityGroups()
                .AddPermissions()
                .AddDefaultGroupPermission()
                .AddDefaultTemplates()
                .AddMenuTemplateEnglishTranslations()
                .AddMenuTemplateDanishTranslations()
                .AddMenuTemplateGermanTranslations()
                .AddMenuTemplatePermissions()
                .AddDefaultMenuTranslations()
                //.AddDefaultMenuEnglishTranslations()
                //.AddDefaultMenuDanishTranslations()
                //.AddDefaultMenuGermanTranslations()
                .AddDefaultMenu()
                .AddConfigurationDefault();

            return modelBuilder;
        }
    }
}