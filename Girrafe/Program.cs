using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Lifetime;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Girrafe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string verb, adjective, pluralNoun, verbEndingInING, sillyObject, food, place, animal, pastTenseVerb, color, smell, mythicalCreature, clothingItem, weirdObject, sillyAnimal, adverb, famousCharacter;
            Console.Write("Enter a verb: ");
            verb = Console.ReadLine();

            Console.Write("Enter a plural noun: ");
            pluralNoun = Console.ReadLine();

            Console.Write("Enter a verb ending with - ing: ");
            verbEndingInING = Console.ReadLine();

            Console.Write("Enter a silly Object: ");
            sillyObject = Console.ReadLine();

            Console.Write("Enter a food: ");
            food = Console.ReadLine();

            Console.Write("Enter a place: ");
            place = Console.ReadLine();

            Console.Write("Enter an animal: ");
            animal = Console.ReadLine();

            Console.Write("Enter a past tense verb: ");
            pastTenseVerb = Console.ReadLine();

            Console.Write("Enter a adjective: ");
            adjective = Console.ReadLine();

            Console.Write("Enter a color: ");
            color = Console.ReadLine();

            Console.Write("Enter a smell: ");
            smell = Console.ReadLine();

            Console.Write("Enter a mythical creature: ");
            mythicalCreature = Console.ReadLine();

            Console.Write("Enter a clothing item: ");
            clothingItem = Console.ReadLine();

            Console.Write("Enter a wierd object: ");
            weirdObject = Console.ReadLine();

            Console.Write("Enter a silly animal: ");
            sillyAnimal = Console.ReadLine();

            Console.Write("Enter a adverb: ");
            adverb = Console.ReadLine();

            Console.Write("Enter a famouse person: ");
            famousCharacter = Console.ReadLine();

            Console.WriteLine(" ");
            Console.WriteLine("Last night, I decided to " + verb + " my " + adjective + " " + pluralNoun + " because I was tired of " + verbEndingInING);
            Console.WriteLine("all day. I grabbed my " + sillyObject + " and a " + food + " for luck, then tiptoed into the " + place) ;
            Console.WriteLine("like a " + animal + " on roller skates.");
            Console.WriteLine("Suddenly, I tripped on a " + pluralNoun + " and " + pastTenseVerb + " straight into a " + adjective + "portal!");
            Console.WriteLine("On the other side, everything was " + color + " and smelled " + smell + ". There, I met a " + mythicalCreature);
            Console.WriteLine("wearing a " + clothingItem + " and holding a " + weirdObject + ".");
            Console.WriteLine("They said, \" If you want the " + pluralNoun + " , you must " + verb + " without " + verbEndingInING + " \". I");
            Console.WriteLine("tried, but instead I accidentally " + pastTenseVerb + " the " + pluralNoun + "and suddenly, all the");
            Console.WriteLine(pluralNoun + "s turned into " + sillyAnimal + " wearing tiny " + pluralNoun + ".");
            Console.WriteLine("And the portal ? Oh, it just " + adverb + "closed, leaving me to explain to my mom why I now owned");
            Console.WriteLine("37 " + pluralNoun + " dressed like " + famousCharacter + " who refuse to leave the kitchen.");

            Console.ReadLine();
        }
    }
}


//:One day, I woke up and noticed my (1: adjective) (2: noun) had decided to become (3: occupation) overnight. I tried to (4: verb) it, but instead it (5: past tense verb) all over my (6: plural noun)! “Why are you (7: verb ending in -ing) like that?” I shouted, but it just (8: adverb) ignored me and started (9: verb ending in -ing) with a (10: silly object) on the (11: part of the body) of my (12: famous person/character) poster. Finally, I grabbed my (13: random object) and (14: past tense verb) it into the (15: place), hoping the chaos would stop. But instead, it turned into a (16: mythical creature) and (17: verb) away laughing. Moral of the story: never trust a (18: adjective) (19: animal) with a secret desire to ___(20: verb).