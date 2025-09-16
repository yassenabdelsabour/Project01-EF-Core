using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project01_EF_Core.Models
{
    #region MyConvention
    //internal class Departments
    //{
    //    public int ID { get; set; }
    //    public string? Name { get; set; }
    //    public int Ins_ID { get; set; }
    //    public DateTime HiringDate { get; set; }
    //}
    #endregion

    #region Data annotations
    [Table("Departments")]
    internal class Departments
    {
        [Key]
        public int ID { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Name of DepartmentsName Must be Less than 51 char and Must be More than 5 char")]
        [Column("DepartmentsName", TypeName = "varchar(50)")]
        public string Name { get; set; }
        
        public int Ins_ID { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime HiringDate { get; set; }
    }

    #endregion
}
