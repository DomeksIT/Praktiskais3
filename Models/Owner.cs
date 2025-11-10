using System.ComponentModel.DataAnnotations;

namespace CarWebApp.Models
{
    public class Owner
    {
        public int OwnerId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        public List<Car> Cars { get; set; }
    }

}


