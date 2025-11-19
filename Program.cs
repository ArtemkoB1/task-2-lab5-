using System;
using System.Collections.Generic;
abstract class Animal
{
    public abstract void MakeSound();
    public abstract string Name { get; }
}
class Giraffe : Animal
{
    public override string Name => "Giraffe:";
    public override void MakeSound()
    {
        Console.WriteLine("quiet humming");
    }
}
class Raccoon : Animal
{
    public override string Name => "Raccoon:";
    public override void MakeSound()
    {
        Console.WriteLine("Chitter-chatter!");
    }
}
class Fox : Animal
{
    public override string Name => "Fox:";
    public override void MakeSound()
    {
        Console.WriteLine("Ring-ding-ding-ding-dingering!");
    }
}
class Lion : Animal
{
    public override string Name => "Lion:";
    public override void MakeSound()
    {
        Console.WriteLine("Roar!");
    }
}
class Monkey : Animal
{
    public override string Name => "Monkey:";
    public override void MakeSound()
    {
        Console.WriteLine("Ooh-ooh-aah-aah!");
    }
}
class Elephant : Animal
{
    public override string Name => "Elephant:";
    public override void MakeSound()
    {
        Console.WriteLine("Prrrrrr!");
    }
}
class Zoo
{
    private List<Animal> animals = new List<Animal>();
    public void AddAnimal(Animal a)
    {
        animals.Add(a);
    }
    public void AllAnimalsSounds()
    {
        Console.WriteLine("Sounds of all animals in the zoo:");

        foreach (var a in animals)
        {
            Console.Write($"{a.Name} → ");
            a.MakeSound();
        }
    }
}
class Program
{
    static void Main()
    {
        Zoo zoo = new Zoo();
        zoo.AddAnimal(new Giraffe());
        zoo.AddAnimal(new Raccoon());
        zoo.AddAnimal(new Fox());
        zoo.AddAnimal(new Lion());
        zoo.AddAnimal(new Monkey());
        zoo.AddAnimal(new Elephant());
        zoo.AllAnimalsSounds();
        Console.ReadLine();
    }
}
