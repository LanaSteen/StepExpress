using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.RouteDTOs
{
	public class CreateRouteDTO
	{
		public string Origin { get; set; }
		public string Destination { get; set; }
		public double Distance { get; set; }
		//public bool Completed { get; set; }
		public int DriverId { get; set; }
		public int TruckId { get; set; }
	}
}
