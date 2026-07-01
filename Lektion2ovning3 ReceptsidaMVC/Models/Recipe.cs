namespace Lektion2ovning3_ReceptsidaMVC.Models
{
    public class Recipe
    {
        
        public int Id { get; set; } // Unikt id för receptet

        public string Title { get; set; } // Receptets namn

        public string Description { get; set; } // Kort beskrivning

        public string Ingredients { get; set; } // Ingredienser

        public string Instructions { get; set; } // Tillagningsinstruktion

        public string ImageName { get; set; }
    }
}
