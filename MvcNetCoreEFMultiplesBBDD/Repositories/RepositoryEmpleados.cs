using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region PROCEDURES
    //ORACLE

    //CREATE OR REPLACE VIEW V_EMPLEADOS
    //AS

    //SELECT EMP.EMP_NO , EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, EMP.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    //FROM EMP
    //INNER JOIN DEPT

    //ON EMP.DEPT_NO = DEPT.DEPT_NO

    //SQL SERVER

    //    SELECT EMP.EMP_NO , EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, EMP.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    //    FROM EMP
    //    INNER JOIN DEPT

    //    ON EMP.DEPT_NO = DEPT.DEPT_NO
    #endregion
    public class RepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleados(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            var consulta = from datos in this.context.VistaEmpleados
                           select datos;

            return await consulta.ToListAsync();
        }

        public async Task<VistaEmpleado> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.VistaEmpleados
                           where datos.IdEmpleado == id
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }
    }
}