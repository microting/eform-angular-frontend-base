// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Reports
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class EformReportElement : BaseEntity
    {        
        [Required]
        public int ElementId { get; set; }

        public int EformReportId { get; set; }
        public virtual EformReport EformReport { get; set; }

        public int? ParentId { get; set; }
        public virtual EformReportElement Parent { get; set; }

        public virtual ICollection<EformReportElement> NestedElements { get; set; } = new List<EformReportElement>();
        public virtual ICollection<EformReportDataItem> DataItems { get; set; } = new List<EformReportDataItem>();
    }
}