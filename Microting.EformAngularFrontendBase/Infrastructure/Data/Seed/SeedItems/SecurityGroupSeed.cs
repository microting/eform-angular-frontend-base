// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Seed.SeedItems
{
    using Const;
    using Entities.Permissions;
    using Microsoft.EntityFrameworkCore;

    public static class SecurityGroupSeed
    {
        public static ModelBuilder AddDefaultSecurityGroups(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SecurityGroup>().HasData(
                new SecurityGroup()
                {
                    Id = AuthConsts.DbIds.SecurityGroups.EformAdmins,
                    Name = "eForm admins"
                },
                new SecurityGroup()
                {
                    Id = AuthConsts.DbIds.SecurityGroups.EformUsers,
                    Name = "eForm users"
                });
            return modelBuilder;
        }
    }
}