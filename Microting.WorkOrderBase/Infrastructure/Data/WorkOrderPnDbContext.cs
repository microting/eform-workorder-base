// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.WorkOrderBase.Infrastructure.Data
{
    using eFormApi.BasePn.Abstractions;
    using eFormApi.BasePn.Infrastructure.Database.Entities;
    using Entities;
    using Microsoft.EntityFrameworkCore;

    public class WorkOrderPnDbContext : DbContext, IPluginDbContext
    {
        public WorkOrderPnDbContext() { }

        public WorkOrderPnDbContext(DbContextOptions<WorkOrderPnDbContext> options) : base(options)
        {

        }

        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderVersion> WorkOrderVersions { get; set; }
        public DbSet<AssignedSite> AssignedSites { get; set; }
        public DbSet<AssignedSiteVersion> AssignedSiteVersions { get; set; }
        public DbSet<WorkOrdersTemplateCase> WorkOrdersTemplateCases { get; set; }
        public DbSet<WorkOrdersTemplateCaseVersion> WorkOrdersTemplateCaseVersions { get; set; }
        public DbSet<PicturesOfTask> PicturesOfTasks { get; set; }
        public DbSet<PicturesOfTaskDone> PicturesOfTaskDone { get; set; }
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AssignedSite>().HasIndex(x => x.SiteMicrotingUid);
            modelBuilder.Entity<AssignedSiteVersion>().HasIndex(x => x.SiteMicrotingUid);
            modelBuilder.Entity<PicturesOfTask>().HasIndex(x => x.FileName);
            modelBuilder.Entity<PicturesOfTaskDone>().HasIndex(x => x.FileName);
        }
    }
}