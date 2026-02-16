using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces
{
    public interface IRepositoryEmpleados
    {
        Task<List<VistaEmpleado>> GetVistaEmpleadosAsync();
        Task<VistaEmpleado> GetEmpleadoDetailsAsync(int id);
        Task<int> InsertEmpleadoAsync(string apellido, string oficio, int idDirector, int salario, int comision, string departamento);
    }
}