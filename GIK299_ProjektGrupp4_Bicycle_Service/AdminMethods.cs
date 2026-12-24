using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class AdminMethods
    {
        public bool AdminLogin()
        {
            bool foundAccount = false; // A check used to check if an account was found or not with the input details
            int redo_or_leave = 0;
            bool replayLoop = true; // Makse it possible to try and login multiple times if the first attempt failed

            string path = (Path.GetFullPath("InloggningsKonton.csv")); // Sets the path for where to look for the file
            string[] read_path = File.ReadAllLines(path); // The found data is stored in here



            Console.WriteLine("Please type in username:");
            string username_Input = Console.ReadLine();
            Console.WriteLine("Please type in password:");
            string password_Input = Console.ReadLine();

            while (replayLoop == true)
            {
                foundAccount = false; // A check used to check if an account was found or not with the input details

                for (int i = 1; i < read_path.Length; i++)
                {
                    string[] splitLines = read_path[i].Split(';');


                    if (username_Input == splitLines[0] && password_Input == splitLines[1])
                    {
                        Console.Clear();
                        foundAccount = true;
                        replayLoop = false;
                        break;
                    }
                }
                if (foundAccount == false)
                {
                    Console.Clear();
                    Console.WriteLine($"[ERROR] Incorrect login details");
                    Console.WriteLine("Press [1] to try again: ");
                    Console.WriteLine("Press [2] to exit login window");

                    while (!int.TryParse(Console.ReadLine(), out redo_or_leave))
                    {
                        Console.Clear();
                        Console.WriteLine("[ERROR] Input was not [1] or [2]");
                        Console.WriteLine("Press [1] to try again: ");
                        Console.WriteLine("Press [2] to exit login window");
                    }

                    if (redo_or_leave == 1)
                    {
                        Console.WriteLine("Please type in username:");
                        username_Input = Console.ReadLine();
                        Console.WriteLine("Please type in password:");
                        password_Input = Console.ReadLine();
                    }

                    else if (redo_or_leave == 2)
                    {
                        replayLoop = false;
                    }
                }
            }
            return foundAccount;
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




        public void DisplayBookings()
        {
            Console.Clear();

            string path = "";


            path = (Path.GetFullPath("Bokningar.csv"));


            string[] read_path = File.ReadAllLines(path); // Reads all lines

            for (int i = 1; i < read_path.Length; i++)
            {
                string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"BokningsID: {splitLines[0]}");
                Console.WriteLine($"Namn: {splitLines[1]}");
                Console.WriteLine($"Tjänst: {splitLines[2]}");
                Console.WriteLine($"Start Tid: {splitLines[3]}");
                Console.WriteLine($"Slut Tid: {splitLines[4]}");
                Console.WriteLine();
            }

        }



        public void Mechanic_ReadFile(int chosenFile_to_read)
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




    }
}
