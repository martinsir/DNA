using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace DNA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, DNA!");

            string firstDNA = "GAGCCTACTAACGGGAT";
            string secoundDNA = "CATCGTAATGACGGCCT";
            Console.WriteLine($"The DNA that will be compared.\n{firstDNA}\n{secoundDNA}");
            Console.WriteLine($"The hamming-distance between the two DNA is: {HammingDistance(firstDNA, secoundDNA)}");

        }//END MAIN

        public static int HammingDistance(string firstDNA, string secoundDNA)
        {

            int distance = 0;
            //handled different lengths
            int shortestString = Math.Min(firstDNA.Length, secoundDNA.Length);
            int longestString = Math.Max(firstDNA.Length, secoundDNA.Length);
            //Absolute value = distance from zero. It removes the minus sign if there is one.
            distance += Math.Abs(firstDNA.Length - secoundDNA.Length);

            //compare safely- no exception when starting with shortest string
            for (int i = 0; i < shortestString; i++)
            {
                //increment on mismatch
                if (firstDNA[i] != secoundDNA[i])
                {
                    distance++;
                }


            }
            return distance;
        }
    }
}
