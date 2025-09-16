using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Project01_EF_Core.Models
{
    #region MyConvention 
    //internal class Instructors
    //{
    //    public int ID { get; set; }
    //    public string? Name { get; set; }
    //    public decimal Salary { get; set; }
    //    public string? Address { get; set; }
    //    public decimal HourRate { get; set; }
    //    public decimal Bonus { get; set; }
    //    public int Dept_ID { get; set; }
    //}
    #endregion

    #region Data annotations
    [Table("Instructors")]
    internal class Instructors
    {
        [Key]
        public int ID { get; set; }
        [Required,StringLength(50,MinimumLength =5,ErrorMessage = "Name of InstructorsName Must be Less than 51 char and Must be More than 5 char")]
        [Column("InstructorsName",TypeName ="varchar(50)")]
        public string Name { get; set; }
        [Column("InstructorsSalary", TypeName = "decimal(10,2)")]
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Required, StringLength(100, MinimumLength = 10, ErrorMessage = "Name of InstructorsAddress Must be Less than 101 char and Must be More than 10 char")]
        [Column("InstructorsAddress", TypeName = "varchar(100)")]
        public string Address { get; set; }
        [DataType(DataType.Time)]
        public decimal HourRate { get; set; }

        public decimal Bonus { get; set; }

        public int Dept_ID { get; set; }
    }
    #endregion
}
