using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace GameProgrammingI_Variables_LucasHardy
{

    internal class Program
    {
        static string characterName = "Bort";
        static string gameStudio = "Lukey Games";
        static string gameTitle = "TextVenture";

        static string characterNameClass = "Name:";
        static string scoreName = "Score:";
        static string healthName = "Health:";
        static  string shieldName = "Shield:";
        static string livesName = "Lives:";
        static string scoreMultiplyerName = "Score Multi:";
        static float score = 0;
        static int health = 100;
        static int shield = 50;
        static int lives = 3;
        static float scoreMultiplyer = 0f;
        static void ShowHUD()
        {
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterNameClass, healthName, shieldName, scoreName, livesName, scoreMultiplyerName);
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}{5,15}", characterName, health, shield, score, lives, scoreMultiplyer);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }


        static void takeDamage(int damageTaken)
        {
            health = health - damageTaken;
        }

        static void takeShieldDamage(int shieldDamageTaken)
        {
            shield = shield - shieldDamageTaken;
        }

        static void scoreAdded(float addedScore)
        {
            score = (score + addedScore)* scoreMultiplyer;
        }

        static void scoreMultiplyerAdded(float addedMultiplyerScore)
        {
            scoreMultiplyer = scoreMultiplyer + addedMultiplyerScore;
        }
        static void Main(string[] args)
        {
           
            

          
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

            ShowHUD();


            Console.WriteLine("You take a stroll through the forest and start running from a squirrel. This causes you to trip on a rock.");
            Console.WriteLine();
            Console.WriteLine("You take 5 Damage.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            takeDamage(5);
            ShowHUD();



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


            takeDamage(15);
            ShowHUD();

            Console.WriteLine("You notice a crack in your shield, it must've happened after your fall earlier.");
            Console.WriteLine();
            Console.WriteLine("Your Shield has taken 25 durability");
            takeShieldDamage(25);
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            ShowHUD();

            Console.WriteLine("Devon challenges you to a duel, do you accept?");
            Console.ReadKey();

            Console.WriteLine("Great you accepted!");
            Console.WriteLine();

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Devon lands a hit on your shield. Your Shield Broke!");
            Console.WriteLine();
            Console.WriteLine("You swing back. You take Devon out with a single swing.");
            Console.WriteLine();
            Console.WriteLine("You won the duel without taking any damage!");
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

            takeShieldDamage(25);

            scoreMultiplyerAdded(1.5f);
            scoreAdded(100);

            ShowHUD();

            Console.WriteLine("The end for now...");




























        }
    }
}
