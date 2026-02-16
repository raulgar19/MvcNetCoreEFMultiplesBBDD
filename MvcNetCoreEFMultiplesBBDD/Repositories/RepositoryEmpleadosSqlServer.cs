using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces;
using Mysqlx.Crud;
using Org.BouncyCastle.Utilities.Zlib;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region PROCEDURES AND VIEWS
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

    //CREATE OR ALTER PROCEDURE SP_INSERT_EMPLEADO
    //(
    //    @apellido NVARCHAR(50),
    //    @oficio NVARCHAR(50),
    //    @director INT,
    //    @salario INT,
    //    @comision INT,
    //    @departamento NVARCHAR(50),
    //    @idEmpleado INT OUTPUT
    //)
    //AS
    //    DECLARE @fechaAlta DATETIME;
    //    DECLARE @idDepartamento INT;
    //    SELECT @idEmpleado = ISNULL(MAX(EMP_NO), 0) + 1 FROM EMP;
    //    SET @fechaAlta = GETDATE();
    //    SELECT TOP 1 @idDepartamento = DEPT_NO
    //    FROM DEPT
    //    WHERE DNOMBRE = @departamento;
    //    INSERT INTO EMP(EMP_NO, APELLIDO, OFICIO, DIR, FECHA_ALT, SALARIO, COMISION, DEPT_NO)
    //    VALUES(@idEmpleado, @apellido, @oficio, @director, @fechaAlta, @salario, @comision, @idDepartamento);
    //GO
    #endregion

    public class RepositoryEmpleadosSqlServer: IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleadosSqlServer(EmpleadosContext context)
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
            string sql = "EXEC SP_INSERT_EMPLEADO @apellido, @oficio, @director, @salario, @comision, @departamento, @idEmpleado OUT";

            SqlParameter paramApellido = new SqlParameter("@apellido", apellido);
            SqlParameter paramOficio = new SqlParameter("@oficio", oficio);
            SqlParameter paramDirector = new SqlParameter("@director", idDirector);
            SqlParameter paramSalario = new SqlParameter("@salario", salario);
            SqlParameter paramComision = new SqlParameter("@comision", comision);
            SqlParameter paramDept = new SqlParameter("@departamento", departamento);

            SqlParameter paramId = new SqlParameter("@idEmpleado", SqlDbType.Int);
            paramId.Direction = ParameterDirection.Output;
            paramId.Value = 0;

            await this.context.Database.ExecuteSqlRawAsync(sql,
                paramApellido, paramOficio, paramDirector, paramSalario, paramComision, paramDept, paramId);

            int idGenerado = Convert.ToInt32(paramId.Value);

            return idGenerado;
        }
    }
}