using GIK299_ProjektGrupp4_Bicycle_Service;

internal class Program
{

    static void Main(string[] args)
    {

        BikeServiceClass serviceTool = new BikeServiceClass();



        //serviceTool.While_Input_Is_Wrong_ENUM("Message one", "Message 2", "Message 3");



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
                    bool successful_Login = serviceTool.AdminLogin();


                    if (successful_Login)
                    {
                        serviceTool.login_Successful_UserOptions(); // Displays the possible options for the mechanic
                    }

                    else if (!successful_Login)
                    {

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

























