namespace AnimalShelterAPI.Models;


public abstract class Animal
{
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public int Age { get; set; }

public abstract string Speak();


public virtual string Info()
{
return $"#{Id}: {Name}, {Age} ano(s)";
}
}