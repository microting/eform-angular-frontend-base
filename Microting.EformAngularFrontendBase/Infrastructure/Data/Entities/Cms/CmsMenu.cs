// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Cms
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class CmsMenu : BaseEntity
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public virtual List<CmsMenuItem> Items { get; set; } = new List<CmsMenuItem>();
    }
}
