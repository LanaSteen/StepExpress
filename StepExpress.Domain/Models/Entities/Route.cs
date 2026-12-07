using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.Entities
{
	public class Route
	{

		public int Id { get; set; }
		public string Origin { get; set; }
		public string Destination { get; set; }
		public double Distance { get; set; }
		public bool Completed { get; set; }
		public int DriverId { get; set; } // fk 5
		public Driver Driver { get; set; }  // navigation property
		public int TruckId { get; set; }  //fk
		public Truck Truck { get; set; }  // navigation property
	}
}
