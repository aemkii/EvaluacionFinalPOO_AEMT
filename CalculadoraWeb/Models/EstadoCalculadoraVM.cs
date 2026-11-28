namespace CalculadoraWeb.Models{
    public class EstadoCalculadoraVM
{
    public double? Numero1{get; set;}
    public double? Numero2{get; set;}
    public string? Operacion{get; set;}="Suma";
    public string? ResultadoTexto{get;set;}
    public string? Error{get;set;}
    public List<string> historialOperaciones{get;set;} =new();

    public void LimpiarCampos()
        {
            Numero1 = null;
            Numero2 = null;
            Operacion = "Suma";
        }
}

}