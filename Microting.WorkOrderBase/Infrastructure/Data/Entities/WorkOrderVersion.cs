// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microting.WorkOrderBase.Infrastructure.Data.Entities
{
    public class WorkOrderVersion : BaseEntity
    {
        public string Description { get; set; }
        public DateTime CorrectedAtLatest { get; set; }
        public DateTime? DoneAt { get; set; }
        public int DoneBySiteId { get; set; }
        public string DescriptionOfTaskDone { get; set; }
        public int MicrotingId { get; protected set; }
        public int CheckId { get; protected set; }
        public int CheckMicrotingUid { get; protected set; }
        public string AssignedArea { get; set; }
        public string AssignedWorker { get; set; }

        [ForeignKey("WorkOrder")]
        public int WorkOrderId { get; set; }
    }
}
