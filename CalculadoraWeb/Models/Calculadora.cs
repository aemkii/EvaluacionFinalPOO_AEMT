using CalculadoraWeb.Models;

public class Operaciones
{
    public double Numero1 {get; set;}
    public double Numero2 {get; set;}

    public double Sumar()  => Numero1 + Numero2;

    public double Restar() => Numero1 - Numero2;

    public double Multiplicar() => Numero1 * Numero2;

    public double Dividir() 
    {
    if (Numero2==0)
        throw new DivideByZeroException("Advertencia, no se pueden realizar divisiones entre cero");
        return Numero1/Numero2;
    }

}