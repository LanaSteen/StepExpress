using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class TruckService : ITruckService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ITruckRepository _truckRepository;
		public TruckService(
			IUnitOfWork unitOfWork,
			IMapper mapper,
			ITruckRepository truckRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_truckRepository = truckRepository;
		}
		
		public async Task<ICollection<TruckDTO>> GetAllTrucksAsync()
		{
			var trucks = await _truckRepository.GetAllTrucksAsync();
			//return trucks.Select(x => _mapper.Map<TruckDTO>(x)).ToList();

			return _mapper.Map<ICollection<TruckDTO>>(trucks);
			//return trucks;
		}

		public async Task<TruckDTO> GetTruckByIdAsync(int id)
		{
			if(id <= 0)
			{
				throw new ArgumentException("Invalid truck ID.");
			}
			var truck = await _truckRepository.GetTruckByIdAsync(id);
			if(truck == null)
			{
				throw new KeyNotFoundException($"Truck with ID {id} not found.");
			}
			return _mapper.Map<TruckDTO>(truck);
		}

		public async Task CreateTruckAsync(CreateTruckDTO createTruckDTO)
		{
			if (createTruckDTO == null)
			{
				throw new ArgumentNullException(nameof(createTruckDTO), "CreateTruckDTO cannot be null.");
			}
			var truck = _mapper.Map<Truck>(createTruckDTO);
			await _truckRepository.CreateTruckAsync(truck);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateTruckAsync(int id, UpdateTruckDTO updateTruckDTO)
		{
			if (updateTruckDTO == null)
			{
				throw new ArgumentNullException(nameof(updateTruckDTO), "UpdateTruckDTO cannot be null.");
			}
			var existingTruck = await _truckRepository.GetTruckByIdAsync(id);
			if (existingTruck == null)
			{
				throw new KeyNotFoundException($"Truck with ID {id} not found.");
			}


			//var truck = _mapper.Map<Truck>(updateTruckDTO);
			//truck.Id = id;
			//_truckRepository.UpdateTruck(truck);

			var truck = _mapper.Map(updateTruckDTO, existingTruck);
			_truckRepository.UpdateTruck(truck);
			await _unitOfWork.SaveChangesAsync();
		}
		/// todo  id  

		public async Task  DeleteTruckAsync(int id)
		{
			if (id <= 0)
			{
				throw new ArgumentException("Invalid truck ID.");
			}
			var truck = await _truckRepository.GetTruckByIdAsync(id);
			if (truck == null)
			{
				throw new KeyNotFoundException($"Truck with ID {id} not found.");
			}
		     _truckRepository.DeleteTruck(truck);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}
