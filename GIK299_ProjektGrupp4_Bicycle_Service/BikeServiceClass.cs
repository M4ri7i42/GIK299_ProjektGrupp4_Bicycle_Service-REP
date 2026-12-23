using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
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



                // Add a method that displays the times and prices


                DisplayServiceAlternatives();

                Console.WriteLine();
                Console.Write("Press enter to continue: ");
                Console.ReadLine();
                Console.Clear();



                Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
                Console.WriteLine("║   ~ [1] Tryck 1 för att anmäla skada ~             ║");
                Console.WriteLine("║   ~ [2] Tryck 2 för att byta hjul ~                ║");
                Console.WriteLine("║   ~ [3] Tryck 3 för att boka specifik service ~    ║");
                Console.WriteLine("║   ~ [4] Tryck 4 för att avsluta programmet ~       ║");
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

                        Console.WriteLine();

                        DisplayBookings();

                        AddBooking();

                        Console.Write("Tryck enter för att fortsätta till huvudmenyn: ");
                        Console.ReadLine();
                        Console.Clear();
                        return;


                    case "4":
                        Console.Clear();
                        Console.Write("Programmet avslutas, Tryck enter: ");
                        Console.ReadLine();
                        Console.Clear();
                        Environment.Exit(0);
                        break;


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

















        public void login_Successful_UserOptions()
        {
            bool usingMenu = true;


            while (usingMenu)
            {

                Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
                Console.WriteLine("║   ~ [1] Press 1 to display Bookings ~              ║");
                Console.WriteLine("║   ~ [2] Press 2 to display Storage ~               ║");
                Console.WriteLine("║   ~ [3] Press 3 to create an Order ~               ║");
                Console.WriteLine("║   ~ [4] Press 4 to display Logs ~                  ║");
                Console.WriteLine("║   ~ [5] Press 5 to print out a Reciept ~           ║");
                Console.WriteLine("║   ~ [6] Press 6 to leave Menu ~                    ║");
                Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");

                Console.WriteLine();
                Console.Write("Write here: ");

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

                    case "3":
                        Console.Clear();
                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        Environment.Exit(0);
                        break;

                    case "4":
                        Console.Clear();

                        Console.WriteLine();

                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;


                    case "5":
                        Console.Clear();

                        Console.WriteLine();

                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;


                    case "6":
                        Console.Clear();
                        usingMenu = false;
                        break;


                    default:
                        Console.Clear();
                        Console.WriteLine("Key press invalid");
                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                }


            }
        }







        private void DisplayServiceAlternatives()
        {
            Console.Clear();

            string path = "";


            path = (Path.GetFullPath("ServiceAlternativ.csv"));


            string[] read_path = File.ReadAllLines(path); // Reads all lines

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


        private void AddBooking()
        {
            Console.Clear();
            Console.WriteLine("Type Booking Name: ");

            string bookingName = Console.ReadLine();

            while (bookingName == "")
            {
                Console.Clear();
                Console.WriteLine("[ERROR] Empty input");
                Console.WriteLine("Type Booking Name: ");
                bookingName = Console.ReadLine();
            }

            Console.WriteLine($"Booking name: {bookingName}");


            Console.Clear();
            List<string> enumOptions = Enum.GetNames<ServiceAlternatives_Options>().ToList(); // Grabs the Enum's values and puts them in a List 


            
            
            int chosenService = 0;

            while (chosenService == 0)
            {
                for (int i = 0; i < enumOptions.Count; i++)
                {
                    Console.WriteLine($"[{i + 1}] {enumOptions[i]}");
                }

                Console.WriteLine();
                Console.WriteLine("Please pick one of the services displayed above:");
                Console.WriteLine("To choose an option, type the corresponding number []:");


                while (!int.TryParse(Console.ReadLine(), out chosenService) || chosenService != 1 && chosenService != 2 && chosenService != 3 && chosenService != 4 && chosenService != 5)
                {
                    Console.Clear();
                    for (int i = 0; i < enumOptions.Count; i++)
                    {
                        Console.WriteLine($"[{i + 1}] {enumOptions[i]}");
                    }

                    Console.WriteLine();
                    Console.WriteLine("[ERROR] Input was not an integer or between 1-6");
                    Console.WriteLine("Please pick one of the services displayed above:");
                    Console.WriteLine("To choose an option, type the corresponding number []:");

                    chosenService = 0;
                }

                string selectedService = "";

                if (chosenService == 1)
                {
                    selectedService = ServiceAlternatives_Options.BasService.ToString();
                }

                if (chosenService == 2)
                {
                    selectedService = ServiceAlternatives_Options.StandardService.ToString();
                }

                if (chosenService == 3)
                {
                    selectedService = ServiceAlternatives_Options.PremiumService.ToString();
                }

                if (chosenService == 4)
                {
                    selectedService = ServiceAlternatives_Options.ElCykelUppdatering.ToString();
                }

                if (chosenService == 5)
                {
                    selectedService = ServiceAlternatives_Options.ElCykelTillagg.ToString();
                }

                Console.WriteLine(selectedService);
            }


            // A document for reading available times between 8-17
            // Needs a button for the selection of time. (I suggest that we)

            Console.WriteLine("choose appointment: ");
            string preferredTime = Console.ReadLine().Replace(":", "");

            while (preferredTime == "")
            {
                Console.Clear();
                Console.WriteLine("[ERROR] Empty input");
                Console.WriteLine("Choose a Booking time: ");
                preferredTime = Console.ReadLine().Replace(":", "");
            }

            Console.WriteLine($"Preferred time: {preferredTime}");


            


















        }


        private enum ServiceAlternatives_Options
        {
            BasService,
            StandardService,
            PremiumService,
            ElCykelUppdatering,
            ElCykelTillagg
        }






        //public void While_Input_Is_Wrong_ENUM(string chosenENUM, string request, string userInput)
        //{
        //    // Run through a loop of the ENUM!

        //    Enum LocalENUM = Enum.Parse<ServiceAlternatives_Options>(chosenENUM, ignoreCase: true);


            
        //    List <string> enumOptions = Enum.GetNames<ServiceAlternatives_Options>().ToList(); // Grabs the Enum's values and puts them in a List 

            




        //    Console.WriteLine($"{request}");
        //    Console.WriteLine();

        //    for (int i = 0; i < enumOptions.Count; i++)
        //    {
        //        Console.WriteLine($"[{i + 1}] {enumOptions[i]}");
        //    }


        //    Console.ReadLine();

        //    //while (!userInput = )
        //    //{

        //    //}

        //    //Console.Clear();
        //    //Console.WriteLine("[ERROR] Input was not correct");

        //}
            

            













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



















    }
}
