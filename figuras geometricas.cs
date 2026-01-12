using System;
using System.Collections.Generic;

// Clase base abstracta
public abstract class Figura
{
    // Método abstracto que debe ser implementado por las subclases
    public abstract double CalcularArea();
}

// Clase derivada: Rectangulo
public class Rectangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Rectangulo(double @base, double altura)
    {
        Base = @base;
        Altura = altura;
    }

    public override double CalcularArea()
    {
        return Base * Altura;
    }
}

// Clase derivada: Circulo
public class Circulo : Figura
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        // Crear una lista de objetos de tipo Figura
        List<Figura> figuras = new List<Figura>
        {
            new Rectangulo(5, 3),
            new Circulo(4),
            new Rectangulo(2, 7),
            new Circulo(2.5)
        };

        // Recorrer la lista y llamar al método CalcularArea() para cada objeto
        for (int i = 0; i < figuras.Count; i++)
        {
            double area = figuras[i].CalcularArea();
            Console.WriteLine($"Figura {i + 1}: Área = {area:F2}");
        }
    }
}