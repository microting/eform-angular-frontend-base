// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions
{
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using eFormApi.BasePn.Infrastructure.Database.Entities;

    public class SecurityGroupUser : BaseEntity
    {
        public int SecurityGroupId { get; set; }
        public virtual SecurityGroup SecurityGroup { get; set; }

        public int EformUserId { get; set; }
        public virtual EformUser EformUser { get; set; }
    }
}