using System.Text.Json;
using System.Xml.Linq;

Console.WriteLine("Convertisseur JSON en XML");

// Lire le JSON
Console.WriteLine("Ecrivez le chemin complet du fichier : ");
var filePath = Console.ReadLine();
string json = File.ReadAllText(filePath);
using JsonDocument jdoc = JsonDocument.Parse(json);

//Converstion en XML du fichier JSON
var xml = new XDocument(
        new XElement("Root",
            from prop in jdoc.RootElement.EnumerateObject()
            select new XElement(prop.Name,
                prop.Value.ValueKind == JsonValueKind.Array
                    ? from item in prop.Value.EnumerateArray()
                        select new XElement("Item",
                            from subProp in item.EnumerateObject()
                            select new XElement(subProp.Name, subProp.Value.ToString())
                        )
                    : prop.Value.ToString()
            )
        )
    );

// recherches via une balise 
Console.WriteLine("Rechercher un tag : ");
var tag = Console.ReadLine();
if (tag == "") tag = "Root";

// recherches via une valeur dans la balise
Console.WriteLine("Rechercher  : un mot");
var recherche = Console.ReadLine();
if (recherche == "") recherche = "";

Console.WriteLine("triez par : 1 (ASC), 2 (DESC)");
var desc = Console.ReadLine();

//recherche
var recherchesXML =
    from line in xml.Descendants(tag) // ici sensible casse
    where line.Value.Contains(recherche, StringComparison.OrdinalIgnoreCase)
    select line;

// Tri
var filtreXML = desc == "2"
    ? recherchesXML.OrderByDescending(xml => xml.Value)
    : recherchesXML.OrderBy(xml => xml.Value);

var resultatXML = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("Root", filtreXML)
                );

Console.WriteLine("Résultat de la conversion : ");
Console.WriteLine(resultatXML.ToString());

// Sauvegarder XML
resultatXML.Save("output.xml");
Console.WriteLine("Fichier XML généré : output.xml");
