using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("Baza principala (b1, intre 2 si 16):");
        int b1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Baza destinatie (b2, intre 2 si 16):");
        int b2 = int.Parse(Console.ReadLine()); 

        if (b1 < 2 || b1 > 16 || b2 < 2 || b2 > 16)
        {
            Console.WriteLine("Baza trebuie sa fie intre 2 si 16.");
            return;
        }
        {
        }
        Console.Write($"Numarul in baza {b1} (ex:A.B): ");
        string imput = Console.ReadLine().ToUpper();
        string[] part = imput.Split('.');
        string intPart = part[0];
        string fracPart = part.Length > 1 ? part[1] : "";

        //Convertim partea intreaga din b1 in baza 10
        int intDecimal = Convert.ToInt32(intPart, b1);

        //Convertim partea fractionara din b1 in baza 10
        double fracDecimal = 0;
        for (int i = 0; i < fracPart.Length; i++)
        {
            int digit = Convert.ToInt32(fracPart[i].ToString(), b1);
            fracDecimal += digit / Math.Pow(b1, i + 1);
        }
        double totalDecimal = intDecimal + fracDecimal;


        //Convertim partea intreaga din baza 10 in b2
        string intconverted = Convert.ToString(intDecimal, b2).ToUpper();

        //Convertim partea fractionara din baza 10 in b2
        string fracconverted = "";
        double fracPartTemp = fracDecimal;
        int precision = 10; // Precizia pentru partea fractionara
        int count = 0;



        string result = fracconverted.Length > 0 ? $"{intconverted}.{fracconverted}" : intconverted;
        Console.WriteLine($"Numarul in baza {b2}: {result}");

        //asteptam o tasta pentru a inchide
        Console.WriteLine("Apasati o tasta pentru a inchide...");
        Console.ReadKey();




    }
}
