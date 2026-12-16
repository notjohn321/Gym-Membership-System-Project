using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    //This record stores membership info in one class.
    public record MembershipPlan(string Type, decimal Cost, int FreeFitnessClassAmountPerMonth = 0)
    {
        //Attributes
        private static readonly Dictionary<string, MembershipPlan> MembershipPlans = new(StringComparer.OrdinalIgnoreCase)
        {
            ["STANDARD"] = new("STANDARD", 30m),
            ["PREMIUM"] = new("PREMIUM", 45m, 1),
            ["STUDENT"] = new("STUDENT", 18m)
        };

        //Getters
        public static Dictionary<string, MembershipPlan> getMembershipPlans()
        {
            return MembershipPlans;
        }
    }

    //This class stores information about the various Gym Memberships.
    public class GymMembership
    {
        //Attributes
        private static readonly Dictionary<string, MembershipPlan> MembershipPlans = MembershipPlan.getMembershipPlans();
        [JsonInclude] private string MembershipType { get; set; }
        [JsonInclude] private decimal MembershipCost { get; set; }
        [JsonInclude] private int FreeFitnessClassAmountPerMonth { get; set; } = 0;

        //Constructors

        //This constructor without parameters is required for deserialization.
        public GymMembership() { }

        //The testing for this constructor is covered by the unit tests for setMembershipType() in Unit Tests/GymMembershipUnitTests.cs
        public GymMembership(string _MembershipType)
        {
            setMembershipType(_MembershipType);
        }

        //Setters

        /*      SetMembershipType()
         * Takes in a string input and attempts to match
         * to an existing MembershipPlan, then updates the values
         * of the attributes accordingly.
        */
        /*          TEST PLAN (Please See Unit Tests/GymMembershipUnitTests.cs for additional evidence)
         *
         *    Type   |              Input              |              Expected              |                                             Output                                              |                                 Result                                 |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Valid    | "STANDARD"                      | MembershipType = "STANDARD"        | MembershipType = "STANDARD"                                                                     |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 30m               | MembershipCost = 30m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Valid    | "PREMIUM"                       | MembershipType = "PREMIUM"         | MembershipType = "PREMIUM"                                                                      |                                 SUCCESS                                |
         *           |                                 | MembershipCost = 45m               | MembershipCost = 45m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 1 | FreeFitnessClassAmountPerMonth = 1                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Valid    | "STUDENT"                       | MembershipType = "STUDENT"         | MembershipType = "STUDENT"                                                                      |                                 SUCCESS                                |
         *           |                                 | MembershipCost = 18m               | MembershipCost = 18m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Boundary | "PREMIUM" Followed By "STUDENT" | MembershipType = "STUDENT"         | MembershipType = "STUDENT"                                                                      |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 18m               | MembershipCost = 18m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Boundary | "standard"                      | MembershipType = "STANDARD"        | MembershipType = "STANDARD"                                                                     |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 30m               | MembershipCost = 30m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Boundary | "premium"                       | MembershipType = "PREMIUM"         | MembershipType = "PREMIUM"                                                                      |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 45m               | MembershipCost = 45m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 1 | FreeFitnessClassAmountPerMonth = 1                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Boundary | "student"                       | MembershipType = "STUDENT          | MembershipType = "STUDENT"                                                                      |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 18m               | MembershipCost = 18m                                                                            |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Invalid  | ""                              | MembershipType = "ERROR"           | MembershipType = "ERROR"                                                                        |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 0m                | MembershipCost = 0m                                                                             |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         *           |                                 | Alongside a suitable error message |                                                                                                 |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Invalid  | null                            | MembershipType = "ERROR"           | Crash due to null error "System.ArgumentNullException: Value cannot be null. (Parameter 'key')" |                              UNSUCCESSFUL                              |
         *           |                                 | MembershipCost = 0m                |                                                                                                 | I added a null check that updates null inputs to "" to prevent crashes |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 |                                                                                                 |                                                                        |
         *           |                                 | Alongside a suitable error message |                                                                                                 |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Invalid  | null                            | MembershipType = "ERROR"           | MembershipType = "ERROR"                                                                        |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 0m                | MembershipCost = 0m                                                                             |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         *           |                                 | Alongside a suitable error message |                                                                                                 |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Invalid  | "value"                         | MembershipType = "ERROR"           | MembershipType = "ERROR"                                                                        |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 0m                | MembershipCost = 0m                                                                             |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         *           |                                 | Alongside a suitable error message |                                                                                                 |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *  Invalid  | "student "                      | MembershipType = "ERROR"           | MembershipType = "ERROR"                                                                        |                                SUCCESS                                 |
         *           |                                 | MembershipCost = 0m                | MembershipCost = 0m                                                                             |                                                                        |
         *           |                                 | FreeFitnessClassAmountPerMonth = 0 | FreeFitnessClassAmountPerMonth = 0                                                              |                                                                        |
         *           |                                 | Alongside a suitable error message |                                                                                                 |                                                                        |
         * -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *          
        */
        public void setMembershipType(string _MembershipType)
        {
            //Checks for null input, if so, change to "" to prevent crashes.
            if(_MembershipType == null)
            {
                _MembershipType = "";
            }

            //Attempts to get a membership plan from the dictionary and output the information into 'plan'.
            if (MembershipPlans.TryGetValue(_MembershipType, out var plan))
            {
                //Define all the relevant attributes.
                MembershipType = plan.Type;
                MembershipCost = plan.Cost;
                FreeFitnessClassAmountPerMonth = plan.FreeFitnessClassAmountPerMonth;
            }
            else
            {
                //Error code.
                MembershipType = "ERROR";
                MembershipCost = 0m;
                FreeFitnessClassAmountPerMonth = 0;
                Console.WriteLine("MEMBERSHIP TYPE NOT RECOGNIZED IN GymMembership SetMembershipType FUNCTION.");
            }

        }

        //Getters
        public string getMembershipType()
        {
            return MembershipType;
        }

        public decimal getMembershipCost()
        {
            return MembershipCost;
        }

        public int getFreeFitnessClassAmountPerMonth()
        {
            return FreeFitnessClassAmountPerMonth;
        }

        public Dictionary<string, MembershipPlan> getMembershipPlans()
        {
            return MembershipPlans;
        }
    }
}
