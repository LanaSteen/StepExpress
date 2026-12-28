using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.UserDTOs;

namespace StepExpress.WebAPI.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class DriverController : ControllerBase
	{

		private readonly IDriverService _driverService;
		public DriverController(IDriverService driverService)
		{
			_driverService = driverService;
		}
		

		[HttpGet]
		public async Task<IActionResult> GetAllDrivers()
		{
			var drivers = await _driverService.GetAllDriversAsync();
			return Ok(drivers);
		}
		///<param name="id"> მძღოლის აიდი</param>
		///<returns>მოთხოვნილი აიდის შესაბამისად მძღოლი</returns>
		///<summary>
		///ეს კონტროლერი მხოლოდ ადმინს შეუძლია გამოძახება
		///</summary>
		[HttpGet("{id}")]
		public async Task<IActionResult> GetDriverById(int id)
		{
			var driver = await _driverService.GetDriverByIdAsync(id);
			if (driver == null)
			{
				return NotFound();
			}
			return Ok(driver);  //200
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetDriverByIdWithPhoto(int id)
		{
			var driver = await _driverService.GetDriverByIdWithPhotoAsync(id);
			if (driver == null)
			{
				return NotFound();
			}
			return Ok(driver);  //200
		}



		[HttpPost]
		public async Task<IActionResult> CreateDriver(CreateDriverDTO createDriverDTO)
		{
			await _driverService.CreateDriverAsync(createDriverDTO);
			return Created();  //201
		}
		
		//[HttpPut("{id}")]
		[HttpPut]
		public async Task<IActionResult> UpdateDriver(
			
		[FromQuery]	int id, [FromBody] UpdateDriverDTO updateDriverDTO)
		{
			await _driverService.UpdateDriverAsync(id, updateDriverDTO);
			return NoContent();
		}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateDriverFromRouteparams(int id, 
			[FromBody] UpdateDriverDTO updateDriverDTO)
		{
			await _driverService.UpdateDriverAsync(id, updateDriverDTO);
			return NoContent();
		}


		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteDriver(int id, CancellationToken ct)
		{
			await _driverService.DeleteDriverAsync(id, ct);
			return NoContent();  // 204
		}


		[Authorize(Roles="SuperAdmin")]
		[HttpPut("{driverId}")]
		public async Task<IActionResult> LinkUserToDriver(int driverId, UserEmailDTO dto)
		{
			var result = await _driverService.LinkUserToDriver(driverId, dto);
			if (result)
			{
				return Ok("User linked to driver successfully");
			}
			return BadRequest("Failed to link user to driver.");
		}




		[HttpPost("{driverId}")]
		[Consumes("multipart/form-data")]
		public async Task<IActionResult> UploadDriverPhoto(int driverId, IFormFile file, CancellationToken cancellationToken)
		{
			if (file == null || file.Length == 0)
			{
				return BadRequest("File is required.");
			}

			await using var stream = file.OpenReadStream();

			var photoUrl = await _driverService.UploadPhotoAsync(driverId, stream, file.FileName, file.ContentType, file.Length, cancellationToken);
			return Ok(new { photoUrl });
		}
	}
}
