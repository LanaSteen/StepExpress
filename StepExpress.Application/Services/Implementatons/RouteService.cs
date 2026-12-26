using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class RouteService : IRouteService
	{


		private readonly IRouteRepository _routeRepository;
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;

		public RouteService(
			IRouteRepository routeRepository,
			IMapper mapper,
			IUnitOfWork unitOfWork)
		{
			_routeRepository = routeRepository;
			_mapper = mapper;
			_unitOfWork = unitOfWork;
		}


		public async Task<ICollection<RouteDTO>> GetAllRoutesAsync()
		{
			var routes = await _routeRepository.GetAllRoutesAsync();
			return _mapper.Map<ICollection<RouteDTO>>(routes);
		}

		public async Task<RouteDTO> GetRouteByIdAsync(int id)
		{
			if (id <= 0)
			{
				throw new ArgumentException("Invalid route ID.");
			}
			var route = await _routeRepository.GetRouteById(id);
			if (route == null)
			{
				throw new KeyNotFoundException($"Route with ID {id} not found.");
			}
			return _mapper.Map<RouteDTO>(route);
		}


		public async Task CreateRouteAsync(CreateRouteDTO createRouteDTO)
		{
			if (createRouteDTO == null)
			{
				throw new ArgumentNullException(nameof(createRouteDTO), "CreateRouteDTO cannot be null.");
			}
			var route = _mapper.Map<Route>(createRouteDTO);
			await _routeRepository.CreateRouteAsync(route);
			await _unitOfWork.SaveChangesAsync();
		}


		public async Task UpdateRouteAsync(int id, UpdateRouteDTO updateRouteDTO)
		{
			if (updateRouteDTO == null)
			{
				throw new ArgumentNullException(nameof(updateRouteDTO), "UpdateRouteDTO cannot be null.");
			}
			var existingRoute = await _routeRepository.GetRouteById(id);
			if (existingRoute == null)
			{
				throw new KeyNotFoundException($"Route with ID {id} not found.");
			}
			_mapper.Map(updateRouteDTO, existingRoute);
			_routeRepository.UpdateRoute(existingRoute);
			await _unitOfWork.SaveChangesAsync();
		}

		public async Task DeleteRouteAsync(int id)
		{
			var existingRoute = await _routeRepository.GetRouteById(id);
			if (existingRoute == null)
			{
				throw new KeyNotFoundException($"Route with ID {id} not found.");
			}
			_routeRepository.DeleteRoute(existingRoute);
			await _unitOfWork.SaveChangesAsync();
		}


		public async Task CompleteRouteAsync(int id)
		{
			var existingRoute = await _routeRepository.GetRouteById(id);
			if (existingRoute == null)
			{
				throw new KeyNotFoundException($"Route with ID {id} not found.");
			}
			existingRoute.Completed = true;
			_routeRepository.CompleteRoute(existingRoute);
			await _unitOfWork.SaveChangesAsync();
		}


		// todo check driver email  from token
		public async Task CompleteRouteByDriverAsync(int id, string userId)
		{
			var existingRoute = await _routeRepository.GetRouteById(id);
			if (existingRoute == null)
			{
				throw new KeyNotFoundException($"Route with ID {id} not found.");
			}

			//existingRoute.Driver.Email
			if (existingRoute.Driver == null || existingRoute.Driver.ApplicationUserId != userId)
			{
				throw new UnauthorizedAccessException("You are not the owner of this route.");
			}

			existingRoute.Completed = true;
			_routeRepository.CompleteRoute(existingRoute);
			await _unitOfWork.SaveChangesAsync();
		}
	}
}
