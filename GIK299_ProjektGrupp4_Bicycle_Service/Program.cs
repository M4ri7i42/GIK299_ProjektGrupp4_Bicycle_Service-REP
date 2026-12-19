using GIK299_ProjektGrupp4_Bicycle_Service;

internal class Program
{

    static void Main(string[] args)
    {

         BikeServiceClass serviceTool = new BikeServiceClass();
         //serviceTool.ReadFile(); // This is commented because I'm still experimenting with it

        bool Meny = true;
        while (Meny)
        {
            Console.WriteLine("    |~Välkommen till Lekmans Verkstad~|");
            Console.WriteLine("~------------------------------------------~");
            Console.WriteLine("|~Tryck enter för att fortsätta till menyn~|");
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("* ───────────────< ─*─ # [MENY] # ─*─ >───────────── *");
            Console.WriteLine("║   ~ [1] Tryck 1 för att logga in som Admin ~       ║");
            Console.WriteLine("║   ~ [2] Tryck 2 för att Se servicealternativ ~     ║");                 
            Console.WriteLine("* ────────────────< # ───<***>─── # >─────────────── *");
           
            Console.WriteLine();
            Console.Write("Skriv här: ");

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Clear();

                    serviceTool.AdminLogin();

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
            }


        }
    }
    }

























