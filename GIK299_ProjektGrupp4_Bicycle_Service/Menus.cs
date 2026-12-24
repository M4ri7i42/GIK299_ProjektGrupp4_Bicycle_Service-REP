using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class Menus
    {


        public void Meny2()
        {
            bool Meny2 = true;


            while (Meny2)
            {



                // Add a method that displays the times and prices


                //DisplayServiceAlternatives();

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

                        //DisplayBookings();

                        //AddBooking();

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

















    }
}
