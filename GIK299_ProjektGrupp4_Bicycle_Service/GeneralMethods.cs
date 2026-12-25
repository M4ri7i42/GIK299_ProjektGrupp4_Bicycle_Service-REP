using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class GeneralMethods
    {
        // Put it here in case both customer and admin wishes to see the service alternatives
        public void DisplayServiceAlternatives()
        {
            Console.Clear();
            string path = (Path.GetFullPath("ServiceAlternatives.csv"));
            string[] read_path = File.ReadAllLines(path); // Reads all lines


            Console.WriteLine("* ───────────────-< # ───<***>─── # >─────────────-─ *");
            Console.WriteLine("║          ~ Possible Service Alternatives ~         ║");
            Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");
            Console.WriteLine();
            for (int i = 1; i < read_path.Length; i++)
            {
                string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Service: {splitLines[0]}");
                Console.WriteLine($"Price: {splitLines[1]} kr");
                Console.WriteLine($"Time: {splitLines[2]} min");
                Console.WriteLine();
            }

        }




        public void BookingsCSV_Path()
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "GIK299_ProjektGrupp4_Bicycle_Service");

            string csvPath = Path.Combine(AppContext.BaseDirectory, "Bookings.csv");


            string[] read_path = File.ReadAllLines(csvPath); 



            for (int i = 1; i < read_path.Length; i++)
            {
                string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Service: {splitLines[0]}");
                Console.WriteLine($"Price: {splitLines[1]} kr");
                Console.WriteLine($"Time: {splitLines[2]} min");
                Console.WriteLine($"Time: {splitLines[3]} min");
                Console.WriteLine($"Time: {splitLines[4]} min");
                Console.WriteLine($"Time: {splitLines[5]} min");
                
                Console.WriteLine();
            }

            Console.ReadLine();


            
        }
            

            


    }
}
