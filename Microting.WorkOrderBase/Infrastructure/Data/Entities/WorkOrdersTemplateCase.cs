// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.WorkOrderBase.Infrastructure.Data.Entities
{
    using Base;

    public class WorkOrdersTemplateCase : PnBase
    {
        public int CaseId { get; set; }
        public int CaseMicrotingUid { get; set; }
        public int CheckId { get; set; }
        public int CheckMicrotingUid { get; set; }
        public int WorkOrderId { get; set; }
        public int SdkSiteMicrotingUid { get; set; }
        public virtual WorkOrder WorkOrder { get; set; }
    }
}
