// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Reports
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class EformReport : BaseEntity
    {
        [Required]
        public int TemplateId { get; set; }
        public string Description { get; set; }
        public byte[] HeaderImage { get; set; }
        public string HeaderVisibility { get; set; }
        public bool IsDateVisible { get; set; }
        public bool IsWorkerNameVisible { get; set; }

        public virtual ICollection<EformReportElement> ReportElements { get; set; } = new List<EformReportElement>();
    }
}