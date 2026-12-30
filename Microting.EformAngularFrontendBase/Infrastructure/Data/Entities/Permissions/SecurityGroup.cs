// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using Menu;

    public class SecurityGroup : BaseEntity
    {
        [StringLength(250)]
        public string Name { get; set; }

        public string RedirectLink { get; set; }

        public virtual ICollection<SecurityGroupUser> SecurityGroupUsers { get; set; }
            = new List<SecurityGroupUser>();

        public virtual ICollection<EformInGroup> EformsInGroup { get; set; }
            = new List<EformInGroup>();

        public virtual List<MenuItemSecurityGroup> MenuItemSecurityGroups { get; set; }
           = new List<MenuItemSecurityGroup>();
    }
}