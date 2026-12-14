using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RouteDTOs;

namespace StepExpress.WebAPI.Controllers
{
	[Authorize]
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class RouteController : ControllerBase
	{
		private readonly IRouteService _routeService;
		//private readonly IMapper _mapper;

		public RouteController(IRouteService routeService)
		{
			_routeService = routeService;
			//_mapper = mapper;
		}

		[AllowAnonymous]
		[HttpGet]
		public async Task<IActionResult> GetAllRoutes()
		{
			var routes = await _routeService.GetAllRoutesAsync();
			return Ok(routes);
		}


		[HttpGet("{id}")]
		public async Task<IActionResult> GetRouteById(int id)
		{
			var route = await _routeService.GetRouteByIdAsync(id);
			if (route == null)
			{
				return NotFound();
			}
			return Ok(route);
		}

		[HttpPost]
		public async Task<IActionResult> CreateRoute(CreateRouteDTO createRouteDTO)
		{
			await _routeService.CreateRouteAsync(createRouteDTO);
			return Created();
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateRoute(int id, UpdateRouteDTO updateRouteDTO)
		{
			await _routeService.UpdateRouteAsync(id, updateRouteDTO);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteRoute(int id)
		{
			await _routeService.DeleteRouteAsync(id);
			return NoContent();
		}


	}
}
