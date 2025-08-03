using System.ComponentModel.DataAnnotations;

namespace LocationService.Entities
{
    public class ProvinceEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string PrvName { get; set; }

        public int? PrvPriority { get; set; }

        public bool? AutoAssignment { get; set; }

        public int? DefaultTechId { get; set; }

        public ICollection<CityEntity> Cities { get; set; }
    }

}
