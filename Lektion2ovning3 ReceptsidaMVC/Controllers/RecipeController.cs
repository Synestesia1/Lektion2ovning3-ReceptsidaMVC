using Lektion2ovning3_ReceptsidaMVC.Models; // Recipe klass
using Microsoft.AspNetCore.Mvc; //  MVC-funktioner
using System.Collections.Generic; // Behövs för List<>
using System.Linq; // Behövs för FirstOrDefault()

namespace Lektion2ovning3_ReceptsidaMVC.Controllers
{
    public class RecipeController : Controller
    {
        // Visar startsidan med alla recept
        public IActionResult Index()
        {
            List<Recipe> recipes = GetRecipes(); // Hämtar alla recept

            return View(recipes); // Skickar listan till vyn
        }

        // Visar ett enskilt recept
        public IActionResult Details(int id)
        {
            List<Recipe> recipes = GetRecipes(); // Hämtar alla recept

            Recipe recipe = recipes.FirstOrDefault(r => r.Id == id); // Letar upp rätt recept

            if (recipe == null) // Om receptet inte finns
            {
                return NotFound(); // Visar fel
            }

            return View(recipe); // Skickar receptet till vyn
        }

        // Innehåller alla recept
        private List<Recipe> GetRecipes()
        {
            return new List<Recipe>()
            {
                new Recipe
                {
                    Id = 1, // Receptets id
                    Title = "Fläskpannkaka", // Receptets namn
                    Description = "Klassisk fläskpannkaka i ugn.", // Kort beskrivning

                    Ingredients = @"4 ägg
                                  8 dl mjölk
                                  4 dl vetemjöl
                                  300 g bacon eller rimmat sidfläsk
                                  1 tsk salt",

                    Instructions = @"Sätt ugnen på 200°C, över- och undervärme.
                                    Häll hälften av mjölken i en skål.
                                    Vispa ner mjöl och salt till en jämn smet.
                                    Häll i resten av mjölken.
                                    Vispa sist ner äggen.
                                    Skär fläsket i små tärningar.
                                    Fördela fläsket och stekfettet i en långpanna.
                                    Häll smeten över fläsktärningarna.
                                    Sätt in långpannan i mitten av ugnen och grädda i cirka 30 minuter.",

                    ImageName = "Flaskpannkaka.jpg" 
                },

                new Recipe
                {
                    Id = 2,
                    Title = "Krämig carbonara",
                    Description = "En god och krämig pasta carbonara.",

                    Ingredients = @"4 port spaghetti
                                    4 ägg
                                    1 dl vispgrädde
                                    2 dl riven parmesan
                                    1/2 tsk salt
                                    2 krm nymalen svartpeppar
                                    140 g bacon",

                    Instructions = @"Koka spaghettin enligt anvisningen på förpackningen.
                                    Klipp bacon i cirka 2 cm stora bitar.
                                    Stek baconbitarna knapriga i en stekpanna.
                                    Vispa ihop ägg, grädde, parmesan, salt och svartpeppar i en bunke.
                                    Häll av pastan och lägg tillbaka den i kastrullen.
                                    Vänd ner äggblandningen och det stekta baconet.
                                    Rör runt på svag värme tills pastan blir krämig.",

                    ImageName = "Kramig_carbonara.jpg"
                },

                new Recipe
                {
                    Id = 3,
                    Title = "Busenkel broccolisoppa",
                    Description = "Riktigt god broccolisoppa.",

                    Ingredients = @"250 g broccoli
                                    9 dl grönsaksbuljong
                                    2,5 dl matlagningsgrädde
                                    Salt
                                    Peppar",

                    Instructions = @"Skala och skiva lök och potatis.
                                    Skär hela broccolin i bitar, även stammen.
                                    Koka upp buljongen och lägg i lök, potatis och broccoli.
                                    Låt koka i cirka 10 minuter tills grönsakerna är mjuka.
                                    Mixa soppan med en stavmixer eller i en blender.
                                    Häll tillbaka soppan i kastrullen.
                                    Tillsätt matlagningsgrädden, koka upp och smaka av med salt och peppar.",

                    ImageName = "busenkel_broccolisoppa.jpg"
                }
            };
        }
    }
}