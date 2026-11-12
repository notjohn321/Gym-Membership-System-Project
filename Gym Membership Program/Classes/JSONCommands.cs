using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    //This class contains functions used to store/retrieve GymMember.cs objects within the GymMembersFile.json file.
    internal class JSONCommands
    {
        /*       SerializeGymMemberAccounts()
         *  Uses a foreach loop to serialize each of the provided GymMember objects
         *  Stores them in a string called JSONFile with additional variables to assist in formatting
         *  GymMembersFile.json then gets the JSONFile string written into it.
        */
        public void SerializeGymMemberAccounts(List<GymMember> _gymMemberList)
        {
            //Variables
            string accountFile = "GymMembersFile.json";
            string JSONFile = "[ \n";

            int index = 0;
            int last = _gymMemberList.Count - 1;

            foreach(var _account in _gymMemberList)
            {
                //Append the serialized account string to the JSON string
                JSONFile += JsonSerializer.Serialize(_account);

                //Used to help formatting via use of commas.
                if(index != last)
                {
                    JSONFile += ", \n";
                }
                else
                {
                    JSONFile += "\n";
                }

                index++;
            }

            //Close off the JSON string
            JSONFile += "]";

            File.WriteAllText(accountFile, JSONFile);
        }

        /*       DeSerializeGymMemberAccounts()
         * Uses premade JsonSerializer library functions to convert 
         * GymMembersFile.json into a list of GymMember class instances.
        */
        public List<GymMember>? DeSerializeGymMemberAccounts()
        {
            //Variables
            string accountFile = "GymMembersFile.json";
            string JSONString = "";

            JSONString = File.ReadAllText(accountFile);

            var List = JsonSerializer.Deserialize<List<GymMember>>(JSONString);

            return List;
        }
    }
}
