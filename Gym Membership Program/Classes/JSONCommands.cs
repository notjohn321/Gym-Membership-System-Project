using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    //This class contains functions used to store/retrieve GymMember.cs objects within the GymMembersFile.json file.
    public class JSONCommands
    {
        /*       SerializeGymMemberAccounts()
         *  Uses a foreach loop to serialize each of the provided GymMember objects
         *  Stores them in a string called JSONFile with additional variables to assist in formatting
         *  GymMembersFile.json then gets the JSONFile string written into it.
        */
        /*       TEST PLAN
         *Type                                         Input                                                                                                       Expected                                                                                                           Output                                                                                                                                            Result        
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Valid     | List<GymMember> { new GymMember("M0001", "Nat", "Lub", "lubis@email.com", 22, new GymMembership("STUDENT")),    |  GymMembersFile.json containing the three accounts successfully | [                                                                                                                                                                                                                 |           SUCCESS
         *          |                   new GymMember("M0002", "Nat2", "Lub2", "lubis2@email.com", 23, new GymMembership("STANDARD")),|  serialized and saved in the bin file.                          | {"MemberID":"M0001","FirstName":"Nat","Surname":"Lub","EmailAddress":"lubis@email.com","Age":22,"GymMembership":{"MembershipType":"STUDENT","MembershipCost":18,"FreeFitnessClassAmountPerMonth":0}},             |
         *          |                   new GymMember("M0003", "Nat3", "Lub3", "lubis3@email.com", 24, new GymMembership("PREMIUM")) }|                                                                 | {"MemberID":"M0002","FirstName":"Nat2","Surname":"Lub2","EmailAddress":"lubis2@email.com","Age":23,"GymMembership":{"MembershipType":"STANDARD","MembershipCost":30,"FreeFitnessClassAmountPerMonth":0}},         |
         *          |                                                                                                                |                                                                  | {"MemberID":"M0003","FirstName":"Nat3","Surname":"Lub3","EmailAddress":"lubis3@email.com","Age":24,"GymMembership":{"MembershipType":"PREMIUM","MembershipCost":45,"FreeFitnessClassAmountPerMonth":1}}           |                      
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Boundary  | List<GymMember> { }                                                                                            |  GymMembersFile.json contains no accounts serialized and saved.  | [                                                                                                                                                                                                                 |           SUCCESS
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |                               
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Boundary  | List<GymMember> { new GymMember("M0001", "Nat", "Lub", "lubis@email.com", 22, new GymMembership("STUDENT")) }  |  GymMembersFile.json should contain 1 account with no trailing   | [                                                                                                                                                                                                                 |           SUCCESS
         *          |                                                                                                                |  comma.                                                          | {"MemberID":"M0001","FirstName":"Nat","Surname":"Lub","EmailAddress":"lubis@email.com","Age":22,"GymMembership":{"MembershipType":"STUDENT","MembershipCost":18,"FreeFitnessClassAmountPerMonth":0}}              |
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |                       
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Boundary  | List<GymMember> { new GymMember("M0001", "Nat", "Lub", "lubis@email.com", 22, new GymMembership("STUDENT")),    |  GymMembersFile.json should contain 1 account with no trailing  | [                                                                                                                                                                                                                 |           SUCCESS
         *          |                   new GymMember("M0002", "Nat2", "Lub2", "lubis2@email.com", 23, new GymMembership("STANDARD"))}|  comma.                                                         | {"MemberID":"M0003","FirstName":"Nat3","Surname":"Lub3","EmailAddress":"lubis3@email.com","Age":24,"GymMembership":{"MembershipType":"PREMIUM","MembershipCost":45,"FreeFitnessClassAmountPerMonth":1}}           |
         *          | Followed By                                                                                                    |   This account should be M0003 overwriting the other accounts.   | ]                                                                                                                                                                                                                 |                       
         *          | List<GymMember> { new GymMember("M0003", "Nat3", "Lub3", "lubis3@email.com", 24, new GymMembership("PREMIUM") }|                                                                  |                                                                                                                                                                                                                   |
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Invalid   | List<GymMember> { null }                                                                                       |  GymMembersFile.json contains no accounts serialized and saved.  | [                                                                                                                                                                                                                 |         UNSUCCESSFUL
         *          |                                                                                                                |                                                                  | null                                                                                                                                                                                                              | I've added a null check now to
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |  prevent this from happening.
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------       
         *Invalid   | List<GymMember> { null }                                                                                       |  GymMembersFile.json contains no accounts serialized and saved.  | [                                                                                                                                                                                                                 |           SUCCESS                                                                                                                                                                                                              |
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Invalid   | List<GymMember> {new GymMember("M0001", "Nat", "Lub", "lubis@email.com", 22, new GymMembership("STUDENT")),    |  GymMembersFile.json contains two accounts serialized with no    | [                                                                                                                                                                                                                 |           SUCCESS
         *          |                  null,                                                                                         |  trailing commas anywhere.                                       | {"MemberID":"M0001","FirstName":"Nat","Surname":"Lub","EmailAddress":"lubis@email.com","Age":22,"GymMembership":{"MembershipType":"STUDENT","MembershipCost":18,"FreeFitnessClassAmountPerMonth":0}},             |
         *          |                  new GymMember("M0002", "Nat2", "Lub2", "lubis2@email.com", 23, new GymMembership("STANDARD")} |                                                                  | {"MemberID":"M0002","FirstName":"Nat2","Surname":"Lub2","EmailAddress":"lubis2@email.com","Age":23,"GymMembership":{"MembershipType":"STANDARD","MembershipCost":30,"FreeFitnessClassAmountPerMonth":0}}          |                                                                                                                                                                                                       |           SUCCESS                                                                                                                                                                                                              |
         *          |                                                                                                                |                                                                  | ]                                                                                                                                                                                                                 |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         *Invalid   | null                                                                                                           |  The function does not get carried out.                          | System.NullReferenceException: 'Object reference not set to an instance of an object.' When setting variable 'last' as _gymMemberList.Count is null.                                                              |         UNSUCCESSFUL
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   | I've added a null check at the
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |   start to prevent crashing.
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------       
         *Invalid   | null                                                                                                           |  The function does not get carried out.                          | "_gymMemberList is Null and function SerializeGymMemberAccounts cannot be carried out correctly."                                                                                                                 |           SUCCESS
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   | Correct error message shows up
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |       without a crash.
         *          |                                                                                                                |                                                                  |                                                                                                                                                                                                                   |
         *-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------              
        */
        public void SerializeGymMemberAccounts(List<GymMember> _gymMemberList)
        {
            //Null Check.
            if(_gymMemberList == null)
            {
                Console.WriteLine("_gymMemberList is Null and function SerializeGymMemberAccounts cannot be carried out correctly.");
                return;
            }

            //Variables.
            string accountFile = "GymMembersFile.json";
            string JSONFile = "[ \n";

            int index = 0;
            int last = _gymMemberList.Count - 1;

            //Serializing accounts.
            foreach(var _account in _gymMemberList)
            {
                //Ensure that the account exists.
                if(_account == null)
                {
                    //Done to prevent issues if a null account exists in the middle of a list.
                    last--;
                    continue;
                }

                //Append the serialized account string to the JSON string.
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

            //Close off the JSON string.
            JSONFile += "]";

            File.WriteAllText(accountFile, JSONFile);
        }

        /*       DeSerializeGymMemberAccounts()
         * Uses premade JsonSerializer library functions to convert 
         * GymMembersFile.json into a list of GymMember class instances.
        */
        /*          TEST PLAN (Please See  Tests/JSONCommandsUnitTests.cs for additional evidence)
         *    Type                                           Input                                                                                 Expected                                                              Output                                                                 Result
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | GymMembersFile.json exists on the disk with three accounts serialized                                  | A list with three GymMember objects which match | A list with three correct GymMember objects                                                   |                SUCCESS 
         *          |                                                                                                        |                                                 |                                                                                               |                        
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | GymMembersFile.json exists on the disk with one account serialized                                     | A list with one GymMember object which matches  | A list with one correct GymMember object                                                      |                SUCCESS
         *          |                                                                                                        |                                                 |                                                                                               |
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | GymMembersFile.json exists on the disk with no accounts serialized                                     | An empty list                                   | An empty list                                                                                 |                SUCCESS 
         *          |                                                                                                        |                                                 |                                                                                               |
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | GymMembersFile.json does not exist on the disk                                                         | An empty list                                   | An empty list                                                                                 |                SUCCESS
         *          |                                                                                                        |                                                 |                                                                                               |                        
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | GymMembersFile.json exists on the disk with a 'null' object serialized between two serialized accounts | Only the two serialized accounts                | All three items deserialized including a 'null' value                                         |              UNSUCCESSFUL
         *          |                                                                                                        |                                                 |                                                                                               |  I've added a RemoveAll() to the list
         *          |                                                                                                        |                                                 |                                                                                               |       to catch any null entries
         *          |                                                                                                        |                                                 |                                                                                               |
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | GymMembersFile.json exists on the disk with a 'null' object serialized between two serialized accounts | Only the two serialized accounts                | Only the two items deserialized                                                               |                SUCCESS
         *          |                                                                                                        |                                                 |                                                                                               |                
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | GymMembersFile.json exists without proper JSON formatting: "["                                         | An empty list with an error message             | Crash due to an error deserializing, "expected a closing token ']' but did not encounter one" |              UNSUCCESSFUL
         *          |                                                                                                        |                                                 |                                                                                               |       I've introduced a try-catch
         *          |                                                                                                        |                                                 |                                                                                               |    to prevent crashes and to display
         *          |                                                                                                        |                                                 |                                                                                               |            an error message
         *          |                                                                                                        |                                                 |                                                                                               |
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | GymMembersFile.json exists without proper JSON formatting                                              | An empty list with an error message             | An empty list with the appropriate error message                                              |                SUCCESS 
         *          |                                                                                                        |                                                 |                                                                                               |
         *--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public List<GymMember>? DeSerializeGymMemberAccounts()
        {
            //Variables
            string accountFile = "GymMembersFile.json";
            string JSONString = "";

            List<GymMember>? List = new List<GymMember>();

            //If the file does not exist, return an empty list.
            if(!File.Exists(accountFile))
            {
                return new List<GymMember> { };
            }

            JSONString = File.ReadAllText(accountFile);

            try
            {
                List = JsonSerializer.Deserialize<List<GymMember>>(JSONString);
            }
            catch(Exception e)
            {
                Console.WriteLine("ERROR: " + e.Message);
                return new List<GymMember>();
            }

            //Clear null values
            List!.RemoveAll(e => e == null);

            return List;
        }

        /*                  FindMember()
        * Takes a member ID as an input and returns a GymMember object that has the same MemberID
        * Additionally returns the index that it is found at within GymMembersFile.json
        * 
        *      TEST PLAN (see Unit Tests/JSONCommandsUnitTests.cs for further evidence)
        *      
        *|  Type   |               Input               |            Expected             |             Output              | Result  |
        *|---------|-----------------------------------|---------------------------------|---------------------------------|---------|
        *| Valid   | GymMember account with ID "M0001" | Correct GymMember account & "0" | Correct GymMember account & "0" | SUCCESS |
        *| -       | "M0001"                           |                                 |                                 |         |
        *|---------|-----------------------------------|---------------------------------|---------------------------------|---------|
        *| Border  | No GymMember account              | new Tuple<null, "-1">           | Tuple<null, "-1">               | SUCCESS |
        *| -       | "M0001"                           |                                 |                                 |         |
        *|---------|-----------------------------------|---------------------------------|---------------------------------|---------|
        *| Invalid | No GymMember account              | new Tuple<null, "-1">           | Tuple<null, "-1">               | SUCCESS |
        *| -       | null                              |                                 |                                 |         |
        *|---------|-----------------------------------|---------------------------------|---------------------------------|---------|
        */
        public Tuple<GymMember, int> FindMember(string _memberIDInput)
        {
            //Variables.
            int selectedMemberIndex = -1;

            GymMember? selectedMember = null;

            List<GymMember>? gymMembers = DeSerializeGymMemberAccounts();

            //Find the selected member's index.
            selectedMemberIndex = gymMembers!.FindIndex(e => e.getMemberID() == _memberIDInput);

            if (selectedMemberIndex >= 0)
            {
                selectedMember = gymMembers[selectedMemberIndex];
            }

            return new Tuple<GymMember, int>(selectedMember, selectedMemberIndex);
        }
    }
}
