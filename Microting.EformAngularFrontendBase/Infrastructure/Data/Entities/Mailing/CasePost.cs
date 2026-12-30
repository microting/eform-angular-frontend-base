// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Mailing
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class CasePost : BaseEntity
    {
        public int CaseId { get; set; }
        public DateTime PostDate { get; set; }
        [Required]
        public string Subject { get; set; }
        [Required]
        public string Text { get; set; }
        public bool LinkToCase { get; set; }
        public bool AttachPdf { get; set; }

        public virtual List<CasePostEmailRecipient> Recipients { get; set; }
            = new List<CasePostEmailRecipient>();

        public virtual List<CasePostEmailTag> Tags { get; set; }
            = new List<CasePostEmailTag>();
    }
}