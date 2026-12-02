using System.ComponentModel.DataAnnotations;

namespace MovieApplication.Models
{
    public class Customer
    {
        public int Id { get; set; }

        // Doit correspondre à la configuration EF (IsRequired, HasMaxLength(100))
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public bool IsSubscribed { get; set; }

        // Clé étrangère facultative vers Membershiptype (0..1)
        public Guid? MembershiptypeID { get; set; }

        public Membershiptype? Membershiptype { get; set; }

        // Relation N-N avec Movie
        public ICollection<Movie> Movies { get; set; }
            = new List<Movie>();
    }
}
