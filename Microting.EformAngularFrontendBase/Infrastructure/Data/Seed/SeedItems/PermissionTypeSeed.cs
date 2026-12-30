// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using Const;
    using Entities.Permissions;
    using Microsoft.EntityFrameworkCore;

    public static class PermissionTypeSeed
    {
        public static ModelBuilder AddPermissionTypes(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PermissionType>().HasData(
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.Workers,
                    Name = "Workers"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.Sites,
                    Name = "Sites"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.EntitySearch,
                    Name = "Entity search"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.EntitySelect,
                    Name = "Entity select"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.UserManagement,
                    Name = "User management"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.Units,
                    Name = "Units"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.DeviceUsers,
                    Name = "Device users"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.Cases,
                    Name = "Cases"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.Eforms,
                    Name = "Eforms"
                },
                new PermissionType
                {
                    Id = AuthConsts.DbIds.PermissionTypes.EmailRecipients,
                    Name = "EmailRecipients"
                });
            return modelBuilder;
        }
    }
}