using System.Drawing;

namespace Polymorfism
{
    internal class Program
    {
        static void Main(string[] args)


        {
         Shape circle = new Circle();       //Skapar ett Circle objekt
         Shape rectangle = new Rectangle(); // Skapar ett Rectangle objekt

            Console.WriteLine("Circle area:" + circle.GetArea());
            Console.WriteLine("Rectangle area:" + rectangle.GetArea());
        }
    }
}


// Skapa en klass Shape med en metod GetArea().
//Skapa subklasser Circle och Rectangle som skriver över GetArea() med enkla beräkningar.
//I Main, skapa ett Circle- och ett Rectangle-objekt och anropa GetArea() på båda.
// 🔧 Debugg-uppgift: Stega igenom och kontrollera hur den rätta versionen av GetArea() körs beroende på objektet.
