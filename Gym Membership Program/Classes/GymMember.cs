using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Gym_Membership_Program.Classes
{
    //This class stores all the information about a member of the gym.
    public class GymMember
    {
        //Attributes
        [JsonInclude] private string MemberID { get; set; }
        [JsonInclude] private string FirstName { get; set; }
        [JsonInclude] private string Surname { get; set; }
        [JsonInclude] private string EmailAddress { get; set; }
        [JsonInclude] private int Age { get; set; }
        [JsonInclude] private GymMembership GymMembership { get; set; }

        //This constructor without parameters is required for deserialization.
        public GymMember() { }
        //Constructor
        public GymMember(string _MemberID, string _FirstName, string _Surname, string _EmailAddress, int _Age, GymMembership _GymMembership)
        {
            //Pass the provided data into the classes attributes
            MemberID = _MemberID;
            FirstName = _FirstName;
            Surname = _Surname;
            EmailAddress = _EmailAddress;
            Age = _Age;
            GymMembership = _GymMembership;
        }

        //Methods
        /*          Equals()
         * Compares the attributes of a provided GymMember object to see if they are equal.
        */
        public bool Equals(GymMember? _GivenGymMember)
        {
            if(_GivenGymMember == null)
            {
                return false;
            }

            GymMembership _GivenGymMembership = _GivenGymMember.getGymMembership();

            return (MemberID      == _GivenGymMember.getMemberID()        &&
                    FirstName     == _GivenGymMember.getMemberFirstName() &&
                    Surname       == _GivenGymMember.getMemberSurname()   &&
                    EmailAddress  == _GivenGymMember.getMemberEmail()     &&
                    Age           == _GivenGymMember.getMemberAge()       &&

                    GymMembership.getMembershipType() == _GivenGymMembership.getMembershipType() &&
                    GymMembership.getMembershipCost() == _GivenGymMembership.getMembershipCost() &&
                    GymMembership.getFreeFitnessClassAmountPerMonth() == _GivenGymMembership.getFreeFitnessClassAmountPerMonth());
            
        }

        //Setters
        public void setGymMembership(GymMembership _GymMembership)
        {
            GymMembership = _GymMembership;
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

        public GymMembership getGymMembership()
        {
            return GymMembership;
        }
    }
}
