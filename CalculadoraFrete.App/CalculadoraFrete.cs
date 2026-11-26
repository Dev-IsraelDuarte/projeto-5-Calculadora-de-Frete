namespace CalculadoraFrete.App;
public class CalculadoraFret
{
public decimal Calcular(decimal pesoKg)
{
if (pesoKg <= 0) throw new ArgumentOutOfRangeException(nameof(pesoKg));
return 8m + 2m * pesoKg;
}
}