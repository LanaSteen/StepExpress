using StepExpress.Domain.Models.DTOs.RouteDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Interfaces
{
	public interface IRouteService
	{
		Task<ICollection<RouteDTO>> GetAllRoutesAsync();
		Task<RouteDTO> GetRouteByIdAsync(int id);
		Task CreateRouteAsync(CreateRouteDTO createRouteDTO);
		Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO);
		Task DeleteRouteAsync(int id);
	    Task CompleteRouteAsync(int id);
		Task CompleteRouteByDriverAsync(int id, string userId);
	}
}
