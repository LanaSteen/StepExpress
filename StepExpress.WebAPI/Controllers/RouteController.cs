using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Enums;

namespace StepExpress.WebAPI.Controllers
{
	//[Authorize]
	[Route("api/[controller]/[action]")]
	[ApiController]
	public class RouteController : ControllerBase
	{
		private readonly IRouteService _routeService;
		private readonly UserManager<IdentityUser> _userManager;
		//private readonly IMapper _mapper;

		public RouteController(IRouteService routeService, UserManager<IdentityUser> userManager	)
		{
			_routeService = routeService;
			_userManager = userManager;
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

		[Authorize(Roles ="SuperAdmin")]
		[HttpPut("{id}")]
		public async Task<IActionResult> CompleteRouteByAdmin(int id)
		{
			await _routeService.CompleteRouteAsync(id);
			return NoContent();
		}

		///  error  todo 

		[Authorize(Roles = "Driver")]
		[HttpPut("{id}")]
		public async Task<IActionResult> CompliteRouteByDriver(int id)
		{
			//var claims = _userManager.GetClaimsAsync(await _userManager.GetUserAsync(User));
			await _routeService.CompleteRouteByDriverAsync(id);
			return NoContent();
		}

		/// complite by driver

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteRoute(int id)
		{
			await _routeService.DeleteRouteAsync(id);
			return NoContent();
		}


	}
}
