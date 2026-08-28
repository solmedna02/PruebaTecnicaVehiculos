using BackVehiculos.Data;
using BackVehiculos.Models;
using Dapper;

namespace BackVehiculos.Services
{
    public class VehiculoServiceImpl : IVehiculoService
    {
        private readonly DataContext _repoContext;
        public VehiculoServiceImpl(DataContext dataContext)
        {
            _repoContext = dataContext;
        }


        public async Task<Vehiculos> ActualizarParcial(int id, Vehiculos vehiculo)
        {
            var campos = new List<string>();
            var parametros = new DynamicParameters();

            parametros.Add("Id", id);

            if (vehiculo.Marca != null)
            {
                campos.Add("Marca = @Marca");
                parametros.Add("Marca", vehiculo.Marca);
            }

            if (vehiculo.Modelo != null)
            {
                campos.Add("Modelo = @Modelo");
                parametros.Add("Modelo", vehiculo.Modelo);
            }

            if (vehiculo.PrecioDia != 0)
            {
                campos.Add("PrecioDia = @PrecioDia");
                parametros.Add("PrecioDia", vehiculo.PrecioDia);
            }
            if (vehiculo.CategoriaId != 0)
            {
                campos.Add("CategoriaId = @CategoriaId");
                parametros.Add("CategoriaId", vehiculo.CategoriaId);
            }
            if (vehiculo.FabricacionAño != 0)
            {
                campos.Add("FabricacionAño = @FabricacionAño");
                parametros.Add("FabricacionAño", vehiculo.FabricacionAño);
            }

            if (vehiculo.Kilometraje != 0)
            {
                campos.Add("Kilometraje = @Kilometraje");
                parametros.Add("Kilometraje", vehiculo.Kilometraje);

                campos.Add("EstadoManteni = @EstadoManteni");
                parametros.Add("EstadoManteni", CalcularEstadoMantenimiento((int)vehiculo.Kilometraje));
            }

            if (campos.Count == 0)
            {
                throw new Exception("No se enviaron campos para actualizar");
            }

            var query = $@"
                UPDATE Vehiculos
                SET {string.Join(", ", campos)}
                WHERE Id = @Id
            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(query, parametros);

            if (filas == 0)
            {
                throw new Exception("El vehiculo no existe");
            }

            return await ObtenerPorID(id);
        }

        public async Task<Vehiculos> ActualizarVehiculo(int id, Vehiculos vehiculo)
        {
            vehiculo.EstadoManteni = CalcularEstadoMantenimiento(vehiculo.Kilometraje);

            var query = @"
                UPDATE Vehiculos
                SET Marca = @Marca,
                    Modelo = @Modelo,
                    FabricacionAño= @FabricacionAño,
                    PrecioDia = @PrecioDia,
                    Kilometraje= @Kilometraje
                    Estado = @Estado,
                    CategoriaId= @CategoriaId
                WHERE Id = @Id
            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(query, new
            {
                Id = id,
                vehiculo.Marca,
                vehiculo.Modelo,
                vehiculo.FabricacionAño,
                vehiculo.PrecioDia,
                vehiculo.Kilometraje,
                vehiculo.Estado,
                vehiculo.CategoriaId

            });

            if (filas == 0)
            {
                throw new Exception("El vehiculo no existe");
            }

            vehiculo.Id = id;

            return vehiculo;
        }

        public async Task<bool> EliminarLogico(int id)
        {
            var query = @"
                UPDATE Vehiculos
                SET ElimEstado = 0
                WHERE Id = @Id
                AND ElimEstado = 1

            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );

            return filas > 0;
        }

        public async Task<bool> EliminarVehiculos(int id)
        {
            var query = "DELETE FROM Vehiculos WHERE Id = @Id";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );

            return filas > 0;
        }

        public async Task<Vehiculos> GuardarVehiculos(Vehiculos vehiculo)
        {
            vehiculo.EstadoManteni = CalcularEstadoMantenimiento(vehiculo.Kilometraje);

            var query = @"
                INSERT INTO Vehiculos
                (Marca, Modelo, FabricacionAño, PrecioDia, Kilometraje, Estado, CategoriaId)
                VALUES
                (@Marca, @Modelo, @FabricacionAño, @PrecioDia, @Kilometraje, @Estado, @CategoriaId);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            using var connection = _repoContext.CreateConnection();

            var id = await connection.QuerySingleAsync<int>(query, vehiculo);

            vehiculo.Id = id;

            return vehiculo;
        }

        public async Task<List<Vehiculos>> ListarVehiculos()
        {
            var query = @"
                SELECT *
                FROM Vehiculos
                WHERE ElimEstado = 1
            ";

            using var connection = _repoContext.CreateConnection();

            var vehiculos = await connection.QueryAsync<Vehiculos>(query);

            return vehiculos.ToList();
        }

        public async Task<Vehiculos> ObtenerPorID(int id)
        {
            var query = @"
                SELECT *
                FROM Vehiculos
                WHERE Id = @Id
                AND ElimEstado = 1
            ";

            using var connection = _repoContext.CreateConnection();

            var vehiculo =
                await connection.QuerySingleOrDefaultAsync<Vehiculos>(
                    query,
                    new { Id = id }
                );

            if (vehiculo == null)
            {
                throw new Exception("El vehiculo no existe");
            }

            return vehiculo;
        }

        private EstadoManteni CalcularEstadoMantenimiento(decimal kilometraje)
        {
            if (kilometraje > 15000)
            {
                return EstadoManteni.Critico;
            }
            else if (kilometraje >= 8000 || kilometraje <= 15000)
            {
                return EstadoManteni.Advertencia;
            }
            else 
            {
                return EstadoManteni.Optimo;
            }
            
        }


    }
}
