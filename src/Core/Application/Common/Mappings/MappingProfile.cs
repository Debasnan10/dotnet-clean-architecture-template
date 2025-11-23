using AutoMapper;
using CleanArchitecture.Application.Features.Customers.Queries.GetCustomerById;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerDto>();
    }
}
