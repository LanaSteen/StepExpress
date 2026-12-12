using AutoMapper;
using StepExpress.Domain.Models.DTOs.UserDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
	public class UserProfile : Profile
	{

		public UserProfile()
		{
			CreateMap<RegisterDTO, ApplicationUser>().ReverseMap();
			CreateMap<LoginDTO, ApplicationUser>().ReverseMap();
		}
	}
}
