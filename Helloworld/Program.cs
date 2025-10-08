using System.Data;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Entrer un nombre");
        var calcul = Console.ReadLine();

        try
        {
            new DataTable();
            var resultat = Convert.ToDouble(new DataTable().Compute(calcul, ""));
            Console.WriteLine($"Résultat : {resultat}");
        }
        catch (Exception e)
        {
            Console.WriteLine("Erreur de calcul : " + e.Message);
        }

        Console.Read();
    }
}
