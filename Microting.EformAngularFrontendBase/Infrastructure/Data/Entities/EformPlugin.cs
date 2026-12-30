// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using Menu;

    public class EformPlugin : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string PluginId { get; set; }

        public string ConnectionString { get; set; }

        public int Status { get; set; }

        public virtual List<MenuTemplate> MenuTemplates { get; set; }
            = new List<MenuTemplate>();
    }
}