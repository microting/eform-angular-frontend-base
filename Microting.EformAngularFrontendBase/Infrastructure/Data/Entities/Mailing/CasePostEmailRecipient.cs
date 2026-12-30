// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformAngularFrontendBase.Infrastructure.Data.Entities.Mailing
{
    using eFormApi.BasePn.Infrastructure.Database.Base;

    public class CasePostEmailRecipient : BaseEntity
    {
        public int EmailRecipientId { get; set; }
        public virtual EmailRecipient EmailRecipient { get; set; }

        public int CasePostId { get; set; }
        public virtual CasePost CasePost { get; set; }
    }
}