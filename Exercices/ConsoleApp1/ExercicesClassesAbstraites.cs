namespace Exercices;
    // Une vidéothèque souhaite moderniser son système de location et intégrer les jeux vidéo à
    // son catalogue.
    //     Tous les médias loués (films, séries, jeux) doivent être gérés dans une même base, mais
    //     certaines informations varient selon le type.
    //     Spécificités :
    // ● Chaque média possède des informations communes comme un titre, une année de
    //     sortie, une durée de location et une catégorie.
    // ● Selon le type de média, des informations spécifiques doivent être ajoutées :
        // ○ un film possède une durée ;
        // ○ une série possède un nombre de saisons ;
        // ○ un jeu vidéo indique la plateforme et l’âge recommandé (PEGI).
    // ● La vidéothèque souhaite pouvoir calculer la durée moyenne de location selon le
    // type de média.
    // ● Le programme doit permettre d’afficher les informations détaillées de chaque
    // média loué.

public abstract class MediaLoue(string titre, int anneeDeSortie, int dureeLocation ,string categorie)
{
    protected string Titre { get; init; } = titre;
    protected int AnneeDeSortie { get; init; } =  anneeDeSortie;
    public int DureeLocation { get; set; } =   dureeLocation;
    protected string Categorie { get; init; } = categorie;
}

public class Film(string titre, int anneeDeSortie, int dureeLocation, string categorie, float duree) 
    : MediaLoue(titre, anneeDeSortie, dureeLocation, categorie)
{
    private double Duree { get; init; } =  duree;
    
    public override string ToString()
    {
        return $"{AnneeDeSortie} {Titre} ({Categorie}) {Duree} - Durée de location : {DureeLocation}";
    }
}

public class Serie(string titre, int anneeDeSortie, int dureeLocation, string categorie, int nombreSaisons)
    : MediaLoue(titre, anneeDeSortie, dureeLocation, categorie)
{
    private int NombreSaisons { get; init; } = nombreSaisons;

    public override string ToString()
    {
        return $"{AnneeDeSortie} {Titre} ({Categorie}) - {NombreSaisons} saisons";
    }
}

public class JeuVideo(string titre, int anneeDeSortie, int dureeLocation, string categorie, string plateforme, int pegi)
    : MediaLoue(titre, anneeDeSortie, dureeLocation, categorie)
{
    public string Plateforme { get; init; } = plateforme;
    public int Pegi { get; init; } =  pegi;
    
    public override string ToString()
    {
        return $"{AnneeDeSortie} {Plateforme} {Titre} ({Categorie}) PEGI {Pegi}";
    }
}

public class Catalogue(List<MediaLoue> contenuCatalogue)
{
    private List<MediaLoue> ContenuCatalogue { get; set; } = contenuCatalogue;

    public double GetDureeMoyenneLocationFilm()
    {
        return ContenuCatalogue.Where(m => m.GetType() == typeof(Film))
            .Average(m => m.DureeLocation);
    }

    public double GetDureeMoyenneLocationSerie()
    {
        return ContenuCatalogue.Where(m => m.GetType() == typeof(Serie))
            .Average(m => m.DureeLocation);
    }

    public double GetDureeMoyenneLocationJeuVideo()
    {
        return ContenuCatalogue.Where(m => m.GetType() == typeof(JeuVideo))
            .Average(m => m.DureeLocation);
    }

    public void AfficherContenu()
    {
        foreach (var contenuCatalogue in ContenuCatalogue)
        {
            Console.WriteLine(contenuCatalogue.ToString());
        }
    }
}
