using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pandemic
{
    internal class PlayerDeck
    {
        public static int Blackcubes = 24;
        public static int Bluecubes = 24;
        public static int Redcubes = 24;
        public static int Yellowcubes = 24;
        public static int researchstations = 5;
        public static bool Blackcured = false;
        public static bool Bluecured = false;
        public static bool Redcured = false;
        public static bool Yellowcured = false;
        //public static List<string> Events = new List<string>
        //{
        //    "Airlift",
        //    "Government Grant",
        //    "One Quiet Night",
        //    "Forecast",
        //    "Resilient Population"
        //};
        public static List<string> Black = new List<string> {
            "Algiers",
            "Istanbul",
            "Cairo",
            "Moscow",
            "Baghdad",
            "Riyadh",
            "Tehran",
            "Karachi",
            "Mumbai",
            "Delhi",
            "Kolkata",
            "Chennai" };
        public static List<string> Blue = new List<string> {
            "San Francisco",
            "Chicago",
            "Atlanta",
            "Montreal",
            "Washington",
            "New York",
            "London",
            "Madrid",
            "Paris",
            "Essen",
            "Milan",
            "St. Petersburg" };
        public static List<string> Red = new List<string> {
            "Jakarta",
            "Bangkok",
            "Ho Chi Minh City",
            "Hong Kong",
            "Shanghai",
            "Beijing",
            "Seoul",
            "Tokyo",
            "Osaka",
            "Taipei",
            "Manila",
            "Sydney" };
        public static List<string> Yellow = new List<string> {
            "Los Angeles",
            "Mexico City",
            "Miami",
            "Bogota",
            "Lima",
            "Santiago",
            "Buenos Aires",
            "Sao Paulo",
            "Lagos",
            "Kinshasa",
            "Johannesburg",
            "Khartoum" };
     
        //public static List<bool> Blackblocked = new List<bool> {
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false };
        //public static List<bool> Blueblocked = new List<bool> {
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false };
        //public static List<bool> Redblocked = new List<bool> {
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false };
        //public static List<bool> Yellowblocked = new List<bool> {
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false,
        //    false };

        public static List<int> Blackpop = new List<int>
        {
            3700000,
            15460000,
            21750000,
            12680000,
            7711000,
            7682000,
            9500000,
            17236000,
            21297000,
            32941000,
            15332000,
            4900000,
        };
        public static List<int> Bluepop = new List<int>
        {
            815000,
            2670000,
            496000,
            4308000,
            712000,
            8468000,
            8982000,
            6714000,
            2161000,
            583000,
            3149000,
            5561000,
        };
        public static List<int> Redpop = new List<int>
        {
            11249000,
            10900000,
            9077000,
            7488000,
            29211000,
            21766000,
            9988000,
            37194000,
            19013000,
            2646000,
            14667000,
            5121000,
        };
        public static List<int> Yellowpop = new List<int>
        {
            3849000,
            22085000,
            439000,
            11344000,
            11204000,
            6903000,
            15490000,
            22620000,
            15946000,
            16316000,
            5635000,
            6344000,
        };
        public static List<bool> Blackstation = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Bluestation = new List<bool> {
            false,
            false,
            true,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Redstation = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Yellowstation = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };

        public static List<List<string>> BlueConnect = new List<List<string>>
        {
            new List<string>
            {
                "Tokyo",
                "Manila",
                "Chicaco",
                "Los Angeles"
            },
            new List<string>
            {
                "San Francisco",
                "Montreal",
                "Los Angeles",
                "Atlanta",
                "Mexico City"
            },
            new List<string>
            {
                "Chicago",
                "Washington",
                "Miami"
            },
            new List<string>
            {
                "Chicago",
                "Washington",
                "New York"
            },
            new List<string>
            {
                "Atlanta",
                "Montreal",
                "New York",
                "Miami"
            },
            new List<string>
            {
                "Montreal",
                "Washington",
                "Madrid",
                "London"
            },
            new List<string>
            {
                "New York",
                "Madrid",
                "Paris",
                "Essen"
            },
            new List<string>
            {
                "New York",
                "London",
                "Paris",
                "Algiers",
                "Sao Paulo"
            },
            new List<string>
            {
                "London",
                "Madrid",
                "Milan",
                "Algiers",
                "Essen"
            },
            new List<string>
            {
                "London",
                "Paris",
                "Milan",
                "St. Petersburg"
            },
            new List<string>
            {
                "Essen",
                "Paris",
                "Istanbul"
            },
            new List<string>
            {
                "Essen",
                "Istanbul",
                "Moscow"
            }
        };
        public static List<List<string>> YellowConnect = new List<List<string>>
        {
            new List<string>
            {
                "Sydney",
                "San Francisco",
                "Chicago",
                "Mexico City"
            },
            new List<string>
            {
                "Los Angeles",
                "Chicago",
                "Miami",
                "Bogota",
                "Lima"
            },
            new List<string>
            {
                "Mexico City",
                "Atlanta",
                "Washington",
                "Bogota"
            },
            new List<string>
            {
                "Mexico City",
                "Miami",
                "Lima",
                "Sao Paulo",
                "Buenos Aires"
            },
            new List<string>
            {
                "Mexico City",
                "Santiago",
                "Bogota"
            },
            new List<string>
            {
                "Lima"
            },
            new List<string>
            {
                "Bogota",
                "Sao Paulo"
            },
            new List<string>
            {
                "Bogota",
                "Buenos Aires",
                "Madrid",
                "Lagos"
            },
            new List<string>
            {
                "Sao Paulo",
                "Kinshasa",
                "Khartoum"
            },
            new List<string>
            {
                "Lagos",
                "Khartoum",
                "Johannesburg"
            },
            new List<string>
            {
                "Kinshasa",
                "Khartoum"
            },
            new List<string>
            {
                "Lagos",
                "Kinshasa",
                "Johannesburg",
                "Cairo"
            }
        };
        public static List<List<string>> BlackConnect = new List<List<string>>
        {
            new List<string>
            {
                "Madrid",
                "Paris",
                "Istanbul",
                "Cairo"
            },
            new List<string>
            {
                "Algiers",
                "Milan",
                "St. Petersburg",
                "Moscow",
                "Baghdad",
                "Cairo"
            },
            new List<string>
            {
                "Algiers",
                "Istanbul",
                "Baghdad",
                "Riyadh",
                "Khartoum"
            },
            new List<string>
            {
                "St. Petersburg",
                "Istanbul",
                "Tehran"
            },
            new List<string>
            {
                "Istanbul",
                "Tehran",
                "Karachi",
                "Riyadh",
                "Cairo"
            },
            new List<string>
            {
                "Cairo",
                "Baghdad",
                "Karachi"
            },
            new List<string>
            {
                "Moscow",
                "Delhi",
                "Karachi",
                "Baghdad"
            },
            new List<string>
            {
                "Tehran",
                "Baghdad",
                "Riyadh",
                "Mumbai",
                "Delhi"
            },
            new List<string>
            {
                "Karachi",
                "Delhi",
                "Chennai"
            },
            new List<string>
            {
                "Karachi",
                "Tehran",
                "Mumbai",
                "Chennai",
                "Kolkata"
            },
            new List<string>
            {
                "Delhi",
                "Chennai",
                "Bangkok",
                "Hong Kong"
            },
            new List<string>
            {
                "Mumbai",
                "Delhi",
                "Kolkata",
                "Bangkok",
                "Jakarta"
            }
        };
        public static List<bool> Blackchecked = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Bluechecked = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Redchecked = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<bool> Yellowchecked = new List<bool> {
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false,
            false };
        public static List<List<string>> RedConnect = new List<List<string>>
        {
            new List<string>
            {
                "Chennai",
                "Bangkok",
                "Ho Chi Minh City",
                "Sydney"
            },
            new List<string>
            {
                "Kolkata",
                "CHennai",
                "Jakarta",
                "Ho Chi Minh City",
                "Hong Kong"
            },
            new List<string>
            {
                "Bangkok",
                "Hong Kong",
                "Jakarta",
                "Manila"
            },
            new List<string>
            {
                "Kolkata",
                "Bangkok",
                "Ho Chi Minh City",
                "Manila",
                "Taipei",
                "Shanghai"
            },
            new List<string>
            {
                "Beijing",
                "Seoul",
                "Tokyo",
                "Taipei",
                "Hong Kong"
            },
            new List<string>
            {
                "Seoul",
                "Shanghai"
            },
            new List<string>
            {
                "Beijing",
                "Shanghai",
                "Tokyo"
            },
            new List<string>
            {
                "Shanghai",
                "Seoul",
                "San Francisco",
                "Osaka"
            },
            new List<string>
            {
                "Taipei",
                "Tokyo"
            },
            new List<string>
            {
                "Hong Kong",
                "Shanghai",
                "Osaka",
                "Manila"
            },
            new List<string>
            {
                "Ho Chi Minh City",
                "Hong Kong",
                "Taipei",
                "San Francisco",
                "Sydney"
            },
            new List<string>
            {
                "Jakarta",
                "Manila",
                "Los Angeles"
            }
        };

        public static List<List<int>> Blackplaced = new List<List<int>>
        {
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            }
        };
        public static List<List<int>> Blueplaced = new List<List<int>>
        {
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            }
        };
        public static List<List<int>> Redplaced = new List<List<int>>
        {
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            }
        };
        public static List<List<int>> Yellowplaced = new List<List<int>>
        {
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            },
            new List<int>
            {
                0,0,0,0
            }
        };

    }
}
