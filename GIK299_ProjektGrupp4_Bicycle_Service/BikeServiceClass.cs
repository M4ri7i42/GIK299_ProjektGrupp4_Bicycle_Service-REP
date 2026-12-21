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

            string path = "";

            

            


            


            if (chosenFile_to_read == 1)
            {
                //pathToPDF = @"C:\\Users\\mar14\\OneDrive - Högskolan Dalarna\\Högskolan dalarna Year 1\\OOP C_SHARP\\GIK299_ProjektGrupp4_Bicycle_Service\\Extra files (Assignments instructions + pdf for prices)\\VerkstadsLager.csv";

                //string docs = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                //string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                //string path = Path.Combine(docs, "(folder?)", "VerkstadsLager.csv");
                path = (Path.GetFullPath("VerkstadsLager.csv"));


                //Console.WriteLine(pathToPDF);
                //Console.ReadLine();

                
                //string path = 

                //                                  [[Do a path for each developer and then a default in download folder]]






                //pathToPDF = Path.Combine(AppContext.BaseDirectory, "Extra files (Assignments instructions + pdf for prices)", "VerkstadsLager.csv");

                string[] read_path = File.ReadAllLines(path); // Reads all lines

                for (int i = 1; i < read_path.Length; i++)
                {
                    string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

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
        }





        public void AdminLogin()
        {
            Console.WriteLine("Please type in username:"); 
            string username_Input = Console.ReadLine();
            Console.WriteLine("Please type in password:"); 
            string password_Input = Console.ReadLine();


            AdminLogin_Check(username_Input, password_Input);




            Console.WriteLine("You made it out of the loop?! No way!");
            Console.ReadLine();
























            Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
            Console.WriteLine("║   ~ [1] Tryck 1 för att visa lager status ~        ║");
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




        private void ReadExistingAccounts()
        {
            string path = "";
            path = (Path.GetFullPath("InloggningsKonton.csv"));
            string[] read_path = File.ReadAllLines(path); 

            for (int i = 1; i < read_path.Length; i++)
            {
                string[] splitLines = read_path[i].Split(';'); 

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Username: {splitLines[0]}");
                Console.WriteLine($"Password: {splitLines[1]}");
                Console.WriteLine($"Account Type: {splitLines[2]}");
               
                Console.WriteLine();
            }
        }




        private void AdminLogin_Check(string username_Input, string password_Input)
        {
            int redoLogin_orContinue = 0;

            while (redoLogin_orContinue != 2)
            {
                int foundAccount= 0;
                string path = "";
                path = (Path.GetFullPath("InloggningsKonton.csv"));
                string[] read_path = File.ReadAllLines(path);

                for (int i = 1; i < read_path.Length; i++)
                {
                    string[] splitLines = read_path[i].Split(';');


                    if (username_Input == splitLines[0] && password_Input == splitLines[1])
                    {
                        Console.Clear();
                        foundAccount++;
                        Console.WriteLine($"[Success] '{username_Input}' was found in the database");
                        Console.WriteLine("Move onto password? Press [2]");
                        redoLogin_orContinue = 2;
                        break;
                    }
                }
                if (foundAccount == 0)
                {
                    Console.Clear();
                    Console.WriteLine($"[ERROR] Incorrect login details");
                    redoLogin_orContinue = 1;

                }



                if (redoLogin_orContinue == 1)
                {
                    Console.WriteLine("Please type in username:");
                    username_Input = Console.ReadLine();
                    Console.WriteLine("Please type in password:");
                    password_Input = Console.ReadLine();
                }
            } 
        }




        //private void PasswordLogin_UsernameCheck(string password_Input)
        //{
        //    int redoPassword_orContinue = 0;

        //    while (redoPassword_orContinue != 2)
        //    {
        //        int foundPassword = 0;
        //        string path = "";
        //        path = (Path.GetFullPath("InloggningsKonton.csv"));
        //        string[] read_path = File.ReadAllLines(path);

        //        for (int i = 1; i < read_path.Length; i++)
        //        {
        //            string[] splitLines = read_path[i].Split(';');


        //            if (password_Input == splitLines[0])
        //            {
        //                Console.Clear();
        //                foundPassword++;
        //                Console.WriteLine($"[Success] {username_Input} was found in the database");
        //                break;
        //            }
        //        }
        //        if (foundUsername == 0)
        //        {
        //            Console.Clear();
        //            Console.WriteLine($"[ERROR] {username_Input} was not found in the database");
        //        }

        //        Console.WriteLine("Type again? Press [1]");
        //        Console.WriteLine("Move onto password? Press [2]");

        //        while (!int.TryParse(Console.ReadLine(), out redoUsername_orContinue))
        //        {
        //            Console.Clear();
        //            Console.WriteLine("[ERROR] Input was not [1] or [2]");
        //            Console.WriteLine("Type again? Press [1]");
        //            Console.WriteLine("Move onto password? Press [2]");
        //        }

        //        if (redoUsername_orContinue == 1)
        //        {
        //            Console.Clear();
        //            Console.WriteLine("Please type in username:");
        //            username_Input = Console.ReadLine();
        //        }
        //    }
        //}





























    }
}
