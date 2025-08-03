using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LocationService.Entities
{
    public class AddressEntity
    {
        [Key]
        public int Id { get; set; }

        public string AddDesc { get; set; }

        public int PrvId { get; set; }

        public int CtyId { get; set; }

        public string AddPostalCode { get; set; }

        public string AddLat { get; set; }

        public string AddLong { get; set; }

        public int? CstId { get; set; }

        public string AddNo { get; set; }

        public string AddUnit { get; set; }

        public string AddRegion { get; set; }

        [ForeignKey("PrvId")]
        public ProvinceEntity Province { get; set; }

        [ForeignKey("CtyId")]
        public CityEntity City { get; set; }
    }

}
