using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWebApp.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public int OwnerId { get; set; }
        public Owner Owner { get; set; }

        public int DealerId { get; set; }
        public Dealer Dealer { get; set; }
    }

}
