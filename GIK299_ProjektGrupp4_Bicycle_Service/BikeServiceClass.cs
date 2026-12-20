using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class BikeServiceClass
    {


    

















            

            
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




        

        


        public void Mechanic_ReadFile (int chosenFile_to_read)
        {
            Console.Clear();

            string pathToPDF = "";

            

            


            


            if (chosenFile_to_read == 1)
            {
                //pathToPDF = @"C:\\Users\\mar14\\OneDrive - Högskolan Dalarna\\Högskolan dalarna Year 1\\OOP C_SHARP\\GIK299_ProjektGrupp4_Bicycle_Service\\Extra files (Assignments instructions + pdf for prices)\\VerkstadsLager.csv";

                //string docs = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                //string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string path = Path.Combine(docs, "(folder?)", "VerkstadsLager.csv");
                pathToPDF = (Path.GetFullPath("VerkstadsLager.csv"));


                //Console.WriteLine(pathToPDF);
                //Console.ReadLine();

                
                //string path = 

                //                                  [[Do a path for each developer and then a default in download folder]]






                //pathToPDF = Path.Combine(AppContext.BaseDirectory, "Extra files (Assignments instructions + pdf for prices)", "VerkstadsLager.csv");

                string[] read_pathToPDF = File.ReadAllLines(pathToPDF); // Reads all lines

                for (int i = 1; i < read_pathToPDF.Length; i++)
                {
                    string[] splitLines = read_pathToPDF[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                    Console.WriteLine($"[{i}]");
                    Console.WriteLine($"Article Number: {splitLines[0]}");
                    Console.WriteLine($"Service: {splitLines[1]}");
                    Console.WriteLine($"Type: {splitLines[2]}");
                    Console.WriteLine($"Unit: {splitLines[3]}");
                    Console.WriteLine($"Price: {splitLines[4]} kr");
                    Console.WriteLine($"Time: {splitLines[5]} min");

                    Console.WriteLine();


                }

            }





            //Console.WriteLine("Press respective number[] to pick what file to read");
            //Console.WriteLine("[1] Services, Price & Time");
            //              (OLD STUFF)



            //for (int i = 1; i < read_pathToPDF.Length; i++) 
            //{
            //    string[] splitLines = read_pathToPDF[i].Split(';'); 

            //    Console.WriteLine($"[{i}]");
            //    Console.WriteLine($"Service: {splitLines[1]}");
            //    Console.WriteLine($"Price: {splitLines[4]} kr");
            //    Console.WriteLine($"Time: {splitLines[5]} min");

            //    Console.WriteLine();
            //}




        }





        public void AdminLogin()
        {
            //Console.WriteLine("Please type in username:"); // Log in window will be implemented later








            Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
            Console.WriteLine("║   ~ [1] Tryck 1 för att visa lager status ~       ║");
            Console.WriteLine("║   ~ [2] Tryck 2 för att Se servicealternativ ~     ║");
            Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");
            switch (Console.ReadLine())
            {
                case "1":
                    int chosenFile_To_read = 1;
                    Mechanic_ReadFile(chosenFile_To_read);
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

                default:
                    Console.Clear();
                    Console.WriteLine("[ERROR] Input was not [1] or [2]");

                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                    Console.Clear();
                    break;

            }




        }












    }
}
