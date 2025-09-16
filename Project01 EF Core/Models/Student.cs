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
    //internal class Student
    //{
    //    public int ID { get; set; }
    //    public string? FName { get; set; }
    //    public string? LName { get; set; }
    //    public string? Address { get; set; }
    //    public int Age { get; set; }
    //    public int Dep_ID { get; set; }

    //}
    #endregion

    #region Data annotations
    [Table("Student")]
    internal class Student
    {
        [Key]
        public int ID { get; set; }
        [Required, StringLength(30, MinimumLength = 5, ErrorMessage = "Name of StudentFName Must be Less than 31 char and Must be More than 5 char")]
        [Column("StudentFName", TypeName = "varchar(30)")]
        [DataType(DataType.Text)]
        public string FName { get; set; }
        [Required, StringLength(30, MinimumLength = 5, ErrorMessage = "Name of StudentLName Must be Less than 31 char and Must be More than 5 char")]
        [Column("StudentLName", TypeName = "varchar(30)")]
        [DataType(DataType.Text)]
        public string LName { get; set; }
        [Required, StringLength(100, MinimumLength = 10, ErrorMessage = "Name of StudentAddress Must be Less than 101 char and Must be More than 10 char")]
        [Column("StudentAddress", TypeName = "varchar(100)")]
        public string Address { get; set; }
        [Range(20,40)]
        public int Age { get; set; }
        public int Dep_ID { get; set; }

    }

    #endregion
}
