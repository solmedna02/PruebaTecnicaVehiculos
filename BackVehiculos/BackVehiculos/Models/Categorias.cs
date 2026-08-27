namespace BackVehiculos.Models
{
    public class Categorias
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public List<Vehiculos> Vehiculos { get; set; } = new List<Vehiculos>();
    }
}
