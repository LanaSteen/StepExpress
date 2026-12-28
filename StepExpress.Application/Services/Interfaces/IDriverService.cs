using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IDriverService
	{
		Task<ICollection<DriverDto>> GetAllDriversAsync();
		Task<DriverDto> GetDriverByIdAsync(int id);
		Task<DriverWithPhotoDTO> GetDriverByIdWithPhotoAsync(int id);
		Task CreateDriverAsync(CreateDriverDTO createDriverDTO);
		Task UpdateDriverAsync(int id, UpdateDriverDTO updateDriverDTO);
		Task DeleteDriverAsync(int id, CancellationToken ct);
		Task<bool> LinkUserToDriver(int driverId, UserEmailDTO dto);
		Task<string> UploadPhotoAsync(
			int driverId, Stream photoStream, string fileName, string contetntType,
			long fileLength, CancellationToken cancellation = default);

	}
}
