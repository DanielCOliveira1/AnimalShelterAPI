namespace AnimalShelterAPI.Models;


public class Cat : Animal
{
public bool Indoor { get; set; } // true = vive dentro de casa


public override string Speak() => "Miau!";


public override string Info()
{
var ambiente = Indoor ? "doméstico" : "externo";
return base.Info() + $", ambiente: {ambiente}";
}
}