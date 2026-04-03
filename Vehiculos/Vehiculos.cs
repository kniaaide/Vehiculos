namespace Vehiculos
{
    // ── Carro ─────────────────────────────────────────────────────
    // Implementa IVehiculo — impuesto: 15% del precio
    public class Carro : IVehiculo
    {
        public string Marca { get; }
        public string Modelo { get; }
        public int Anio { get; }
        public double Precio { get; }
        public int Puertas { get; }

        public string TipoVehiculo => "Carro";

        public Carro(string marca, string modelo, int anio, double precio, int puertas)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
            Puertas = puertas;
        }

        // Polimorfismo: impuesto propio del carro
        public double CalcularImpuesto() => Precio * 0.15;

        public string ObtenerInfo() =>
            $"[CARRO] {Marca} {Modelo} ({Anio}) | Puertas: {Puertas} | " +
            $"Precio: {Precio:C2} | Impuesto: {CalcularImpuesto():C2}";
    }

    // ── Moto ──────────────────────────────────────────────────────
    // Implementa IVehiculo — impuesto: 8% del precio
    public class Moto : IVehiculo
    {
        public string Marca { get; }
        public string Modelo { get; }
        public int Anio { get; }
        public double Precio { get; }
        public string Cilindrada { get; }

        public string TipoVehiculo => "Moto";

        public Moto(string marca, string modelo, int anio, double precio, string cilindrada)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
            Cilindrada = cilindrada;
        }

        // Polimorfismo: impuesto propio de la moto
        public double CalcularImpuesto() => Precio * 0.08;

        public string ObtenerInfo() =>
            $"[MOTO] {Marca} {Modelo} ({Anio}) | Cilindrada: {Cilindrada} | " +
            $"Precio: {Precio:C2} | Impuesto: {CalcularImpuesto():C2}";
    }

    // ── Camion ────────────────────────────────────────────────────
    // Implementa IVehiculo — impuesto: 22% del precio
    public class Camion : IVehiculo
    {
        public string Marca { get; }
        public string Modelo { get; }
        public int Anio { get; }
        public double Precio { get; }
        public double Toneladas { get; }

        public string TipoVehiculo => "Camión";

        public Camion(string marca, string modelo, int anio, double precio, double toneladas)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
            Toneladas = toneladas;
        }

        // Polimorfismo: impuesto propio del camión
        public double CalcularImpuesto() => Precio * 0.22;

        public string ObtenerInfo() =>
            $"[CAMIÓN] {Marca} {Modelo} ({Anio}) | Toneladas: {Toneladas}t | " +
            $"Precio: {Precio:C2} | Impuesto: {CalcularImpuesto():C2}";
    }
}