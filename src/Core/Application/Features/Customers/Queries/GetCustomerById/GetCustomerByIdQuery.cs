using MediatR;

namespace CleanArchitecture.Application.Features.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<CustomerDto>
{
    public int Id { get; set; }
}
