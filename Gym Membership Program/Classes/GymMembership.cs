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
    internal record MembershipPlan(string Type, decimal Cost, int FreeFitnessClassAmountPerMonth = 0);

    //This class stores information about the various Gym Memberships.
    public class GymMembership
    {
        //Attributes
        private static readonly Dictionary<string, MembershipPlan> MembershipPlans = new(StringComparer.OrdinalIgnoreCase)
        {
            ["STANDARD"] = new("STANDARD", 30m),
            ["PREMIUM"] = new("PREMIUM", 45m, 1),
            ["STUDENT"] = new("STUDENT", 18m)
        };
        [JsonInclude] private string MembershipType { get; set; }
        [JsonInclude] private decimal MembershipCost { get; set; }
        [JsonInclude] private int FreeFitnessClassAmountPerMonth { get; set; } = 0;

        //Constructors

        //This constructor without parameters is required for deserialization.
        public GymMembership() { }

        public GymMembership(string _MembershipType)
        {
            setMembershipType(_MembershipType);
        }

        //Setters
        public void setMembershipType(string _MembershipType)
        {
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
    }
}
