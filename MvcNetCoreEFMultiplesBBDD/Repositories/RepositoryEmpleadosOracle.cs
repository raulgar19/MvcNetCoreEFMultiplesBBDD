using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region PROCEDURES AND VIEWS
    //ORACLE

    //CREATE OR REPLACE VIEW V_EMPLEADOS
    //AS
    //SELECT EMP.EMP_NO , EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, EMP.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    //FROM EMP
    //INNER JOIN DEPT
    //ON EMP.DEPT_NO = DEPT.DEPT_NO

    //CREATE OR REPLACE PROCEDURE SP_ALL_VEMPLEADOS
    //AS
    //BEGIN

    //    SELECT * FROM V_EMPLEADOS
    // END;

    //SQL SERVER

    //CREATE OR ALTER VIEW V_EMPLEADOS
    //AS
    //    SELECT EMP.EMP_NO , EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, EMP.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    //    FROM EMP
    //    INNER JOIN DEPT
    //    ON EMP.DEPT_NO = DEPT.DEPT_NO
    //GO

    //create procedure SP_ALL_VEMPLEADOS
    //as
    //    select * from V_EMPLEADOS
    //go
    #endregion

    public class RepositoryEmmpleadosOracle: IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmmpleadosOracle(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            string sql = "SP_ALL_VEMPLEADOS";
            var consulta = this.context.VistaEmpleados.FromSqlRaw(sql);
            List<VistaEmpleado> data = await consulta.ToListAsync();
            return data;
        }

        public async Task<VistaEmpleado> GetEmpleadoDetailsAsync(int id)
        {
            var consulta = from datos in this.context.VistaEmpleados
                           where datos.IdEmpleado == id
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<int> InsertEmpleadoAsync(string apellido, string oficio, int idDirector, int salario, int comision, string departamento)
        {
            string sql = "BEGIN SP_INSERT_EMPLEADO(:p_apellido, :p_oficio, :p_director, :p_salario, :p_comision, :p_departamento, :p_idEmpleado); END;";

            OracleParameter paramApellido = new OracleParameter(":p_apellido", apellido);
            OracleParameter paramOficio = new OracleParameter(":p_oficio", oficio);
            OracleParameter paramDirector = new OracleParameter(":p_director", idDirector);
            OracleParameter paramSalario = new OracleParameter(":p_salario", salario);
            OracleParameter paramComision = new OracleParameter(":p_comision", comision);
            OracleParameter paramDept = new OracleParameter(":p_departamento", departamento);

            OracleParameter paramId = new OracleParameter(":p_idEmpleado", OracleDbType.Int32);
            paramId.Direction = ParameterDirection.Output;

            paramId.Value = -1;

            await this.context.Database.ExecuteSqlRawAsync(sql,
                paramApellido, paramOficio, paramDirector, paramSalario, paramComision, paramDept, paramId);

            int idGenerado = int.Parse(paramId.Value.ToString());

            return idGenerado;
        }
    }
}