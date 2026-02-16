using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories.Interfaces;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Utilities.Zlib;
using System.Collections.Generic;
using System.Data;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region PROCEDURES AND VIEWS
    //CREATE OR REPLACE VIEW V_EMPLEADOS
    //AS
    //    SELECT
    //        EMP.EMP_NO,
    //        EMP.APELLIDO,
    //        EMP.OFICIO,
    //        EMP.SALARIO,
    //        EMP.DEPT_NO,
    //        DEPT.DNOMBRE,
    //        DEPT.LOC
    //    FROM EMP
    //    INNER JOIN DEPT
    //    ON EMP.DEPT_NO = DEPT.DEPT_NO;

    //DELIMITER //
    //CREATE PROCEDURE SP_ALL_VEMPLEADOS()
    //BEGIN
    //    SELECT * FROM V_EMPLEADOS;
    //END //
    //DELIMITER;

    //DELIMITER //
    //CREATE PROCEDURE SP_INSERT_EMPLEADO(
    //    IN p_apellido VARCHAR(50), 
    //    IN p_oficio VARCHAR(50), 
    //    IN p_director INT, 
    //    IN p_salario INT, 
    //    IN p_comision INT, 
    //    IN p_departamento VARCHAR(50),
    //    OUT p_idEmpleado INT
    //)
    //BEGIN
    //    DECLARE v_fechaAlta DATETIME;
    //    DECLARE v_idDepartamento INT;
    //    SELECT IFNULL(MAX(EMP_NO), 0) + 1 INTO p_idEmpleado FROM EMP;
    //    SET v_fechaAlta = NOW();
    //    SELECT DEPT_NO INTO v_idDepartamento
    //    FROM DEPT
    //    WHERE DNOMBRE = p_departamento
    //    LIMIT 1;
    //    INSERT INTO EMP VALUES(p_idEmpleado, p_apellido, p_oficio, p_director, v_fechaAlta, p_salario, p_comision, v_idDepartamento);
    //    END //
    //    DELIMITER;
    #endregion

    public class RepositoryEmpleadosMySQL: IRepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleadosMySQL(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            string sql = "CALL SP_ALL_VEMPLEADOS()";
            var consulta = this.context.VistaEmpleados.FromSqlRaw(sql);
            
            return await consulta.ToListAsync();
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
            string sql = "CALL SP_INSERT_EMPLEADO(@p_apellido, @p_oficio, @p_director, @p_salario, @p_comision, @p_departamento, @p_idEmpleado)";

            MySqlParameter paramApellido = new MySqlParameter("@p_apellido", apellido);
            MySqlParameter paramOficio = new MySqlParameter("@p_oficio", oficio);
            MySqlParameter paramDirector = new MySqlParameter("@p_director", idDirector);
            MySqlParameter paramSalario = new MySqlParameter("@p_salario", salario);
            MySqlParameter paramComision = new MySqlParameter("@p_comision", comision);
            MySqlParameter paramDept = new MySqlParameter("@p_departamento", departamento);

            MySqlParameter paramId = new MySqlParameter("@p_idEmpleado", MySqlDbType.Int32);
            paramId.Direction = ParameterDirection.Output;

            paramId.Value = 0;

            await this.context.Database.ExecuteSqlRawAsync(sql, paramApellido, paramOficio, paramDirector, paramSalario, paramComision, paramDept, paramId);

            int idGenerado = Convert.ToInt32(paramId.Value);

            return idGenerado;
        }
    }
}