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
    //internal class Courses
    //{
    //    public int ID { get; set; }
    //    public string? Name { get; set; }
    //    public int Duration { get; set; }
    //    public string? Description{ get; set; }
    //    public int Top_ID { get; set; }
    //}
    #endregion

    #region Data annotations
    [Table("Courses")]
    internal class Courses
    {
        [Key]
        public int ID { get; set; }
        [Required, StringLength(50, MinimumLength = 5, ErrorMessage = "Name of CoursesName Must be Less than 51 char and Must be More than 5 char")]
        [Column("CoursesName", TypeName = "varchar(50)")]
        public string Name { get; set; }
        public int Duration { get; set; }
        [Required, StringLength(100, MinimumLength = 10, ErrorMessage = "Description Must be Less than 101 char and Must be More than 10 char")]
        [Column("Description", TypeName = "varchar(100)")]
        [DataType(DataType.Text)]
        public string Description { get; set; }
        public int Top_ID { get; set; }
    }

    #endregion
}
