// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Menu
{
    using System.ComponentModel.DataAnnotations;
    using eForm.Infrastructure.Data.Entities;

    public class MenuTemplateTranslation : BaseEntity
    {
        [StringLength(250)]
        public string Name { get; set; }

        [StringLength(7)]
        public string LocaleName { get; set; }

        public string Language { get; set; }
        public int MenuTemplateId { get; set; }
        public virtual MenuTemplate MenuTemplate { get; set; }
    }
}
