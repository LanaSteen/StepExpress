using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.Repositories
{
	public class DriverRepository : IDriverRepository
	{

		private readonly StepExpressDbContext _context;
		public DriverRepository(StepExpressDbContext context)
		{
			_context = context;
		}
		/// <summary>
		/// gets all drivers from drivers table
		/// </summary>
		/// <returns>ICollection<Driver></returns>
		public async Task<ICollection<Driver>> GetAllDriversAsync()
		{
			return await _context.Drivers.ToListAsync();
		}

		public async Task<Driver> GetDriverByIdAsync(int id, CancellationToken ct = default)
		{

			return await _context.Drivers.FindAsync(id, ct);
		}

		public async Task CreateDriverAsync(Driver driver)
		{
			await _context.Drivers.AddAsync(driver);
		}

		public void UpdateDriver(Driver driver)
		{
			_context.Drivers.Update(driver);
		}

		public void DeleteDriver(Driver driver)
		{
			driver.IsActive = false;
			_context.Drivers.Update(driver);
		}

		public async Task<bool> LinkUserToDriver(int driverId, string userId)
		{
			var driver = await GetDriverByIdAsync(driverId);
			if (driver == null) return false;

			driver.ApplicationUserId = userId;
			var result = _context.Drivers.Update(driver);
			if (result != null)
			{
				return true;
			}
			return false;
		}
	}
}
