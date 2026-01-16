using System.ComponentModel.DataAnnotations;
namespace RoboHeuer_PRRO.Models
{
    public class CardViewModel()
    {
        [Key]
        public int karten_id { get; set;}
        public  string form { get; set; }
        public int wert { get; set; }
        public string bezeichnung { get; set; }
        public string bild {  get; set; }
    }
}