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
    //internal class Course_Insts
    //{
    //    public int ID { get; set; }
    //    public int Course_ID { get; set; }
    //    public int Evaluate { get; set; }
    //}
    #endregion

    #region Data annotations
    [Table("Course_Insts")]
    internal class Course_Insts
    {
        [Key]
        public int ID { get; set; }
        public int Course_ID { get; set; }
        public int Evaluate { get; set; }
    }
    #endregion
}
