// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Cms
{
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class CmsPage : BaseEntity
    {
        [Required]
        [StringLength(500)]
        public string Title { get; set; }

        public string Body { get; set; }

        [Required]
        [StringLength(200)]
        public string Slug { get; set; }

        public bool IsLandingPage { get; set; }

        public bool IsPublished { get; set; }
    }
}
