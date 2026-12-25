using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    
    internal class AdminMethods
    {

        GeneralMethods generalMethod = new GeneralMethods();
        CustomerMethods customerMethod = new CustomerMethods();
        Paths filePath = new Paths();


        // Put here because the Customers didn't need an account but can be used for both
        public bool LoginMethod()
        {
            bool foundAccount = false; // A check used to check if an account was found or not with the input details
            int redo_or_leave = 0;
            bool replayLoop = true; // Makse it possible to try and login multiple times if the first attempt failed

            


            string path = filePath.AccountsCSV_Path(); // Doesn't work?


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
                        Console.Clear();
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


        // Put here because only the Admin is allowed to see all bookings

        // [Think... Is a CSV file the best option here?] [How about putting it in a list first?]
        // [I believe that we will start by creating a class for handling such a thing through a list and then shove those values into the CSV file. Empty values will either get the name 'empty' or 'null']
        public void DisplayAllBookings()
        {
            Console.Clear();

            string path = filePath.BookingsCSV_Path();

            string[] read_path = File.ReadAllLines(path); // Reads all lines

            for (int i = 1; i < read_path.Length; i++)
            {
                string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Booking ID: {splitLines[0]}");
                Console.WriteLine($"Name: {splitLines[1]}");
                Console.WriteLine($"Service: {splitLines[2]}");
                Console.WriteLine($"Start Time: {splitLines[3]}");
                Console.WriteLine($"End Time: {splitLines[4]}");
                Console.WriteLine($"Available or Taken: {splitLines[5]}");
                Console.WriteLine($"Day: {splitLines[6]}");
                Console.WriteLine($"Month: {splitLines[7]}");
                Console.WriteLine($"Year: {splitLines[8]}");
                Console.WriteLine();
            }

        }



        public void DisplayWeeklyBookings()
        {
            Console.Clear();
            int NextWeek = 0;
            int currentFirstdayOfweek = 1;
            int currentLastdayOfweek = 7;
           

            



            string path = filePath.BookingsCSV_Path();

            string[] read_path = File.ReadAllLines(path); // Reads all lines



            if (read_path.Length != currentFirstdayOfweek && read_path.Length != currentLastdayOfweek)
            {

            }



            // How about checking each column? If (!splitLines[2])
            //{
            //  splitLines[2] = Console.WriteLine("");  
            //}

            // Actually, scratch this, we don't want anything but bookings in the csv file.


            for (int i = 1; i < 8; i++)
            {
                string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                //if (splitLines[6] == "1")
                //{

                //}

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Booking ID: {splitLines[0]}");
                Console.WriteLine($"Name: {splitLines[1]}");
                Console.WriteLine($"Service: {splitLines[2]}");
                Console.WriteLine($"Start Time: {splitLines[3]}");
                Console.WriteLine($"End Time: {splitLines[4]}");
                Console.WriteLine($"Available or Taken: {splitLines[5]}");
                Console.WriteLine($"Day: {splitLines[6]}");
                Console.WriteLine($"Month: {splitLines[7]}");
                Console.WriteLine($"Year: {splitLines[8]}");
                Console.WriteLine();
                

                
            }


            //Console.WriteLine("Press either <-- or --> to switch between weeks");
            //ConsoleKeyInfo Input = Console.ReadKey(intercept: true);

            //if (Input.Key == ConsoleKey.RightArrow)
            //{
            //    Console.WriteLine("Bam! RightArrow was pressed!");
            //}

            //else if (Input.Key == ConsoleKey.LeftArrow)
            //{
            //    Console.WriteLine("Bam! LeftArrow was pressed!");
            //}
            //Console.ReadLine();




        }




        public void AddBooking()
        {
            // Include an auto increment value for ID session // Make it not repeat (Store the values in a list perhaps?)

            // Set true on empty spots in the list?

            List<string> BookingID = new List<string>();
            BookingID = []; // A list that will keep track of the session ID. This way the same ID won't be repeated twice

            Console.WriteLine("Type Booking name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Type service Type; ");
            string service = Console.ReadLine();


            // [1] Select service using an enum
            // [2] Extract the service time 

            // [3] Only display the options that can be fitted in with the 

        }

        // If booked times, display them in the terminal.
        // Otherwise, display a fixed set of days that are just empty. (Bloody genius!)


        //record (DateOnly date, TimeOnly bookedTime, )























        // Currently not in use [DELETE?]
        private void DisplayExistingAccounts_IncludingPassword()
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







    }
}
