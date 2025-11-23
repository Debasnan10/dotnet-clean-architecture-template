using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Domain.Entities;

public class Customer : Entity
{
    public string Name { get; set; }
    public string Email { get; set; }
}
