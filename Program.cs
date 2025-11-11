using System;
using System.Globalization;

namespace Codecademy_ChooseOwnAdv
{
  class Program
  {
    static void Main(string[] args)
    {
      /* THE MISSING CLERIC*/

      //Asking for the hero's name.
      Console.WriteLine("THE MISSING CLERIC\n");
      Console.Write("Please tell me your name, dear Hero?: ");
      string name = Console.ReadLine();

      //This is to turn user's name to title case.
			TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
      name = textInfo.ToTitleCase(name.ToLower());
			Console.WriteLine($"Ahh, welcome {name}! We have an interesting quest from the town guild today.\nShall we have a look?");

      //Story intro.
      string intro = "The Head Cleric of the Temple of Mother Light, Sister Camelia, near the Inn has reported that one of their clerics has gone missing since two days ago.\nThe last time they saw her was when she took a quest for clipping some sheeps wool from Old Man Burnt's farm. The farm is about 3 hours walk from the town, and her name was Mia.";
      Console.WriteLine("\nTOWN GUILD");
      Console.WriteLine("\n" + intro + "\n");

      //Story flows.
      string findMiaYes = "You decide to take on the quest to find the cleric, Mia, at the farm. The journey should take about 3 hours so you should arrive just before noon.\n\n...3 hours passed\n\nAs you approach the farm, you can see a flock of sheep outside a barn house and about 50 paces away from it is a house with the front door opened.\n";

      string checkBarn = "You head towards the barn. As you get closer, the flock of sheeps nearby ran towards a tree as if guarding something.\n";

      string checkBarn2 = "You found the cleric sleeping soundly on a bunch of haystack. Look at her face, sleeping without a care in the world.\nThere are a few huge bags of wool near her. It looks like she's still clipping the sheeps, that's why she still haven't return yet.\nYou'll wait another 30 mins before waking her up & update her on her MIA status, and return to town to inform the sister of her safety.\n\nHAPPY END!";

      //Bad end flows.
      string findMiaNo = "You decided to return back to your silly hut and call it a day. Mia is still missing...\n\nBAD END";
			
      string checkHouse = "As you approach the opened front door, the smell of cream stew fills the air. This kinda made you hungry.\nFunny enough, you decided to return to town Inn and have your lunch.\nMia is still missing...\n\nBAD END";
      
      string checkSheep = "You took a detour towards the flock of sheep. As you step closer, you accidentally hit your elbow on one of the sheep's head making it and the whole flock extremely angry.\nYou ran away back to town for safety. Mia is still missing...\n\nBAD END"; 

			//Starting the story, the 1st turn.
			Console.WriteLine("Would you like to look for Mia?");
      Console.Write("Type YES or NO: ");
      string findMia = Console.ReadLine();
      findMia = findMia.ToLower();

			if (findMia == "yes")
			{
        Console.WriteLine("\n" + findMiaYes);
			}
      else
      {
        Console.WriteLine("\n" + findMiaNo);
        Environment.Exit(1);
      }

      //2nd turn.
      Console.WriteLine("Which one would you like to check first?");
      Console.Write("Type BARN or HOUSE: ");
      string investigate1 = Console.ReadLine();
      investigate1 = investigate1.ToLower();

			if (investigate1 == "barn")
			{
        Console.WriteLine("\n" + checkBarn);
			}
      else
      {
        Console.WriteLine("\n" + checkHouse);
				Environment.Exit(1);
			}

      //Final turn.
      Console.WriteLine("Do you want to check the sheep or just enter the barn?");
      Console.Write("Type SHEEP or BARN: ");
      string investigate2 = Console.ReadLine();
      investigate2 = investigate2.ToLower();

      if (investigate2 == "sheep")
      {
        Console.WriteLine(checkSheep);
      }
      else
      {
        Console.WriteLine(checkBarn2);
      }
		}
  }
}



