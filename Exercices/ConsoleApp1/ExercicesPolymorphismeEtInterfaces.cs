using System.Numerics;

namespace Exercices;

/*
 Exercice 1 : Surcharge de méthodes (polymorphisme à compilation)
Crée une classe MathOperations avec des méthodes Multiply pour multiplier des
nombres. Implémente les surcharges suivantes :
    1. Multiply(int a, int b) qui retourne la multiplication de deux entiers.
    2. Multiply(double a, double b) qui retourne la multiplication de deux nombres décimaux.
    3. Multiply(int a, int b, int c) qui retourne la multiplication de trois entiers.
 */

public class MathOperations
{
    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public int Multiply(int a, int b, int c)
    {
        return a * b * c;
    }
    
    public double Multiply(double a, double b)
    {
        return a * b;
    }
}

/*
Exercice 2 : Héritage et polymorphisme à exécution
Crée une classe Vehicle avec une méthode StartEngine :
    ● Vehicle a une méthode virtuelle StartEngine() qui affiche "Le moteur du
    véhicule démarre".
    ● Crée deux classes dérivées :
        ○ Car : la méthode StartEngine doit afficher "La voiture démarre son
        moteur".
        ○ Motorcycle : la méthode StartEngine doit afficher "La moto démarre
        son moteur".
Dans une classe principale, crée une liste de Vehicle contenant des objets Car et
Motorcycle. Parcours la liste et appelle la méthode StartEngine() sur chaque élément.
*/

public class Vehicle
{
    public virtual void StartEngine()
    {
        Console.WriteLine("Le moteur du véhicule démarre");
    }
}

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("La voiture démarre son moteur");
    }
}

public class MotorCycle : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("La moto démarre son moteur");
    }
}

/*
Exercice 3 : Gestion d'animaux avec polymorphisme
Crée une classe de base Animal avec une méthode virtuelle MakeSound() :
    ● Animal a une méthode MakeSound() qui affiche "Un bruit générique
    d'animal".
    ● Crée les classes Dog et Cat dérivant de Animal, en redéfinissant MakeSound :
        ○ Dog affiche "Le chien aboie".
        ○ Cat affiche "Le chat miaule".
Dans le programme principal :
    ● Crée une méthode DescribeAnimal(Animal animal) qui prend un Animal et
    appelle sa méthode MakeSound().
    ● Passe un objet Dog et Cat à DescribeAnimal
*/

public class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Un bruit générique d'animal");
    }
}

public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Le chien aboie");
    }
}

public class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Le chat miaule");
    }
}

/*
Exercice 4 : Interface et polymorphisme
Crée une interface IDrawable avec une méthode Draw(). Implémente cette interface
dans :
    ● Une classe Circle avec Draw() affichant "Dessiner un cercle".
    ● Une classe Square avec Draw() affichant "Dessiner un carré".
Dans le programme principal, crée une liste d'objets IDrawable contenant des instances
de Circle et Square, puis appelle la méthode Draw() sur chaque élément.
*/

public interface IDrawable
{
    void Draw();
}

public class Circle : IDrawable
{
    public void Draw()
    {
        Console.WriteLine("Dessiner un cercle");
    }
}

public class Square : IDrawable
{
    public void Draw()
    {
        Console.WriteLine("Dessiner un carré");
    }
}

/*
Exercice 5 : Notification simple avec une interface
    1. Interface INotifier
    Créez une interface appelée INotifier avec une méthode :
        ○ SendNotification(string message) : void
        Cette méthode prendra un message en paramètre et affichera une
        notification.
    2. Classes implémentant l'interface
    Implémentez l'interface INotifier dans deux classes :
        ○ EmailNotifier :
            ■ SendNotification affiche : Email sent: [message].
        ○ SMSNotifier :
            ■ SendNotification affiche : SMS sent: [message].
    3. Fonction générique
    Créez une fonction appelée Notify(INotifier notifier, string message)
    qui :
        ○ Appelle la méthode SendNotification(string message) de l'objet
        passé en paramètre.
    4. Test de la fonction
    Dans le programme principal :
        ○ Créez un objet EmailNotifier et un objet SMSNotifier.
        ○ Appelez la fonction Notify() avec chaque type de notifier et un message.
            Par exemple : Notify(new EmailNotifier(), "Your order has been shipped!");.
*/

public interface INotifier
{
    void SendNotification(string message);
}

public class EmailNotifier : INotifier
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Email sent: {message}");
    }
}

public class SMSNotifier : INotifier
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"SMS sent: {message}");
    }
}