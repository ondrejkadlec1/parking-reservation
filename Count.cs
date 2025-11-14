using System.ComponentModel.DataAnnotations;

namespace Migrations_test
{
    public class Count
    {
        [Required]
        [Key]
        public int id { get; set; }
        [Required]
        public int value { get; set; }
    }
}
