using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.Data
{
	//public class StepExpressDbContext : DbContext
	public class StepExpressDbContext : IdentityDbContext<ApplicationUser>
	{


		public StepExpressDbContext(DbContextOptions<StepExpressDbContext> options)
			: base(options){}
		public DbSet<Truck> Trucks { get; set; }
		public DbSet<Driver> Drivers { get; set; }
		public DbSet<Route> Routes { get; set; }

		//protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		//{
		//	base.OnConfiguring(optionsBuilder);
		//}

		//protected override void OnModelCreating(ModelBuilder builder)
		//{
		//	base.OnModelCreating(builder);
		//}
	}
}
