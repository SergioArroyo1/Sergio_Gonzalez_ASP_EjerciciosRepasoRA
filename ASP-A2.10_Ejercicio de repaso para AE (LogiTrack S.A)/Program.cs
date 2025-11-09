public abstract class Envio
{

    public string Descripcion { get; set; }

  
    private double peso;
    public double Peso
    {
        get { return peso; }
        set { peso = (value >= 0) ? value : 0.0; }
    }
    public double CostoBase
    {
        get { return 2.0; } // € por kilogramo
    }
    public Envio(string descripcion, double peso)
    {
        Descripcion = descripcion;
        Peso = peso;
    }
    public abstract double CalcularCostoTotal();

    public override string ToString()
    {
        return $"Descripción: {Descripcion}, Peso: {Peso} kg, Costo base/kg: {CostoBase} €";
    }
}

public class PaqueteEstandar : Envio
{
    private double TarifaPlana;
    public double TarifaPlanaProp
    {
        get { return TarifaPlana; }
        set { TarifaPlana = (value >= 0) ? value : 0.0; }
    }
    public PaqueteEstandar(string descripcion, double peso, double tarifaPlanaProp)
        : base(descripcion, peso)
    {
        TarifaPlanaProp = tarifaPlanaProp;
    }
    public override double CalcularCostoTotal()
    {
        return (CostoBase + TarifaPlana);
    }
    public override string ToString()
    {
        return $"[Paquete Estándar] {base.ToString()}, Costo Total: {CalcularCostoTotal()} €, TarifaPlana: {TarifaPlana}";
        }
}

public class PaqueteExpress : Envio
{
    protected double recargoUrgencia;
    public double RecargoUrgencia
    {
        get { return recargoUrgencia; }
        set { recargoUrgencia = (value >= 0) ? value : 0.0; }
    }
    public PaqueteExpress(string descripcion, double peso, double recargoUrgencia)
        : base(descripcion, peso)
    {
        RecargoUrgencia = recargoUrgencia;
    }
    public override double CalcularCostoTotal()
    {
        return (CostoBase + RecargoUrgencia) * Peso;
    }
    public override string ToString()
    {
        return $"[Paquete Express] {base.ToString()}, Costo Total: {CalcularCostoTotal()} €, Recargo Urgencia: {RecargoUrgencia}";
    }
}

class Programa
{
    static void Main()
    {
        List<Envio> envios = new List<Envio>();
        int opcion;

        do
        {
            Console.WriteLine("\nMENÚ DE ENVÍOS");
            Console.WriteLine("1. Crear envío");
            Console.WriteLine("2. Ver costos individuales");
            Console.WriteLine("3. Calcular ingreso total");
            Console.WriteLine("4. Salir");
            Console.Write("Selecciona una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Descripción del envío: ");
                    string descripcion = Console.ReadLine();
                    Console.Write("Peso (kg): ");
                    double peso = double.Parse(Console.ReadLine());

                    Console.Write("Tipo de paquete (1 = Estándar, 2 = Express): ");
                    int tipo = int.Parse(Console.ReadLine());

                    if (tipo == 1)
                    {
                        Console.Write("Tarifa plana (€): ");
                        double tarifa = double.Parse(Console.ReadLine());
                        envios.Add(new PaqueteEstandar(descripcion, peso, tarifa));
                    }
                    else if (tipo == 2)
                    {
                        Console.Write("Recargo urgencia (€/kg): ");
                        double recargo = double.Parse(Console.ReadLine());
                        envios.Add(new PaqueteExpress(descripcion, peso, recargo));
                    }
                    else
                    {
                        Console.WriteLine("Tipo no válido.");
                    }
                    break;

                case 2:
                    Console.WriteLine("\n--- COSTOS INDIVIDUALES ---");
                    foreach (Envio e in envios)
                    {
                        Console.WriteLine(e.ToString());
                        Console.WriteLine($"Costo total: {e.CalcularCostoTotal():0.00} €\n");
                    }
                    break;

                case 3:
                    double total = 0;
                    foreach (Envio e in envios)
                        total += e.CalcularCostoTotal();
                    Console.WriteLine($"\nIngreso total: {total:0.00} €");
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

        } while (opcion != 4);
    }
}


