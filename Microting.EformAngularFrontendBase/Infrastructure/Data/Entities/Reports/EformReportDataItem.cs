// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Reports
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class EformReportDataItem : BaseEntity
    {
        [Required]
        public int DataItemId { get; set; }

        public int Position { get; set; }
        public bool Visibility { get; set; }

        public int EformReportElementId { get; set; }
        public virtual EformReportElement EformReportElement { get; set; }

        public int? ParentId { get; set; }
        public virtual EformReportDataItem Parent { get; set; }

        public virtual ICollection<EformReportDataItem> NestedDataItems { get; set; } = new List<EformReportDataItem>();
    }
}