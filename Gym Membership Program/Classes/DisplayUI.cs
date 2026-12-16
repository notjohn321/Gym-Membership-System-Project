using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    public class DisplayUI
    {
        /*          DisplayHeading()
         *  Takes a heading as a parameter and displays it.
         *  Made this a seperate function to prevent inconsistencies and reduce code.
        */
        /*      TEST PLAN (see Unit Tests/DisplayUIUnitTests.cs for further evidence)
         *   Type   |    Input    |                   Expected                   |                      Output                       |                   Result                   |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "Test"      | "TEST" in-between two rows of "=" chars      | "TEST" as expected                                | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "test"      | "TEST" in-between two rows of "=" chars      | "TEST" as expected                                | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "test Test" | "TEST TEST" in-between two rows of "=" chars | "TEST TEST" as expected                           | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | ""          | "" in-between two rows of "=" chars          | "" as expected                                    | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | " "         | " " in-between two rows of "=" chars         | " " as expected                                   | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | null        | "" in-between two rows of "=" chars          | System Null Exception crash due to .ToUpper() use | UNSUCCESSFUL                               |
         *          |             |                                              |                                                   | I added a null check to replace the string |
         *          |             |                                              |                                                   | with an empty string instead               |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | null        | "" in-between two rows of "=" chars          | "" as expected                                    | SUCCESS                                    |
         *          |             |                                              |                                                   |                                            |
         *-------------------------------------------------------------------------------------------------------------------------------------------------------------------------   
        */

        public void DisplayHeading(string _heading)
        {
            //Null check to prevent crashes.
            if(_heading == null)
            {
                _heading = "";
            }

            Console.WriteLine("==========================================");
            Console.WriteLine($"          {_heading.ToUpper()}");
            Console.WriteLine("==========================================");
        }

        /*          DisplayReturnToMenu()
         *  Displays the return to menu message. This keeps code consistent and prevents rewriting the same code repeatedly.
         *  Allows the user to see the UI before then requiring an 'input' to continue
        */
        public void DisplayReturnToMenu()
        {
            Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
            Console.ReadLine();
            Console.Clear();
        }

        /*          DisplayMemberships()
         *  Finds all the available membership plans and displays their information accordingly.
        */
        public void DisplayMemberships()
        {
            //Retrieve all the memberships that are available.
            Dictionary<string, MembershipPlan> membershipPlans = MembershipPlan.getMembershipPlans();

            //Go through each membership and display relevant information.
            foreach(KeyValuePair<string, MembershipPlan> membershipPlan in membershipPlans)
            {
                //Variables for each membership's information
                string membershipType = membershipPlan.Value.Type;
                decimal membershipCost = membershipPlan.Value.Cost;
                int freeFitnessClasses = membershipPlan.Value.FreeFitnessClassAmountPerMonth;

                //Convert membershipType to have first character uppercase for display purposes
                membershipType = FirstCharToUpper(membershipType);

                //Display membership information.
                Console.WriteLine(membershipType);

                //Check if student discount is applied.
                if(membershipType.ToUpper() == "STUDENT")
                {
                    Console.WriteLine("Monthly Fee Before Discount: \u00A320");
                    Console.WriteLine("Student Discount: 10% \n");
                    continue;
                }

                //Check to see if fitness classes should be displayed.
                if(freeFitnessClasses > 0)
                {
                    Console.WriteLine($"Monthly Fee: \u00A3{membershipCost}");
                    Console.WriteLine($"Free Fitness Class: {freeFitnessClasses} per month \n");
                }
                else
                {
                    Console.WriteLine($"Monthly Fee: \u00A3{membershipCost}\n");
                }
            }
        }

        /*          FirstCharToUpper()
         * Takes an input string and converts it to an array of characters.
         * Sets the first index (letter) to be capitalized.
         * Returns the input string in the new format.
        */
        /*      TEST PLAN (see Unit Tests/DisplayUIUnitTests.cs for further evidence)
         * 
         * 
         * 
         * 
        */
        public string FirstCharToUpper(string _inputString)
        {
            _inputString = _inputString.ToLower();

            char[] inputToCharArray = _inputString.ToCharArray();

            inputToCharArray[0] = char.ToUpper(inputToCharArray[0]);

            return new string(inputToCharArray);

        }
    }
}
