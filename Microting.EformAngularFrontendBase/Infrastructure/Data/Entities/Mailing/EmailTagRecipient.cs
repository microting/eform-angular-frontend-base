// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Mailing
{
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class EmailTagRecipient : BaseEntity
    {
        public int EmailTagId { get; set; }
        public virtual EmailTag EmailTag { get; set; }

        public int EmailRecipientId { get; set; }
        public virtual EmailRecipient EmailRecipient { get; set; }
    }
}