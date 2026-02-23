using Recomenda.Domain.Entities.Commom;

namespace Recomenda.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; }
    
    public string Email { get; private set; }
    
    public string Password { get; private set; }
    
}