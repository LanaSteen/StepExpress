using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class DriverService : IDriverService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IDriverRepository _driverRepository;
		public DriverService(
			IUnitOfWork unitOfWork, 
			IMapper mapper, 
			IDriverRepository driverRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_driverRepository = driverRepository;
		}


		public async Task<ICollection<DriverDto>> GetAllDriversAsync()
		{
			var drivers = await _driverRepository.GetAllDriversAsync();
			return _mapper.Map<ICollection<DriverDto>>(drivers);
		}

		public async Task<DriverDto> GetDriverByIdAsync(int id)
		{
			var driver = await _driverRepository.GetDriverByIdAsync(id);
			return _mapper.Map<DriverDto>(driver);
		}


		public async Task CreateDriverAsync(CreateDriverDTO createDriverDTO)
		{
			var driver = _mapper.Map<Driver>(createDriverDTO);
			await _driverRepository.CreateDriverAsync(driver);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO)
		{
			var driver = await _driverRepository.GetDriverByIdAsync(id);
			if (driver == null)
			{
				throw new Exception("Driver not found");
			}
			_mapper.Map(updateDriverDTO, driver);
			_driverRepository.UpdateDriver(driver);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task DeleteDriverAsync(int id)
		{
			var driver = await _driverRepository.GetDriverByIdAsync(id);
			if (driver == null)
			{
				throw new Exception("Driver not found");
			}
			_driverRepository.DeleteDriver(driver);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}
