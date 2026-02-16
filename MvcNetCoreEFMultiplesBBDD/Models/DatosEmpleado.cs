using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcNetCoreEFMultiplesBBDD.Models
{
    [Table("EMP")]
    public class DatosEmpleado
    {
        public string Apellido { get; set; }
        public string Oficio { get; set; }
        public int Director { get; set; }
        public int Salario { get; set; }
        public int Comision { get; set; }
        public string Departamento { get; set; }
    }
}