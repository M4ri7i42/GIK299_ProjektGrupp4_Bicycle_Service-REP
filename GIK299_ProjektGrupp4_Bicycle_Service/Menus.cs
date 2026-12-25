using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class Menus
    {
        
        GeneralMethods generalMethod = new GeneralMethods();
        CustomerMethods customerMethod = new CustomerMethods();
        AdminMethods adminMethod = new AdminMethods();

        // The first menu that the user sees
        public void MainMenu()
        {

            generalMethod.BookingsCSV_Path();


            bool activeMenu = true;

            while (activeMenu)
            {
                Console.WriteLine("    |~Välkommen till Lekmans Verkstad~|");
                Console.WriteLine("~------------------------------------------~");
                Console.WriteLine("|~Tryck enter för att fortsätta till menyn~|");
                Console.ReadLine();
                Console.Clear();

                Console.WriteLine("* ────────────< ─*─ # [HuvudMeny] # ─*─ >─────────── *");
                Console.WriteLine("║   ~ [1] Tryck 1 för att logga in som Admin ~       ║");
                Console.WriteLine("║   ~ [2] Tryck 2 för att Se servicealternativ ~     ║");
                Console.WriteLine("║   ~ [3] Tryck 3 för att avsluta programmet ~       ║");
                Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");

                Console.WriteLine();
                Console.Write("Skriv här: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Clear();
                        bool loginAttempt = adminMethod.LoginMethod();

                        if (loginAttempt)
                        {
                            AdminMenu();
                        }

                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "2":
                        Console.Clear();
                        CustomerMenu(); // Displays the menu for customers
                        Console.WriteLine();

                        Console.Write("Press enter to continue: ");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Programmet avslutas");
                        Console.Write("Tryck enter för att fortsätta: ");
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
        

        // The menu shown if the user is a customer
        public void CustomerMenu()
        {
            bool activeMenu = true;


            while (activeMenu)
            { 
                generalMethod.DisplayServiceAlternatives();

                Console.WriteLine();
                Console.Write("Tryck enter för att fortsätta: ");
                Console.ReadLine();
                Console.Clear();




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

        

        // The menu shown if the user is an Admin/Mechanic/Owner
        public void AdminMenu()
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
