using System.ComponentModel.DataAnnotations;
namespace RoboHeuer_PRRO.Models
{
    public class CardViewModel()
    {
        [Key]
        public int KartenId { get; set;}
        public  string Form { get; set; }
        public int Wert { get; set; }
        public string Bezeichnung { get; set; }
        public string Bild {  get; set; }
    }
}