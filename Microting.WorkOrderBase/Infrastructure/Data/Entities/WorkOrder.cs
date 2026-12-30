// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.WorkOrderBase.Infrastructure.Data.Entities
{
    using System.Collections.Generic;
    using Base;
    using System;

    public class WorkOrder : PnBase
    {
        public string Description { get; set; }
        public DateTime CorrectedAtLatest { get; set; }
        public DateTime? DoneAt { get; set; }
        public int DoneBySiteId { get; set; }
        public string DescriptionOfTaskDone { get; set; }
        public int MicrotingId { get; set; }
        public int CheckId { get; set; }
        public int CheckMicrotingUid { get; set; }
        public string AssignedArea { get; set; }
        public string AssignedWorker { get; set; }

        public virtual List<PicturesOfTask> PicturesOfTasks { get; set; } = new List<PicturesOfTask>();
        public virtual List<PicturesOfTaskDone> PicturesOfTaskDone { get; set; } = new List<PicturesOfTaskDone>();
    }
}
