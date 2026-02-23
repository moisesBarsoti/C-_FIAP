using Recomenda.Domain.Entities.Commom;

namespace Recomenda.Domain.Entities;



public class Movie : BaseEntity
{
    public string Name { get; private set; }
    
    public string Description { get; private set; }
    
    public DateTime LaunchDate { get; private set; }

    public Movie(string name, string description, DateTime launchDate)
    {
        Name = name;

        if (string.IsNullOrEmpty(description)) throw new ArgumentNullException("Description is Empty");
        
        Description = description;
        
        if (launchDate.Year < 1895) throw new Exception("Year must be greater than 1895");
        
        LaunchDate = launchDate;
        
        IsActive = false;
    }

    public string ToString()
    {
        return $"{Name} - {CreatedAt}";
    }
    
}