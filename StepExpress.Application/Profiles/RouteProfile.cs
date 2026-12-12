using AutoMapper;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
	public class RouteProfile  : Profile
	{
		public RouteProfile()
		{
			CreateMap<CreateRouteDTO, Route>().ReverseMap();
			CreateMap<UpdateRouteDTO, Route>().ReverseMap();
			CreateMap<Route, RouteDTO>().ReverseMap();
		}
	}
}
