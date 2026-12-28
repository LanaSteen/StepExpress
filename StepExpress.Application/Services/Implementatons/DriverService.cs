using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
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
		private readonly IAuthService _authService;
		private readonly IFileStorageService _fileStorageService;
		private readonly UserManager<ApplicationUser> _userManager;
		public DriverService(
			IUnitOfWork unitOfWork, 
			IMapper mapper, 
			IDriverRepository driverRepository,
			IAuthService userService,
			IFileStorageService fileStorageService,
			UserManager<ApplicationUser> userManager)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_driverRepository = driverRepository;
			_authService = userService;
			_userManager = userManager;
			_fileStorageService = fileStorageService;	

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
		public async Task<DriverWithPhotoDTO> GetDriverByIdWithPhotoAsync(int id)
		{
			var driver = await _driverRepository.GetDriverByIdAsync(id);
			return _mapper.Map<DriverWithPhotoDTO>(driver);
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

		public async Task DeleteDriverAsync(int id, CancellationToken ct)
		{
			var driver = await _driverRepository.GetDriverByIdAsync(id, ct);
			if (driver == null)
			{
				throw new Exception("Driver not found");
			}
			_driverRepository.DeleteDriver(driver);
			await _unitOfWork.SaveChangesAsync(ct);
		}


		public async Task<bool> LinkUserToDriver(int driverId, UserEmailDTO dto)
		{
			var user = await _authService.GetUserByEmail(dto);

			var result = await _driverRepository.LinkUserToDriver(driverId, user.Id);

			var createRole = await _userManager.AddToRoleAsync(user, "Driver");

			if (result)
			{
				await _unitOfWork.SaveChangesAsync();
				return true;
			}
			return false;
		}



		public async Task<string> UploadPhotoAsync(
			int driverId, Stream photoStream, string fileName, string contetntType, 
			long fileLength, CancellationToken cancellation= default )
		{
			if(fileLength > 5 * 1024 * 1024) // 5 MB
			{
				throw new ArgumentException("File size exceeds the limit of 5 MB");
			}
			if(fileLength == 0)
			{
				throw new ArgumentException("File is empty");
			}
			var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg" };
			if(!allowedTypes.Contains(contetntType.ToLower()))
			{
				throw new ArgumentException("Invalid file type. Only JPEG and PNG are allowed.");
			}


			var driver = await _driverRepository.GetDriverByIdAsync(driverId, cancellation);
			var oldPhotoUrl = driver.PhotoUrl;

			var photoUrl = await _fileStorageService.SaveFileAsync(photoStream, fileName, contetntType, $"drivers", cancellation);



			try
			{
				driver.PhotoUrl = photoUrl;

				_driverRepository.UpdateDriver(driver);
				await _unitOfWork.SaveChangesAsync(cancellation);

			}
			catch
			{
				await _fileStorageService.DeleteFileAsync(photoUrl, cancellation);

				throw;
			}

			if(!string.IsNullOrEmpty(oldPhotoUrl)) // hjhj/hjhjh
			{
				await _fileStorageService.DeleteFileAsync(oldPhotoUrl, cancellation);
			}


			return photoUrl;
		}

	}
}
