using MediatR;

namespace CleanArchitecture.Application.Features.Customers.Commands.CreateCustomer;

public class CreateCustomerCommand : IRequest<int>
{
    public string Name { get; set; }
    public string Email { get; set; }
}
