using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class Paths
    {
        // Each method contains a path to the each respective CSV-file in file that's in .CSV-format
        


        public string BookingsCSV_Path()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "Bookings.csv");
            return csvPath;
        }

        public string AccountsCSV_Path()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "Accounts.csv");
            return csvPath;
        }

        public string ServiceAlternativesCSV_Path()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "ServiceAlternatives.csv");
            return csvPath;
        }


        // Contains a tracker for the sessionID within 'Bookings.csv'
        // Prevents the same ID from being used twice
        public string SessionID_TrackerCSV_Path()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "SessionID_Tracker.csv");
            return csvPath;
        }

        public string VerkstadsLager()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "VerkstadsLager.csv");
            return csvPath;
        }







    }
}
