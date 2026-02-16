using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;
using MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces;

namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private IRepositoryEmpleados repo;

        public EmpleadosController(IRepositoryEmpleados repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<VistaEmpleado> empleados = await this.repo.GetVistaEmpleadosAsync();
            return View(empleados);
        }

        public async Task<IActionResult> Details(int id)
        {
            VistaEmpleado empleado = await this.repo.GetEmpleadoDetailsAsync(id);
            return View(empleado);
        }

        public async Task<IActionResult> Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(DatosEmpleado datosEmpleado)
        {
            int idGenerado = await this.repo.InsertEmpleadoAsync(datosEmpleado.Apellido, datosEmpleado.Oficio, datosEmpleado.Director, datosEmpleado.Salario, datosEmpleado.Comision, datosEmpleado.Departamento);
            return RedirectToAction("Details", new { id = idGenerado });
        }
    }
}