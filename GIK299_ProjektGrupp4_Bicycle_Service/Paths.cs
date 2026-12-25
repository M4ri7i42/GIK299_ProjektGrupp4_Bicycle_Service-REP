using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class Paths
    {
        // A path to the 'Bookings' file that's in .CSV-format
        public string BookingsCSV_Path()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "Bookings.csv");
            return csvPath;
        }



    }
}
