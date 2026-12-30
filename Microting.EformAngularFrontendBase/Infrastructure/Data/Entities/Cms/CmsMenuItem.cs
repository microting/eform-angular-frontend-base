// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Cms
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class CmsMenuItem : BaseEntity
    {
        public int CmsMenuId { get; set; }

        public int? ParentId { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; }

        public int? PageId { get; set; }

        [StringLength(2000)]
        public string ExternalUrl { get; set; }

        [StringLength(20)]
        public string Target { get; set; } = "_self";

        public int Order { get; set; }

        public virtual CmsMenu Menu { get; set; }

        public virtual CmsMenuItem Parent { get; set; }

        public virtual List<CmsMenuItem> Children { get; set; } = new List<CmsMenuItem>();

        public virtual CmsPage Page { get; set; }
    }
}
