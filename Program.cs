/// <summary>
/// Desc: If you want to compare 1t of a finished good's current sell value compared to its raw resource requirements.
/// Name: Ganymede Mayrose
/// Date: 27-10-2025
/// </summary>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WRSResourcesCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChemicalPlant();
        }

        static void ChemicalPlant()
        {
            string firstPartOfMessage = "Please enter price of";
            string perTon = "per ton";
            string perMegawattHour = "per megawatt hour";
            string perCubicMeter = "per cubic meter";
            string[] namesOfResources = { "gravel", "wood", "crops", "oil", "chemicals", "electricity", "water" };
            double[] smallAmountsOfThings = { 0.72, 0.84, 0.78, 1.20, 0.81, 25.00, 1.20 };
            double[] largeAmountsOfThings = { 8.40, 9.80, 9.10, 14.00, 9.4, 197.00, 119.00 };
            double[] marketPrices = new double[7];
            double[] pricePerOutputs = new double[7];
            double rawResources;
            // get the size of the factory, small or large
            Console.WriteLine("Welcome to the Chemical Factory!");
            string factoryType = Prompt("Select small or large factory: "); 
            factoryType = factoryType.Substring(0, 3).ToUpper();
            // now we must get the numbers
            for (int i = 0; i < marketPrices.Length; i++)
            {
                if (i <= 4) marketPrices[i] = PromptDouble($"{firstPartOfMessage} {namesOfResources[i]} {perTon}: ");
                if (i == 5) marketPrices[i] = PromptDouble($"{firstPartOfMessage} {namesOfResources[i]} {perMegawattHour}: ");
                if (i == 6) marketPrices[i] = PromptDouble($"{firstPartOfMessage} {namesOfResources[i]} {perCubicMeter}: ");
            }
            // the value assigner
            for (int i = 0; i < pricePerOutputs.Length; i++)
            {
                if (factoryType == "SMA") pricePerOutputs[i] = marketPrices[i] * smallAmountsOfThings[i];
                if (factoryType == "LAR") pricePerOutputs[i] = marketPrices[i] * largeAmountsOfThings[i];
            }
            // give the outputs now please
            for (int i = 0; i < pricePerOutputs.Length; i++)
            {
                Console.WriteLine($"Value of {namesOfResources[i]}: {pricePerOutputs[i]}r");
            }
            rawResources = pricePerOutputs[0] + pricePerOutputs[1] + pricePerOutputs[2] + pricePerOutputs[3] + pricePerOutputs[5] + pricePerOutputs[6];
            Console.WriteLine($"To reiterate, the price of chemicals is {pricePerOutputs[4]}r. The price of the raw resources is {rawResources}r.\n" +
                $"This gives you a profit of {pricePerOutputs[4] - rawResources}r.");
        }
        /// <summary>
        /// Grabs user input for a double. 
        /// </summary>
        /// <param name="message"></param>
        /// <returns>Input, corrected to make sure it's an actual number</returns>
        static double PromptDouble(string message)
        {
            double bubble = 0; // this is what the user's gonna put in
            bool validInput = false; // if we should end the loop
            // We're gonna look at the input first
            do
            {
                Console.Write(message);
                if (!double.TryParse(Console.ReadLine(), out bubble))
                {
                    Console.WriteLine("Error: number not entered.");
                    validInput = false;
                }
                else validInput = true;

            }
            while (validInput == false);

            return bubble;
        }

        static string Prompt(string message)
        {
            string bring; // user input
            bool validInput = false; // end loop? false if no
            do
            {
                Console.Write(message);
                bring = Console.ReadLine();
                if (bring == null || bring == "" || bring == " ")
                {
                    Console.WriteLine("Error. No input.");
                    validInput = false;
                }
                else validInput = true;
            }
            while (validInput == false);
            return bring;
        }
    }
}
