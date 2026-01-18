using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace Pandemic
{
    internal class Variables
    {
        public static int Players;
        public static int Epidemics;
        public static int TotalEpidemics = Epidemics;
        public static int InfectionRate = 2;
        public static int Outbreaks = 0;


        public static Pandemic pandemic = new Pandemic();
        
        public static Player1 player1;
        public static Player2 player2;
        public static Player3 player3;
        public static Player4 player4;
        
        public static string rolecheck1;
        public static string rolecheck2;
        public static string rolecheck3;
        public static string rolecheck4;
        
        public static List<string> playerdeck = new List<string>();
        public static List<string> playerdiscard = new List<string>();
        public static List<string> infection = new List<string>();
        public static List<string> infectiondiscard = new List<string>();

        public static bool player1turn = false;
        public static bool player2turn = false;

        public static List<string> names = new List<string>() {
            "Black",
            "Blue",
            "Red",
            "Yellow"};
        public static List<string> Rolenames = new List<string>() {
            "Contingency Planner",
            "Quarantine Specialist",
            "Operations Expert",
            "Scientist",
            "Researcher",
            "Medic",
            "Dispatcher"};
        public static List<string> Actions = new List<string>()
        {
            "Drive/Ferry",
            "Direct Flight",
            "Charter Flight",
            "Shuttle Flight",
            "Build Research Station",
            "Treat Disease",
            "Share Knowledge",
            "Discover Cure" };
    }
}
