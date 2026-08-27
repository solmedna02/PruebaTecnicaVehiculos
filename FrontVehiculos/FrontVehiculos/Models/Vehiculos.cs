namespace FrontVehiculos.Models
{
    public class Vehiculos
    {
        public int Id { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public long FabricacionAño { get; set; }
        public decimal PrecioDia { get; set; }
        public decimal Kilometraje { get; set; }
        public Estado? Estado { get; set; }
        public bool ElimEstado { get; set; }
        public EstadoManteni EstadoManteni { get; set; }
        public int CategoriaId { get; set; }
    }
}
