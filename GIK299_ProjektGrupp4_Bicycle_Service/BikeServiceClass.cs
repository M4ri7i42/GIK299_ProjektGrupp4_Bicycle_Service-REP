using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class BikeServiceClass
    {


        public BikeServiceClass ()
        {



        }



        public void PathSelection() // Currently not in use at all (Might delete)
        {
            Console.WriteLine("Press respective number[] to pick a file path");
        }


        public void ReadFile ()
        {
            //Console.WriteLine("Press respective number[] to pick what file to read");
            //Console.WriteLine("[1] Services, Price & Time");


            string pathToPDF = @"C:\\Users\\mar14\\OneDrive - Högskolan Dalarna\\Högskolan dalarna Year 1\\OOP C_SHARP\\GIK299_ProjektGrupp4_Bicycle_Service\\Extra files (Assignments instructions + pdf for prices)\\VerkstadsLager.csv";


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
            
        public void Meny2()
        {
            bool Meny2 = true;

            while (Meny2)
            {

                Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
                Console.WriteLine("║   ~ [1] Tryck 1 för att anmäla skåda ~             ║");
                Console.WriteLine("║   ~ [2] Tryck 2 för att byta hjul ~                ║");
                Console.WriteLine("║   ~ [3] Tryck 3 för att avsluta programmet ~       ║");
                Console.WriteLine("║   ~ [4] Tryck 4 för att flytta till huvudmenyn ~   ║");
                Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");

                Console.WriteLine();
                Console.Write("Skriv här: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Clear();
                        //put the variable here
                        Console.WriteLine();

                        Console.Write("Tryck enter för att fortsätta: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "2":
                        Console.Clear();
                        //put the variable here
                        Console.WriteLine();

                        Console.Write("Tryck enter för att fortsätta: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "3":
                        Console.Clear();
                        Console.Write("Programmet avslutas, Tryck enter: ");
                        Console.ReadLine();
                        Console.Clear();
                        Environment.Exit(0);
                        break;

                    case "4":
                        Console.Clear();

                        Console.WriteLine();

                        Console.Write("Tryck enter för att fortsätta till huvudmenyn: ");
                        Console.ReadLine();
                        Console.Clear();
                        return;

                    default:
                        Console.Clear();
                        Console.WriteLine("Denna Tangent finns inte, Försök igen");
                        Console.Write("Tryck enter för att fortsätta: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                }


            }
        }




        





    }
}
