namespace Vehiculos
{
    // INTERFAZ — contrato que todos los vehículos deben cumplir
    public interface IVehiculo
    {
        string Marca { get; }
        string Modelo { get; }
        int Anio { get; }
        double Precio { get; }

        string TipoVehiculo { get; }   // polimorfismo: cada clase responde distinto
        double CalcularImpuesto();       // polimorfismo: cada clase lo calcula distinto
        string ObtenerInfo();            // polimorfismo: cada clase da su propio formato
    }
}