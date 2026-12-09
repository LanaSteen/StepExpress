using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace StepExpress.Infrastructure.Repositories
{
	public class TruckRepository : ITruckRepository
	{
		private readonly StepExpressDbContext _context;
		public TruckRepository(StepExpressDbContext context)
		{
			_context = context;
		}


		public async Task<ICollection<Truck>> GetAllTrucksAsync()
		{
			return await _context.Trucks.ToListAsync();
		}

		public async Task<Truck> GetTruckByIdAsync(int id)
		{
			return await _context.Trucks.FindAsync(id);
		}

		public async Task CreateTruckAsync(Truck truck)
		{
			await _context.Trucks.AddAsync(truck);
		}

		public void UpdateTruck( Truck truck)
		{
			_context.Trucks.Update(truck);
		}

		public void DeleteTruck(Truck truck)
		{
			truck.IsAvailable = false;
			_context.Trucks.Update(truck);
		}

	}
}
