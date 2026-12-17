using AutoMapper;
using DailySpeak.Domain.Entities;
using DailySpeak.Infra.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySpeak.Infra.Mapping
{
    public class EntityMappingProfile: Profile
    {
        public EntityMappingProfile() { 
            
            CreateMap<UserEntity, User>()
                .ReverseMap();
        }
    }
}
