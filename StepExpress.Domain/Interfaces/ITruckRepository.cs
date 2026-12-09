using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Interfaces
{
	public interface ITruckRepository
	{
		Task<ICollection<Truck>> GetAllTrucksAsync();
		Task<Truck> GetTruckByIdAsync(int id);
		Task CreateTruckAsync(Truck truck);
		void UpdateTruck(Truck truck);
		void DeleteTruck(Truck truck);

	}
}
