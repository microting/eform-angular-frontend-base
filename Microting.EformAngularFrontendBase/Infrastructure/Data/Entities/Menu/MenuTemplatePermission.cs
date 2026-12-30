// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Menu
{
    using eForm.Infrastructure.Data.Entities;
    using Permissions;

    public class MenuTemplatePermission : BaseEntity
    {
        public int MenuTemplateId { get; set; }
        public virtual MenuTemplate MenuTemplate { get; set; }

        public int PermissionId { get; set; }
        public virtual Permission Permission { get; set; }
    }
}
