using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_ProjektGrupp4_Bicycle_Service
{
    internal class BikeServiceClass
    {


        public BikeServiceClass ()
        {



        }



        public void PathSelection() // Currently not in use at all (Might delete)
        {
            Console.WriteLine("Press respective number[] to pick a file path");
        }


        public void ReadFile ()
        {
            //Console.WriteLine("Press respective number[] to pick what file to read");
            //Console.WriteLine("[1] Services, Price & Time");


            string pathToPDF = @"C:\\Users\\mar14\\OneDrive - Högskolan Dalarna\\Högskolan dalarna Year 1\\OOP C_SHARP\\GIK299_ProjektGrupp4_Bicycle_Service\\Extra files (Assignments instructions + pdf for prices)\\VerkstadsLager.csv";


            string[] read_pathToPDF = File.ReadAllLines(pathToPDF); // Reads all lines



            for (int i = 1; i < read_pathToPDF.Length; i++) // For every line...
            {
                string[] splitLines = read_pathToPDF[i].Split(';'); // Splits all lines so that each column can be grabbed individually

                Console.WriteLine($"[{i}]");
                Console.WriteLine($"Service: {splitLines[1]}");
                Console.WriteLine($"Price: {splitLines[4]} kr");
                Console.WriteLine($"Time: {splitLines[5]} min");

                Console.WriteLine();
            }



            
        }
            





        





    }
}
