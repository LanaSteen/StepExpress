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

		[HttpGet("{id}")]
		public async Task<IActionResult> GetDriverById(int id)
		{
			var driver = await _driverService.GetDriverByIdAsync(id);
			if (driver == null)
			{
				return NotFound();
			}
			return Ok(driver);
		}

		[HttpPost]
		public async Task<IActionResult> CreateDriver(CreateDriverDTO createDriverDTO)
		{
			await _driverService.CreateDriverAsync(createDriverDTO);
			return Created();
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
		public async Task<IActionResult> DeleteDriver(int id)
		{
			await _driverService.DeleteDriverAsync(id);
			return NoContent();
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
	}
}
