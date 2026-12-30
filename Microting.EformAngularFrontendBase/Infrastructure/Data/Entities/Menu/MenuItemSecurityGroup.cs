// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Menu
{
    using eForm.Infrastructure.Data.Entities;
    using Permissions;

    public class MenuItemSecurityGroup : BaseEntity
    {
        public int MenuItemId { get; set; }
        public virtual MenuItem MenuItem { get; set; }

        public int SecurityGroupId { get; set; }
        public virtual SecurityGroup SecurityGroup { get; set; }
    }
}
