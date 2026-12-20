namespace Exercices;
/*
Exercice 1 – Envoi de messages
Contexte
    On veut pouvoir envoyer un message via plusieurs canaux.
Détail
    1. Créer une interface avec une méthode : Envoyer(string message).
    2. Créer trois classes qui implémentent cette interface :
        ○ Email
        ○ SMS
        ○ Chat
    3. Chacune doit afficher différemment l’envoi du message.
    4. Dans le programme principal :
        ○ mettre ces objets dans une liste d’interface
        ○ appeler la méthode Envoyer() sur chacun
 */
public interface IEnvoyer
{
    void Envoyer(string message);
}

public class Email : IEnvoyer
{
    public void Envoyer(string message)
    {
        Console.WriteLine($"Mail envoyé : {message}");
    }
}

public class SMS : IEnvoyer
{
    public void Envoyer(string message)
    {
        Console.WriteLine($"SMS envoyé : {message}");
    }
}

public class Chat : IEnvoyer
{
    public void Envoyer(string message)
    {
        Console.WriteLine($"Chat envoyé : {message}"); 
    }
}

/*
Exercice 2 – Sauvegarde d’objets
Contexte
Certaines entités d’un jeu vidéo doivent être sauvegardées, d'autres non.
Détail
    1. Créer une classe de base “Entite”.
    2. Créer une interface ISauvegardable avec :
        ○ une méthode Sauvegarder()
        ○ un identifiant
    3. Créer plusieurs entités :
        ○ une entité sauvegardable (ex : Joueur)
        ○ une entité non sauvegardable (ex : Ennemi)
    4. Dans le programme principal :
        ○ créer une liste d’entités
        ○ sauvegarder uniquement celles qui implémentent l’interface
*/

public interface ISauvegardable
{
    public string Identifiant { get; set; }
    public void Sauvegarder();
}

public abstract class Entite()
{
    public int Vie { get; init; }
}

public class Joueur(string identifiant) : Entite,  ISauvegardable{
    public string Identifiant { get; set; } = identifiant;
    public void Sauvegarder()
    {
        Console.WriteLine($"Sauvegarder : {Identifiant}");
    }
}

public class Ennemi : Entite
{
    
}