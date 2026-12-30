// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions
{
    using System.Collections.Generic;
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class EformInGroup : BaseEntity
    {
        public int TemplateId { get; set; }

        public int SecurityGroupId { get; set; }
        public virtual SecurityGroup SecurityGroup { get; set; }

        public virtual List<EformPermission> EformPermissions { get; set; } 
            = new List<EformPermission>();
    }
}