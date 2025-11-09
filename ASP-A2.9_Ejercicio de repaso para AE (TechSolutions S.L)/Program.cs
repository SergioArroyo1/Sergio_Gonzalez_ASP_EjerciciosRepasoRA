using System;


public abstract class Empleado
{
    private double SalarioBase;
    private string Nombre { get; set; }
    public double salarioBase { get { return SalarioBase; } set { SalarioBase = value < 0 ? 0.0 : value; } }

    protected Empleado(string nombre, double salarioBase)
    {
        this.Nombre = nombre;
        this.salarioBase = salarioBase;
    }

    public abstract double CalcularNomina();

    public override string ToString()
    {
        return $"Nombre: {Nombre}, Salario Base: {salarioBase}";
    }


}
public class EmpleadoBase : Empleado
{
    public EmpleadoBase(string nombre, double salarioBase) : base(nombre, salarioBase)
    {
    }
    public override double CalcularNomina()
    {
        return salarioBase;
    }
}


public class EmpleadoFijo : Empleado
{
    private double BonoAnual;
    public double bonoAnual { get { return BonoAnual; } set { BonoAnual = value < 0 ? 0.0 : value; } }

    public EmpleadoFijo(string nombre, double salarioBase, double bonoAnual) : base(nombre, salarioBase)
    {
        this.bonoAnual = bonoAnual;
    }

    public override double CalcularNomina()
    {
        return salarioBase + (bonoAnual / 12);
    }

    public override string ToString()
    {
        return base.ToString() + $", Bono Anual: {bonoAnual}";
    }
}

public class EmpleadoPorHoras : Empleado
{
    public double horasTrabajadas;
    public double tarifaPorHora;
    public EmpleadoPorHoras(string nombre, double salarioBase, double horasTrabajadas, double tarifaPorHora) : base(nombre, salarioBase)
    {
        this.horasTrabajadas = horasTrabajadas;
        this.tarifaPorHora = tarifaPorHora;
    }
    public override double CalcularNomina()
    {
        return salarioBase + (horasTrabajadas * tarifaPorHora);
    }
    public override string ToString()
    {
        return base.ToString() + $", Horas Trabajadas: {horasTrabajadas}, Tarifa por Hora: {tarifaPorHora}";
    }

}

public class Programa
{
    public static void Main(String[] args)
    {
        List<Empleado> empleados = new List<Empleado>();

        while (true)
        {
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("1. Agregar Empleado Fijo");
            Console.WriteLine("2. Agregar Empleado Por Horas");
            Console.WriteLine("3. Agregar Empleado Base");
            Console.WriteLine("4. Mostrar Nóminas");
            Console.WriteLine("5. Coste total de nominas");
            Console.WriteLine("6. Salir");
            Console.WriteLine("Opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Opción no válida. Intente de nuevo.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Nombre: ");
                    string nombreFijo = Console.ReadLine();
                    Console.Write("Salario Base: ");
                    double salarioBaseFijo = double.Parse(Console.ReadLine());
                    Console.Write("Bono Anual: ");
                    double bonoAnual = double.Parse(Console.ReadLine());
                    empleados.Add(new EmpleadoFijo(nombreFijo, salarioBaseFijo, bonoAnual));
                    break;
                case 2:
                    Console.Write("Nombre: ");
                    string nombreHoras = Console.ReadLine();
                    Console.Write("Salario Base: ");
                    double salarioBaseHoras = double.Parse(Console.ReadLine());
                    Console.Write("Horas Trabajadas: ");
                    double horasTrabajadas = double.Parse(Console.ReadLine());
                    Console.Write("Tarifa por Hora: ");
                    double tarifaPorHora = double.Parse(Console.ReadLine());
                    empleados.Add(new EmpleadoPorHoras(nombreHoras, salarioBaseHoras, horasTrabajadas, tarifaPorHora));
                    break;
                case 3:
                    Console.Write("Nombre: ");
                    string nombreBase = Console.ReadLine();
                    Console.Write("Salario Base: ");
                    double salarioBase = double.Parse(Console.ReadLine());
                    empleados.Add(new EmpleadoBase(nombreBase, salarioBase));
                    break;
                case 4:
                    foreach (var empleado in empleados)
                    {
                        Console.WriteLine(empleado.ToString());
                        Console.WriteLine($"Nómina: {empleado.CalcularNomina()}");
                    }
                    break;
                case 5:
                    double costeTotal = 0;
                    foreach (var empleado in empleados)
                    {
                        costeTotal += empleado.CalcularNomina();
                    }
                    Console.WriteLine($"Coste total de nóminas: {costeTotal}");
                    break;
                case 6:
                    return;

                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;

            }
        }

    }


}
