using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.TruckDTOs;

namespace StepExpress.WebAPI.Controllers
{
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class TruckController : ControllerBase
	{
		private readonly ITruckService _truckService;

		public TruckController(ITruckService truckService)
		{
			_truckService = truckService;
		}


		[HttpGet]
		public async Task<IActionResult> GetAllTrucks()
		{
			var trucks = await _truckService.GetAllTrucksAsync();
			return Ok(trucks);
		}
		
		[HttpGet("{id}")]
		public async Task<IActionResult> GetTruckById(int id)
		{
			var truck = await _truckService.GetTruckByIdAsync(id);
			return Ok(truck);
		}

		[HttpPost]
		public async Task<IActionResult> CreateTruck(CreateTruckDTO createTruckDTO)
		{
			await _truckService.CreateTruckAsync(createTruckDTO);
			return Created();
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTruck(int id, UpdateTruckDTO updateTruckDTO)
		{
			await _truckService.UpdateTruckAsync(id, updateTruckDTO);
			return Ok();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTruck(int id)
		{
			await _truckService.DeleteTruckAsync(id);
			return Ok();
		}

	}
}
