using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fraudulent_order_challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Complete a challenge activity for nested iteration and selection statements
            Fraudulent order challenge
            Earlier in this module, you set out to write code that would store Order IDs 
            belonging to potentially fraudulent orders. Your goal is to find fraudulent orders 
            as early as possible and flag them for deeper analysis.
            */

            string[] fraudulentOrderIDs = { "B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179" };

            foreach (string fraudulentOrderId in fraudulentOrderIDs)
            {
                if (fraudulentOrderId.StartsWith("B"))
                {
                    Console.WriteLine($"Order {fraudulentOrderId} is fraudulent");
                }
            }
        }
    }
}
