using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
	public interface ITruckService
	{
		Task<ICollection<TruckDTO>> GetAllTrucksAsync();
		Task<TruckDTO> GetTruckByIdAsync(int id);
		Task CreateTruckAsync(CreateTruckDTO createTruckDTO);
		Task UpdateTruckAsync(int id, UpdateTruckDTO updateTruckDTO);
		Task DeleteTruckAsync(int id);

	}
}
