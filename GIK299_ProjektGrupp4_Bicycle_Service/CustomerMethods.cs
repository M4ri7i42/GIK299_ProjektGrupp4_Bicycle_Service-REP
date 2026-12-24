using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class CustomerMethods
    {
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



            Console.Clear();
            //List<string> enumOptions = Enum.GetNames<ServiceAlternatives_Options>().ToList(); // Grabs the Enum's values and puts them in a List 





            int chosenService = 0;

            while (chosenService == 0)
            {
                //for (int i = 0; i < enumOptions.Count; i++)
                {
                    //Console.WriteLine($"[{i + 1}] {enumOptions[i]}");
                }

                Console.WriteLine();
                Console.WriteLine("Please pick one of the services displayed above:");
                Console.WriteLine("To choose an option, type the corresponding number []:");


                while (!int.TryParse(Console.ReadLine(), out chosenService) || chosenService != 1 && chosenService != 2 && chosenService != 3 && chosenService != 4 && chosenService != 5)
                {
                    Console.Clear();
                    //for (int i = 0; i < enumOptions.Count; i++)
                    {
                        //Console.WriteLine($"[{i + 1}] {enumOptions[i]}");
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
                    //selectedService = ServiceAlternatives_Options.BasService.ToString();
                    Console.Clear();
                    Console.WriteLine($"Booking name: [{bookingName}]");
                    Console.WriteLine($"Chosen service: {selectedService}");
                }

                if (chosenService == 2)
                {
                    //selectedService = ServiceAlternatives_Options.StandardService.ToString();
                    Console.Clear();
                    Console.WriteLine($"Booking name: [{bookingName}]");
                    Console.WriteLine($"Chosen service: [{selectedService}]");
                }

                if (chosenService == 3)
                {
                    //selectedService = ServiceAlternatives_Options.PremiumService.ToString();
                    Console.Clear();
                    Console.WriteLine($"Booking name: [{bookingName}]");
                    Console.WriteLine($"Chosen service: [{selectedService}]");
                }

                if (chosenService == 4)
                {
                    //selectedService = ServiceAlternatives_Options.ElCykelUppdatering.ToString();
                    Console.Clear();
                    Console.WriteLine($"Booking name: [{bookingName}]");
                    Console.WriteLine($"Chosen service: [{selectedService}]");
                }

                if (chosenService == 5)
                {
                    //selectedService = ServiceAlternatives_Options.ElCykelTillagg.ToString();
                    Console.Clear();
                    Console.WriteLine($"Booking name: [{bookingName}]");
                    Console.WriteLine($"Chosen service: [{selectedService}]");
                }
            }


            // A document for reading available times between 8-17


            //List<string> takenTimeORnot_enumOptions = Enum.GetNames<TakenBookingTimeOrNot>().ToList();

            string path = (Path.GetFullPath("Bokningar.csv"));
            string[] read_path = File.ReadAllLines(path); // Reads all lines

            Console.WriteLine();
            Console.WriteLine("Available times: ");

            //for (int i = 1; i < read_path.Length; i++)
            //{
            //    string[] splitLines = read_path[i].Split(';'); // Splits all lines so that each column can be grabbed individually


            //    if (splitLines[1])
            //    {

            //    }

            //    Console.WriteLine($"[{i}]");

            //    Console.WriteLine($"Start time: {splitLines[0]}");
            //    Console.WriteLine($"End time: {splitLines[1]}");
            //    Console.WriteLine($"Type: {splitLines[2]}");
            //    Console.WriteLine($"Unit: {splitLines[3]}");
            //    Console.WriteLine($"Price: {splitLines[4]} kr");
            //    Console.WriteLine($"Time: {splitLines[5]} min");

            //    Console.WriteLine();


            //}





            Console.WriteLine();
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




    }
}
