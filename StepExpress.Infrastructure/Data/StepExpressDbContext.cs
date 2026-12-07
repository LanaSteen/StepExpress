using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.Data
{
	public class StepExpressDbContext : DbContext
	{


		public StepExpressDbContext(DbContextOptions<StepExpressDbContext> options)
			: base(options){}
		public DbSet<Truck> Trucks { get; set; }
		public DbSet<Driver> Drivers { get; set; }
		public DbSet<Route> Routes { get; set; }



	}
}
