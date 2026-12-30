// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Menu
{
    using System.Collections.Generic;
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using eFormApi.BasePn.Infrastructure.Models.Application.NavigationMenu;

    public class MenuItem : BaseEntity
    {
        public string Name { get; set; }
        public string E2EId { get; set; }
        public string Link { get; set; }
        public MenuItemTypeEnum Type { get; set; }
        public int Position { get; set; }
        public int? MenuTemplateId { get; set; }
        public virtual MenuTemplate MenuTemplate { get; set; }
        public int? ParentId { get; set; }
        public virtual MenuItem Parent { get; set; }

        public virtual List<MenuItem> ChildItems { get; set; }
            = new List<MenuItem>();

        public virtual List<MenuItemTranslation> Translations { get; set; }
            = new List<MenuItemTranslation>();

        public virtual List<MenuItemSecurityGroup> MenuItemSecurityGroups { get; set; }
            = new List<MenuItemSecurityGroup>();

        /// <summary>
        /// default value - true
        /// </summary>
        public bool IsInternalLink { get; set; } = true;
        public string IconName { get; set; }
    }
}