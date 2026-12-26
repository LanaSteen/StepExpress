using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Interfaces
{
	public interface IDriverRepository
	{
		Task<ICollection<Driver>> GetAllDriversAsync();
		Task<Driver> GetDriverByIdAsync(int id, CancellationToken ct =default);
		Task CreateDriverAsync(Driver driver);
		void UpdateDriver(Driver driver);
		void DeleteDriver(Driver driver);
		Task<bool> LinkUserToDriver(int driverId, string userId);

	}
}
