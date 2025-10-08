using DataSources;
using System.Runtime.InteropServices;
using System.Xml.Linq;

var allAlbums = ListAlbumsData.ListAlbums;
var allArtists = ListArtistsData.ListArtists;
const int pageSize = 20;
int activePage = 1;
int albumdisplayed = 0;

// Recherche de l'utilisateur
Console.Write("Votre recherche : ");
var recherche = Console.ReadLine();

var lines = from line in File.ReadAllLines("C:/Users/jimmy/source/repos/Helloworld/LinqExercicePresentationNet8/DataSources/XML/albums.xml")
            where line.Contains(recherche, StringComparison.InvariantCultureIgnoreCase)
            select line;
var albumsXml = new XElement("Root",
    from album in allAlbums
    select new XElement("Album",
        new XElement("AlbumId", album.AlbumId),
        new XElement("title", album.Title)
    ));

static XElement XmlToHTML(string line)
{
    if (line.Contains("AllAlbums", StringComparison.InvariantCultureIgnoreCase))
    {
        return new XElement("Root");
    }
    else if (line.Contains("Album", StringComparison.InvariantCultureIgnoreCase))
    {
        return new XElement("Album", line   );
    } 
    else if (line.Contains("AlbumID", StringComparison.InvariantCultureIgnoreCase))
    {
        return new XElement("AlbumID");
    }
    else if (line.Contains("Title", StringComparison.InvariantCultureIgnoreCase))
    {
        return new XElement("Title");
    } else
    {
        return new XElement("Unknown");
    }
}


//// Utilisation de LinkQ

////var albumFiltered = from album in allAlbums
////                    let albumDisplay = $"Album n°{album.AlbumId} : {album.Title}"
////                    orderby album.AlbumId descending
////                    select albumDisplay;

//var textFile = from line in File.ReadAllLines("C:/Users/jimmy/source/repos/Helloworld/LinqExercicePresentationNet8/DataSources/Text/Albums.txt")
//               where line.Contains(recherche, StringComparison.InvariantCultureIgnoreCase)
//               select line;

//foreach (var line in textFile)
//    Console.WriteLine(line);

//// Affichage des albums
////while (albumdisplayed < allAlbums.Count)
//{
//    // Pagination
//    var albumsPagination = albumFiltered.Skip((activePage) * pageSize)
//        .Take(pageSize);

//    Console.WriteLine("Cliquer sur entrée pour faire défiler.");
//    foreach (var album in albumsPagination)
//    {
//        Console.WriteLine(album);
//        albumdisplayed++;
//    }
//    activePage++;
//    //Console.WriteLine(activePage);
//    Console.ReadLine();
//}
