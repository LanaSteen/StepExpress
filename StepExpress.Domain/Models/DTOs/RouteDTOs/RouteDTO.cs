using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
	public class RouteDTO
	{
		public int Id { get; set; }
		public string Origin { get; set; }
		public string Destination { get; set; }
		public double Distance { get; set; }
		public bool Completed { get; set; }
		public DriverDto Driver { get; set; }
		public TruckDTO Truck { get; set; }
	}
}
