using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GameProgrammingI_Variables_LucasHardy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string characterName = "Bort";
            string gameStudio = "Lukey Games";
            string gameTitle = "TextVenture";

            string characterNameClass = "Name:";
            string scoreName = "Score:";
            string healthName = "Health:";
            string shieldName = "Shield:";
            string livesName = "Lives:";
            string scoreMultiplyerName = "Score Multi:";
            float score = 0;
            int health = 100;
            int shield = 50;
            int lives = 3;
            float scoreMultiplyer = 1.0f;
            


            //Title Screen
            Console.WriteLine(gameStudio + " presents...");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(gameTitle);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();
            Console.Clear();

            //Main Game
            Console.WriteLine("You start your adventure!");
            Console.WriteLine();

            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, score, lives, scoreMultiplyer);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();


            Console.WriteLine("You take a stroll through the forest and start running from a squirrel. This causes you to trip on a rock.");
            Console.WriteLine();
            Console.WriteLine("You take 5 Damage.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            health = health - 5;
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, score, lives, scoreMultiplyer);
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();


            Console.WriteLine("You finally get out of the forest, but find yourself faced with the Goblin on Vardoor");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();


            Console.WriteLine("He kicks you in the shin before you manage to land a hit with your sword.");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();


            Console.WriteLine("You take 15 damage. He escaped aswell...");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();


            health = health - 15;
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, score, lives, scoreMultiplyer);
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("You notice a crack in your shield, it must've happened after your fall earlier.");
            Console.WriteLine();
            Console.WriteLine("Your Shield has taken 25 durability");
            shield = shield - 25;
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, (int)score, lives, scoreMultiplyer);
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Devon challenges you to a duel, do you accept?");
            Console.ReadKey();

            Console.WriteLine("Great you accepted!");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Devon lands a hit on your shield. Your Shield Broke! You swing back. You take Devon out with a single swing. You won the duel without taking any damage!");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Devon was only 21.");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
           
            Console.WriteLine("Your Score Multiplyer has increased to 1.5!");
            Console.WriteLine();

            Console.WriteLine("You gained 150 points");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            shield = shield - 25;
            scoreMultiplyer = 1.5f;
            score = 100 * scoreMultiplyer;

            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, (int)score, lives, scoreMultiplyer);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();



























        }
    }
}
