using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Interfaces
{
	public interface IRouteRepository
	{
		Task<ICollection<Route>> GetAllRoutesAsync();
		Task<Route> GetRouteById(int id);
		Task CreateRouteAsync(Route route);
		void UpdateRoute(Route route);
		void DeleteRoute(Route route);
		void CompleteRoute(Route route);

	}
}
