using AnimalShelterAPI.Models;


public IReadOnlyCollection<Animal> GetAll() => _animals.AsReadOnly();


public Animal? GetById(int id) => _animals.FirstOrDefault(a => a.Id == id);


public Dog AddDog(Dog dog)
{
dog.Id = _nextId++;
_animals.Add(dog);
return dog;
}


public Cat AddCat(Cat cat)
{
cat.Id = _nextId++;
_animals.Add(cat);
return cat;
}


public bool Update(int id, Animal updated)
{
var existing = GetById(id);
if (existing is null) return false;


existing.Name = updated.Name;
existing.Age = updated.Age;



switch (existing, updated)
{
case (Dog exDog, Dog upDog):
exDog.Breed = upDog.Breed;
break;
case (Cat exCat, Cat upCat):
exCat.Indoor = upCat.Indoor;
break;
}
return true;
}


public bool Delete(int id)
{
var existing = GetById(id);
if (existing is null) return false;
_animals.Remove(existing);
return true;
}


public string Speak(int id)
{
var animal = GetById(id);
return animal is null
? "Animal não encontrado"
: $"{animal.Name} diz: {animal.Speak()}"; 
}