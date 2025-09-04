// See https://aka.ms/new-console-template for more information

using System;
using System.Globalization;

class Program
{
  private static bool weiter = true;

  private static void EndProgram()
  {
    weiter = false;
    Console.WriteLine("Programm beendet. Danke!");
  }

  private static void ProzessWiederholen()
  {
    Console.WriteLine("Ein erneuter Versuch");
    weiter = true;
  }

  static void Main()
  {
    Console.WriteLine("Hallo Benutzer!");
    while (weiter)
    {
      Console.WriteLine("Was möchtest du tun?");
      Console.WriteLine("1: Rechnen;");
      Console.WriteLine("2: Fibonacci-Zahl berechnen;");
      Console.WriteLine("3: Beenden;");
      Console.WriteLine("Du kannst den Prozess immer mit der Eingabe von x beenden oder mit c wiederholen.");
      Console.Write("Bitte gib 1, 2 oder 3 ein : ");
      string auswahl = Console.ReadLine();

      if (auswahl == "1")
      {
        RechnerModus();
      }
      else if (auswahl == "2")
      {
        FibonacciModus();
      }
      else if (auswahl == "3" || auswahl == "x")
      {
        EndProgram();
        return;
      }
      else if (auswahl == "c")
      {
        ProzessWiederholen();
        Main();
      }
      else
      {
        Console.WriteLine("Ungültige Eingabe, bitte versuche es erneut.");
      }
    }
  }

  static void RechnerModus()
  {
    Console.WriteLine("Taschenrechner-Modus");
    double num_1 = 0;
    while (true)
    {
      Console.Write("Bitte gib die erste Zahl ein (z.B. 2, 3,14 oder -2): ");
      string input1 = Console.ReadLine();

      if (input1 == "x")
      {
        EndProgram();
        return;
      }

      if (input1 == "c")
      {
        ProzessWiederholen();
        RechnerModus();
        return;
      }

      try
      {
        num_1 = Convert.ToDouble(input1.Replace(".", ","));
        break;
      }
      catch
      {
        Console.WriteLine("Ungültige Eingabe, bitte versuche es erneut.");
      }
    }
    string op = "";
    while (true)
    {
      Console.Write("Bitte gib einen Operator ein (+, -, *, /): ");
      op = Console.ReadLine();

      if (op == "x")
      {
        EndProgram();
        return;
      }

      if (op == "c")
      {
        ProzessWiederholen();
        RechnerModus();
        return;
      }

      if (op == "+" || op == "-" || op == "*" || op == "/")
      {
        break;
      }

      Console.WriteLine("Unbekannter Operator, bitte versuche es erneut.");
    }

    double num_2 = 0;
    while (true)
    {
      Console.Write("Bitte gib die zweite Zahl ein (z.B. 2, 3,14 oder -2): ");
      string input2 = Console.ReadLine();

      if (input2 == "x")
      {
        EndProgram();
        return;
      }

      if (input2 == "c")
      {
        ProzessWiederholen();
        RechnerModus();
        return;
      }

      try
      {
        num_2 = Convert.ToDouble(input2.Replace(".", ","));
        break;
      }
      catch
      {
        Console.WriteLine("Keine gültige Zahl. Bitte versuche es erneut.");
      }
    }

    switch (op)

    {
      case "+":
        Console.WriteLine("Ergebnis: " + (num_1 + num_2));
        break;
      case "-":
        Console.WriteLine("Ergebnis: " + (num_1 - num_2));
        break;
      case "*":
        Console.WriteLine("Ergebnis: " + (num_1 * num_2));
        break;
      case "/":
        if (num_2 == 0)
        {
          Console.WriteLine("Division durch 0 ist nicht erlaubt.");
        }
        else
        {
          Console.WriteLine("Ergebnis: " + (num_1 / num_2));
        }

        break;

      default:
        Console.WriteLine("Unbekannter Operator.");
        return;
    }
  }

  static void FibonacciModus()
  
  {
    Console.WriteLine("Fibonacci-Modus");
    Console.Write("Gib die gewünschte Stelle an (z.B. 40): ");
    string input2 = Console.ReadLine();
    while (true)
    {
      if (input2 == "x")
      {
        EndProgram();
        return;
      }

      if (input2 == "c")
      {
        ProzessWiederholen();
        FibonacciModus();
        return;
      }

      int n;
      try
      {
        n = Convert.ToInt32(input2);
        
      }
      catch
      {
        Console.WriteLine("Ungültige Eingabe, bitte versuche es erneut.");
        FibonacciModus();
        return;
      }
      
      if (n == 0)
      {
        Console.WriteLine("Die 0. Stelle der Fibonacci-Folge ist 0.");
        return;
      }

      if (n == 1)
      {
        Console.WriteLine("Die 1. Stelle der Fibonacci-Folge ist 1.");
        return;
      }
      
      Int128 f_n;
      Int128 f_n2 = 0;
      Int128 f_n1 = 1;


      for (int i = 0; i < n - 1; i++)
      {
        f_n = f_n1 + f_n2;
        f_n2 = f_n1;
        f_n1 = f_n;
      }

      Console.WriteLine(($"Die {n}. Stelle der Fibonacci-Folge ist: {f_n1}."));
      return;
    }
  }
}
