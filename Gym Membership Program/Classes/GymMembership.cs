using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    //This class stores information about the various Gym Memberships.
    internal class GymMembership
    {
        //Attributes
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
            MembershipType = _MembershipType;

            switch (_MembershipType)
            {
                case "STANDARD":
                    MembershipCost = 30m;
                    break;

                case "PREMIUM":
                    MembershipCost = 45m;
                    FreeFitnessClassAmountPerMonth = 1;
                    break;

                case "STUDENT":
                    MembershipCost = 18m;
                    break;

                default:
                    MembershipType = "ERROR";
                    MembershipCost = 0m;
                    Console.WriteLine("MEMBERSHIP TYPE NOT RECOGNIZED IN GymMembership setMembershipType FUNCTION.");
                    break;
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
