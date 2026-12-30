// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using Const;
    using Entities.Menu;
    using Microsoft.EntityFrameworkCore;

    public static class MenuTemplateSeed
    {
        public static ModelBuilder AddDefaultTemplates(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenuTemplate>().HasData(
                new MenuTemplate
                {
                    Id = MenuTemplateIds.MyEforms,
                    Name = "My Eforms",
                    E2EId = "my-eforms",
                    DefaultLink = "/"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.DeviceUsers,
                    Name = "Device Users",
                    E2EId = "device-users",
                    DefaultLink = "/device-users"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.Advanced,
                    Name = "Advanced",
                    E2EId = "advanced",
                    DefaultLink = ""
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.Sites,
                    Name = "Sites",
                    E2EId = "sites",
                    DefaultLink = "/advanced/sites"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.Workers,
                    Name = "Workers",
                    E2EId = "workers",
                    DefaultLink = "/advanced/workers"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.Units,
                    Name = "Units",
                    E2EId = "units",
                    DefaultLink = "/advanced/units"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.SearchableList,
                    Name = "Searchable list",
                    E2EId = "search",
                    DefaultLink = "/advanced/entity-search"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.SelectableList,
                    Name = "Selectable List",
                    E2EId = "selectable-list",
                    DefaultLink = "/advanced/entity-select"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.ApplicationSettings,
                    Name = "Application settings",
                    E2EId = "application-settings",
                    DefaultLink = "/application-settings"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.PluginsSettings,
                    Name = "Plugins",
                    E2EId = "plugins-settings",
                    DefaultLink = "/plugins-settings"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.Folders,
                    Name = "Folders",
                    E2EId = "folders",
                    DefaultLink = "/advanced/folders"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.EmailRecipients,
                    Name = "Email recipients",
                    E2EId = "email-recipients",
                    DefaultLink = "/email-recipients"
                },
                new MenuTemplate
                {
                    Id = MenuTemplateIds.CmsManager,
                    Name = "CMS",
                    E2EId = "cms",
                    DefaultLink = "/cms"
                }
            );
            return modelBuilder;
        }
    }
}