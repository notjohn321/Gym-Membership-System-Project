using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Gym_Membership_Program.Classes
{
    //This class stores all the information about a member of the gym.
    internal class GymMember
    {
        //Attributes
        [JsonInclude] private string MemberID { get; set; }
        [JsonInclude] private string FirstName { get; set; }
        [JsonInclude] private string Surname { get; set; }
        [JsonInclude] private string EmailAddress { get; set; }
        [JsonInclude] private int Age { get; set; }
        [JsonInclude] private string MembershipType { get; set; }
        [JsonInclude] private decimal MembershipCost { get; set; }
        [JsonInclude] private int FreeFitnessClassAmountPerMonth { get; set; } = 0;

        //This constructor without parameters is required for deserialization.
        public GymMember() { }
        //Constructor
        public GymMember(string _MemberID, string _FirstName, string _Surname, string _EmailAddress, int _Age, string _MembershipType)
        {
            //Pass the provided data into the classes attributes
            MemberID = _MemberID;
            FirstName = _FirstName;
            Surname = _Surname;
            EmailAddress = _EmailAddress;
            Age = _Age;

            //Manage Membership cost & Fitness Class amount.
            setMembership(_MembershipType);
        }

        //Setters

        /*      setMembership()
         * Given a membership type, uses a switch case to set the membership cost and free fitness class amount per month.
        */
        public void setMembership(string _MembershipType)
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
                    Console.WriteLine("MEMBERSHIP TYPE NOT RECOGNIZED IN GymMember setMembership FUNCTION.");
                    break;
            }
        }

        //Getters
        public string getMemberID()
        {
            return MemberID;
        }

        public string getMemberFirstName()
        {
            return FirstName;
        }

        public string getMemberSurname()
        {
            return Surname;
        }

        public string getMemberEmail()
        {
            return EmailAddress;
        }

        public int getMemberAge()
        {
            return Age;
        }

        public string getMemberMembership()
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
