class Program
{
    static void Main(string[] args)
    {

        Zoo myZoo = new Zoo("myZOO");

        Singe singe = new Singe("Singe");
        Chien chien = new Chien("Chien");

        myZoo.ajouterAnimal(chien);
        myZoo.ajouterAnimal(singe);

        myZoo.nourirAnimaux();
        Console.WriteLine("");
    }
}

public class Zoo
{
    public string nom { get; set; }
    public List<Animal> animaux { get; set; } = new List<Animal>();

    public Zoo(string nomZoo)
    {
        nom = nomZoo;
    }

    public void ajouterAnimal(Animal animal)
    {
        animaux.Add(animal);
        Console.WriteLine("L'animal à été ajouté");
    }

    public void nourirAnimaux()
    {
        foreach (Animal animal in animaux)
        {
            animal.nourir();
        }
    }

}

/**
 * Principe d'héritage
 * Classe Animal
 */
public class Animal
{
    protected string nom { get; set; }

    public void nourir()
    {
        Console.WriteLine("L'animal mange");
    }
}

public class Chien : Animal
{
    public Chien(string nouveauNom)
    {
        nom = nouveauNom;
    }

    private void seDeplacer()
    {
        Console.WriteLine("Le chien mange des croquettes");
    }
}

public class Singe : Animal
{    
    public Singe(string nouveauNom)
    {
        nom = nouveauNom;
    }

    private void seDeplacer()
    {
        Console.WriteLine("Le singe mange une banane");
    }
}