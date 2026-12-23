using GIK299_ProjektGrupp4_Bicycle_Service;

internal class Program
{

    static void Main(string[] args)
    {

         BikeServiceClass serviceTool = new BikeServiceClass();

        bool Meny1 = true;

        while (Meny1)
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

                    // Goal of the day! 
                    // Find out if you can return a value and grab it with a class and method




                    //bool aBool = serviceTool.TestMethod();
                    //Console.WriteLine(aBool);

                    //Console.ReadLine();


                    // Bingo, baby!




                    //serviceTool.AdminLogin();

                    bool successful_Login = serviceTool.AdminLogin_Check();


                    if (successful_Login)
                    {
                        Console.WriteLine($"successful_Login was {successful_Login}!");
                    }

                    else if (!successful_Login)
                    {
                        Console.WriteLine($"successful_Login was {successful_Login}...");
                    }

                    Console.Write("Press enter to continue: ");
                    Console.ReadLine();
                    Console.Clear();
                    break;

                case "2":
                    Console.Clear();
                    serviceTool.Meny2();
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
    }

























