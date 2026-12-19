using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class BikeServiceClass
    {


    








        public void AdminLogin()
        {
            Console.WriteLine("Please type in username:");

            for (int i = 0; i < )
            {

            }







            Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
            Console.WriteLine("║   ~ [1] Tryck 1 för att visa lager status ~       ║");
            Console.WriteLine("║   ~ [2] Tryck 2 för att Se servicealternativ ~     ║");
            Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Clear();
                    //put the variable here
                    Console.WriteLine();

                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                    Console.Clear();
                    break;

                case "2":
                    Console.Clear();
                    //put the variable here
                    Console.WriteLine();

                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                    Console.Clear();
                    break;
            }




        }













        public void PathSelection() // Currently not in use at all (Might delete)
        {
            Console.WriteLine("Press respective number[] to pick a file path");
        }


        public void ReadFile (int chosenFile_to_read)
        {
            string pathToPDF = "";

            Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
            Console.WriteLine("║   ~ [1] Tryck 1 för att se lager status ~          ║");
            Console.WriteLine("║   ~ [2] Tryck 2 för att Se... (not decided yet)  ~ ║");
            Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");


            while (chosenFile_to_read != 1 && chosenFile_to_read != 2 && chosenFile_to_read != 3)
            {
                Console.Clear();
                Console.WriteLine("[ERROR] Input was not an integer");
                Console.WriteLine();
                Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
                Console.WriteLine("║   ~ [1] Tryck 1 för att se lager status ~          ║");
                Console.WriteLine("║   ~ [2] Tryck 2 för att Se... (not decided yet)  ~ ║");
                Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");

            }


            //Console.WriteLine("Press respective number[] to pick what file to read");
            //Console.WriteLine("[1] Services, Price & Time");

            if (chosenFile_to_read == 1)
            {
                pathToPDF = @"C:\\Users\\mar14\\OneDrive - Högskolan Dalarna\\Högskolan dalarna Year 1\\OOP C_SHARP\\GIK299_ProjektGrupp4_Bicycle_Service\\Extra files (Assignments instructions + pdf for prices)\\VerkstadsLager.csv";
            }




            string[] read_pathToPDF = File.ReadAllLines(pathToPDF); // Reads all lines



            for (int i = 1; i < read_pathToPDF.Length; i++) // For every line...
            {
                string[] splitLines = read_pathToPDF[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Service: {splitLines[1]}");
                Console.WriteLine($"Price: {splitLines[4]} kr");
                Console.WriteLine($"Time: {splitLines[5]} min");

                Console.WriteLine();
            }



            
        }
            





        





    }
}
