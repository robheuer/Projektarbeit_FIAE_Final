using System.ComponentModel.DataAnnotations;
namespace RoboHeuer_PRRO.Models
{
    public class BlackJackViewModel
    {
        [Key]
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Win {  get; set; }
        public int Lose { get; set; }
    }
}
