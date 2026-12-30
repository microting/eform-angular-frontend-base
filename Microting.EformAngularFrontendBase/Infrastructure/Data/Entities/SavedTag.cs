// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities
{
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using eFormApi.BasePn.Infrastructure.Database.Entities;

    public class SavedTag : BaseEntity
    {
        public int TagId { get; set; }

        [StringLength(250)]
        public string TagName { get; set; }

        public int EformUserId { get; set; }
        public virtual EformUser EformUser { get; set; }
    }
}