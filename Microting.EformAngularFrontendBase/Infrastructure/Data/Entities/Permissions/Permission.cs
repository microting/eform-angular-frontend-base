// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Permissions
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using Menu;

    public class Permission : BaseEntity
    {
        [StringLength(250)] 
        public string PermissionName { get; set; }
        [StringLength(250)] 
        public string ClaimName { get; set; }

        public int PermissionTypeId { get; set; }
        public virtual PermissionType PermissionType { get; set; }

        public List<GroupPermission> GroupPermissions
            = new List<GroupPermission>();

        public virtual List<MenuTemplatePermission> MenuTemplatePermissions { get; set; }
            = new List<MenuTemplatePermission>();
    }
}