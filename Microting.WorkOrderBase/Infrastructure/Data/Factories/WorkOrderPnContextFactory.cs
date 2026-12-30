// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace Microting.WorkOrderBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class WorkOrderPnContextFactory : IDesignTimeDbContextFactory<WorkOrderPnDbContext>
    {
        public WorkOrderPnDbContext CreateDbContext(string[] args)
        {
            var defaultCs = "Server = localhost; port = 3306; Database = work-orders-base-db; user = root; password = secretpassword; Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<WorkOrderPnDbContext>();
            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });
            //optionsBuilder.UseLazyLoadingProxies(true);

            return new WorkOrderPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate --project Microting.WorkOrderBase --startup-project DBMigrator
        }
    }
}