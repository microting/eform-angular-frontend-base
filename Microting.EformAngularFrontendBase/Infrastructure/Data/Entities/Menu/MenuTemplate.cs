// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Menu
{
    using System.Collections.Generic;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class MenuTemplate : BaseEntity
    {
        public string Name { get; set; }
        public string DefaultLink { get; set; }
        public string E2EId { get; set; }
        public int? EformPluginId { get; set; }
        public virtual EformPlugin EformPlugin { get; set; }
        public virtual List<MenuItem> MenuItems { get; set; }
           = new List<MenuItem>();
        public virtual List<MenuTemplateTranslation> Translations { get; set; }
            = new List<MenuTemplateTranslation>();
        public virtual List<MenuTemplatePermission> MenuTemplatePermissions { get; set; }
            = new List<MenuTemplatePermission>();
    }
}