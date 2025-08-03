using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LocationService.Entities
{
    public class CityEntity
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Province")]
        public int PrvId { get; set; }

        [Required]
        public string CtyName { get; set; }

        public int? CtyPriority { get; set; }

        public bool? CtyIsActive { get; set; }

        public ProvinceEntity Province { get; set; }

        public ICollection<AddressEntity> Addresses { get; set; }
    }

}
