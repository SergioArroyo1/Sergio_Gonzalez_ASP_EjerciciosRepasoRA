using System;

public abstract class Vehiculo
{
    public String Matricula { get; set; }
    private double consumo;
    public double Consumo
    {
        get { return consumo; }
        set
        {
            consumo = (value >= 0) ? value : 0.0;
        }
    }
    public double CostoOperacionalBase
    {
        get { return 0.15; } // €/litro
    }
    public Vehiculo(string matricula, double consumo)
    {
        Matricula = matricula;
        Consumo = consumo;
    }
    public abstract double CalcularCostoPorKm();

    public override string ToString()
    {
        return $"Matrícula: {Matricula}, Consumo: {Consumo} L/100km, Costo base: {CostoOperacionalBase} €/L";
    }


    public abstract class VehiculoPasajeros : Vehiculo
    {
        private int capacidadMaxima;
        public int CapacidadMaxima
        {
            get { return capacidadMaxima; }
            set { capacidadMaxima = (value >= 0) ? value : 0; }
        }

        public VehiculoPasajeros(string matricula, double consumo, int capacidad)
            : base(matricula, consumo)
        {
            CapacidadMaxima = capacidad;
        }

        public override string ToString()
        {
            return base.ToString() + $", Capacidad máxima: {CapacidadMaxima} pasajeros";
        }
    }

    public abstract class VehiculoCarga : Vehiculo
    {
        private double peajeAnual;
        public double PeajeAnual
        {
            get { return peajeAnual; }
            set { peajeAnual = (value >= 0) ? value : 0.0; }
        }

        public VehiculoCarga(string matricula, double consumo, double peaje)
            : base(matricula, consumo)
        {
            PeajeAnual = peaje;
        }

        public override string ToString()
        {
            return base.ToString() + $", Peaje anual: {PeajeAnual} €";
        }
    }
    public class Autobus : VehiculoPasajeros
    {
        private const double FactorDesgaste = 1.2;

        public Autobus(string matricula, double consumo, int capacidad)
            : base(matricula, consumo, capacidad)
        {
        }

        public override double CalcularCostoPorKm()
        {
            return (Consumo / 100.0) * CostoOperacionalBase * FactorDesgaste;
        }

        public override string ToString()
        {
            return $"[AUTOBÚS] {base.ToString()}, Factor desgaste: {FactorDesgaste}";
        }
    }

    public class Camion : VehiculoCarga
    {
        public Camion(string matricula, double consumo, double peaje)
            : base(matricula, consumo, peaje)
        {
        }

        public override double CalcularCostoPorKm()
        {
            return (Consumo / 100.0) * CostoOperacionalBase + (PeajeAnual / 100000.0);
        }

        public override string ToString()
        {
            return $"[CAMIÓN] {base.ToString()}";
        }
    }

class Programa
    {
        static void Main()
        {
            List<Vehiculo> flota = new List<Vehiculo>();

            while (true)
            {
                Console.WriteLine("\nGESTIÓN DE FLOTA FLEETMANAGER S.A.");
                Console.WriteLine("1. Registrar vehículo");
                Console.WriteLine("2. Ver costos operacionales");
                Console.WriteLine("3. Calcular costo total de flota (100,000 km)");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out int opcion))
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        RegistrarVehiculo(flota);
                        break;

                    case 2:
                        MostrarCostos(flota);
                        break;

                    case 3:
                        CalcularCostoTotalFlota(flota);
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        return;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                }
            }
           

        static void RegistrarVehiculo(List<Vehiculo> flota)
        {
            Console.Write("\nTipo de vehículo (1 = Autobús, 2 = Camión): ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Matrícula: ");
            string matricula = Console.ReadLine();

            Console.Write("Consumo (L/100km): ");
            double consumo = double.Parse(Console.ReadLine());

            if (tipo == 1)
            {
                Console.Write("Capacidad máxima (pasajeros): ");
                int capacidad = int.Parse(Console.ReadLine());
                flota.Add(new Autobus(matricula, consumo, capacidad));
                Console.WriteLine("Autobús registrado correctamente.");
            }
            else if (tipo == 2)
            {
                Console.Write("Peaje anual (€): ");
                double peaje = double.Parse(Console.ReadLine());
                flota.Add(new Camion(matricula, consumo, peaje));
                Console.WriteLine("Camión registrado correctamente.");
            }
            else
            {
                Console.WriteLine("Tipo no válido.");
            }
        }

        static void MostrarCostos(List<Vehiculo> flota)
        {
            Console.WriteLine("\nCOSTOS OPERACIONALES POR VEHÍCULO");
            foreach (Vehiculo v in flota)
            {
                Console.WriteLine(v.ToString());
                Console.WriteLine($"Costo por km: {v.CalcularCostoPorKm():0.0000} €\n");
            }
        }

        static void CalcularCostoTotalFlota(List<Vehiculo> flota)
        {
            const double kmTotales = 100000.0;
            double total = 0.0;

            foreach (Vehiculo v in flota)
                total += v.CalcularCostoPorKm() * kmTotales;

            Console.WriteLine($"\nCosto total estimado de la flota (100,000 km por vehículo): {total:0.00} €");
        }
    }


}



