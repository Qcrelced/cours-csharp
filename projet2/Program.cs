using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using System.Diagnostics;

var nombreExec = 10;
string[] resolutions = { "1080", "720", "480" };
int[] tailles = { 1080, 720, 480 };

var outputDir = @"output";
Directory.CreateDirectory(outputDir);

var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "asset");
var fichiers = Directory.GetFiles(folderPath);

for (int exec = 0; exec < nombreExec; exec++)
{
    // Version séquentielle
    var sw = Stopwatch.StartNew();
    foreach (var fichier in fichiers)
    {
        var image = SixLabors.ImageSharp.Image.Load(fichier); //Chargement de l'image
        for (int i = 0; i < tailles.Length; i++)
        {
            string outPath = Path.Combine(outputDir, $"{Path.GetFileNameWithoutExtension(fichier)}_{resolutions[i]}.jpg");//Création de path de sortie
            SaveResized(image, tailles[i], outPath); //Appel de la méthode de redimensionnement
        }
    }
    sw.Stop();
    Console.WriteLine($"Séquentiel : {sw.ElapsedMilliseconds} ms");

    // Version optimisée
    sw = Stopwatch.StartNew();
    //ForEach parallèle 
    Parallel.ForEach(fichiers, fichier =>
    {
        var image = SixLabors.ImageSharp.Image.Load(fichier); //Chargement de l'image
        for (int i = 0; i < tailles.Length; i++)
        {
            string outPath = Path.Combine(outputDir, $"{Path.GetFileNameWithoutExtension(fichier)}_{resolutions[i]}_parallel.jpg"); //Création de path de sortie
            SaveResized(image, tailles[i], outPath); //Appel de la méthode de redimensionnement
        }
    });
    sw.Stop();
    Console.WriteLine($"Parallélisé : {sw.ElapsedMilliseconds} ms");
}

void SaveResized(SixLabors.ImageSharp.Image src, int maxSize, string outputPath)
{
    using var clone = src.Clone(ctx =>
    {
        ctx.Resize(new ResizeOptions
        {
            Mode = ResizeMode.Max,
            Size = new Size(maxSize, maxSize),
        });
    });
    var encoder = new JpegEncoder { Quality = 85 };
    clone.Save(outputPath, encoder);
}