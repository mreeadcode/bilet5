using System.ComponentModel.DataAnnotations;
using bilet5.Models.Base;

namespace bilet5.Models
{
    public class Speaker : BaseEntity
    {
        [Required(ErrorMessage ="Ad mutleq daxil olunmalidir")]
        [StringLength(10, ErrorMessage = "Max 10 Min 3 ola biler", MinimumLength = 2)]
        public string Name { get; set; }


        [Required(ErrorMessage = "Designation mutleq daxil olunmalidir")]
        [StringLength(20, ErrorMessage = "Max 20 Min 3 ola biler", MinimumLength = 2)]
        public string Designation { get; set; }
        public string Image {  get; set; }
    }
}
