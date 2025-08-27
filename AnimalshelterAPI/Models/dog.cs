namespace AnimalShelterAPI.Models;


public class Dog : Animal
{
public string Breed { get; set; } = string.Empty;


public override string Speak() => "Au au!";


public override string Info()
{
return base.Info() + (string.IsNullOrWhiteSpace(Breed) ? string.Empty : $", raça: {Breed}");
}
}