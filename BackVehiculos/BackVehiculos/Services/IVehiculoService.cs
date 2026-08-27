using BackVehiculos.Models;

namespace BackVehiculos.Services
{
    public interface IVehiculoService
    {
        Task<List<Vehiculos>> ListarVehiculos();
        Task<Vehiculos> ObtenerPorID(int id);
        Task<Vehiculos> GuardarVehiculos(Vehiculos vehiculo);
        Task<Vehiculos> ActualizarVehiculo(int id, Vehiculos vehiculo);
        Task<Vehiculos> ActualizarParcial(int id, Vehiculos vehiculo);
        Task<bool> EliminarVehiculos(int id);
        Task<bool> EliminarLogico(int id);
    }
}
