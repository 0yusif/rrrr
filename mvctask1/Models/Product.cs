using mvctask1.Models.BaseEntity;

namespace mvctask1.Models
{
    public class Product:Base
    {
        
        public string Name { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }

    }
}
