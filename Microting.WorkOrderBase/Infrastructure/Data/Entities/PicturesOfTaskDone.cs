// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.WorkOrderBase.Infrastructure.Data.Entities
{
    using Base;

    public class PicturesOfTaskDone : PnBase
    {
        public string FileName { get; set; }
        public int WorkOrderId { get; set; }
        public virtual WorkOrder WorkOrder { get; set; }
    }
}