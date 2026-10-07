using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Membership_Program
{
    internal class GymMember
    {
        //Attributes
        private string MemberID;
        private string FirstName;
        private string Surname;
        private string EmailAddress;
        private int Age;

        //Constructor
        public GymMember(string _MemberID, string _FirstName, string _Surname, string _EmailAddress, int _Age)
        {
            //Pass the provided data into the classes attributes
            MemberID = _MemberID;
            FirstName = _FirstName;
            Surname = _Surname;
            EmailAddress = _EmailAddress;
            Age = _Age; 
        }
    }
}
