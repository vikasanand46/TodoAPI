using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Todo.Domain.DomainEntities;
using Todo.Infrastructure.Persistance.Entities;

namespace Todo.Infrastructure.Mappers
{
    public class UserMappingExtension : Profile
    {
        protected UserMappingExtension()
        {
            CreateMap<User, UserDomain>();
        }

        protected internal UserMappingExtension(string profileName) : base(profileName)
        {
        }
    }
}
