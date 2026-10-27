using Gym_Membership_Program.Classes;

internal class Program
{
    /*
     * NO AI WAS USED FOR THIS PROJECT
     * AITS : 1
     * NO AI WAS USED FOR THIS PROJECT 
    */

    /*         Main()
     * Start of program flow
     * Shows user menu and allows for input
    */
    private static void Main(string[] args)
    {
        //Variables
        int userInput = -1;

        do
        {
            //Display Menu
            Console.WriteLine("========================================");
            Console.WriteLine("         GYM MEMBERSHIP SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Create Member");
            Console.WriteLine("2. List Members");
            Console.WriteLine("3. Search for Member");
            Console.WriteLine("4. Update Member");
            Console.WriteLine("5. Remove Member");
            Console.WriteLine("6. Membership Summary");
            Console.WriteLine("7. Membership Details");
            Console.WriteLine("0. Exit");
            Console.WriteLine("Please select an option:");

            //Using try catch in case the user tries to input a value that isnt an integer.
            try
            {
                userInput = int.Parse(Console.ReadLine());
            }
            catch
            {
                //Clean up console and remind user what to do.
                Console.Clear();
                Console.WriteLine("Please enter a numeric value. \n");
                continue;
            }

            //Since all options require a Clear(), I added it outside of the switch to prevent repeated code.
            Console.Clear();

            switch (userInput)
            {
                case 0:
                    Console.WriteLine("Goodbye!");
                    break;
                case 1:
                    CreateMember();
                    break;
                case 2:
                    ListMembers();
                    break;
                case 3:
                    //SearchForMember();
                    break;
                case 4:
                    //UpdateMember();
                    break;
                case 5:
                    //RemoveMember();
                    break;
                case 6:
                    //MembershipSummary();
                    break;
                case 7:
                    //MembershipDetails();
                    break;
                default:
                    //Remind user on what to do.
                    Console.WriteLine("Please select a menu option. \n");
                    break;
            }

        } while (userInput != 0 || userInput < 0 || userInput > 7);
        
    }

    /*           CreateMember()
     * Asks user for the required data to create a Member.
     * Validates the provided input
     * Creates a GymMember object
     * Saves it into a JSON file called GymMembersFile.json
    */
    static void CreateMember()
    {
        //Variables
        string memberIDInput = "";
        string firstNameInput = "";
        string surnameInput = "";
        string emailInput = "";
        string membershipInput = "";

        int ageInput = -1;

        JSONCommands jsonCommands = new JSONCommands();

        //UI Setup
        Console.WriteLine("========================================");
        Console.WriteLine("             CREATE MEMBER");
        Console.WriteLine("========================================");

        Console.WriteLine("Please enter the following details. \n");

        memberIDInput = SanitizeInput(memberIDInput, "Member ID : ");

        firstNameInput = SanitizeInput(firstNameInput, "First Name : ");

        surnameInput = SanitizeInput(surnameInput, "Surname : ");

        emailInput = SanitizeInput(emailInput, "Email Address : ");

        ageInput = SanitizeInput(ageInput, "Age : ");
        
        //Checks if the user is over 18 and allowed to make an account.
        if(ageInput < 18)
        {
            Console.WriteLine("Member cannot join the gym.");
            Console.WriteLine("Member was not created.");
        }
        else
        {
            membershipInput = SelectMembership();

            //Create GymMember object
            GymMember newMember = new GymMember(memberIDInput, firstNameInput, surnameInput, emailInput, ageInput, membershipInput);

            //Populate a list of all the gym members
            List<GymMember> listOfMembers = new List<GymMember>();
            listOfMembers = jsonCommands.DeSerializeGymMemberAccount();

            //Add the new member in and then save that to the GymMembersFile.json file.
            listOfMembers.Add(newMember);
            jsonCommands.SerializeGymMemberAccounts(listOfMembers);

            //Clear Console to make room for new UI.
            Console.Clear();

            //Display which membership was selected.
            Console.WriteLine("Membership Type: {0}", FirstCharToUpper(membershipInput));
            
            //Alternative code calculating discount for Student Memberships
            if(membershipInput == "STUDENT")
            {
                Console.WriteLine("Monthly Fee Before Discount: \u00A320");
                Console.WriteLine("Student Discount: \u00A3{0}", 20f * 0.1f);
                Console.WriteLine("Monthly Membership Fee: \u00A3{0}", newMember.getMembershipCost());
            }
            else //Main code for all other memberships.
            {
                Console.WriteLine("Monthy Fee: \u00A3{0}", newMember.getMembershipCost());
            }

            Console.WriteLine("\nMember created successfully.");
        }

        //These lines allow for the user to see the error message before the screen is cleared, requiring an 'input' to continue.
        Console.WriteLine("(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();


    }

    /*      SelectMembership()
     * Displays UI showing all available memberships
     * Allows the user to input a membership
     * Returns the membership that the user selected.
    */
    static string SelectMembership()
    {
        string userInput = "";

        //Clear the console for the new UI.
        Console.Clear();

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         SELECT MEMBERSHIP TYPE");
        Console.WriteLine("========================================");

        Console.WriteLine("Standard");
        Console.WriteLine("Monthly Fee: \u00A330 \n");

        Console.WriteLine("Premium");
        Console.WriteLine("Monthly Fee: \u00A345");
        Console.WriteLine("Free Fitness Class: 1 per month \n");

        Console.WriteLine("Student");
        Console.WriteLine("Monthly Fee Before Discount: \u00A320");
        Console.WriteLine("Student Discount: 10% \n");

        //Do loop makes sure that a real option is selected.
        do
        {
            userInput = SanitizeInput(userInput, "PLease select an option: ");
            userInput = userInput.ToUpper();    //ToUpper() is used to prevent case sensitivity.

        } while(userInput != "STANDARD" && userInput != "PREMIUM" && userInput != "STUDENT");

        //Returns the membership which the user selected.
        return userInput;

    }

    /*           ListMembers()
     * Deserializes the json file GymMembersFile.json via JSONCommands class
     * Iterates through the list that gets returned and then shows the relevant data
    */
    static void ListMembers()
    {
        //Variables
        List<GymMember> gymMemberList = new List<GymMember>();
        JSONCommands jsonCommands = new JSONCommands();

        string memberFirstName;
        string memberSurname;
        string memberID;
        string memberMembership;

        decimal memberFee;


        //UI Setup
        Console.WriteLine("========================================");
        Console.WriteLine("             LIST MEMBERS");
        Console.WriteLine("======================================== \n");
        Console.WriteLine("   ID        Name               Membership     Fee \n");
        Console.WriteLine("--------------------------------------------------- \n");

        //Deserialize list of users
        gymMemberList = jsonCommands.DeSerializeGymMemberAccount();

        //Accounting for when no accounts are created yet.
        if(gymMemberList.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("No members currently registered.");
        }
        else
        {
            //Iterate through list and output the relevant information
            foreach (GymMember member in gymMemberList)
            {
                memberID = member.getMemberID();
                memberFirstName = member.getMemberFirstName();
                memberSurname = member.getMemberSurname();
                memberMembership = FirstCharToUpper(member.getMemberMembership());
                memberFee = member.getMembershipCost();

                Console.WriteLine($"  {memberID}    {memberFirstName} {memberSurname}      {memberMembership}    \u00A3{memberFee}");
            }
        }

        //Allows the user to see the listed members, requiring an 'input' to continue
        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    /*     SanitizeInput() [STRING]
     * Takes an input, makes sure its the correct type (string) 
     * Makes sure it's not null, then returns that input.
     * 
     * _consoleMessage is to remind the user what the prompt is. e.g. "First Name : "
     * could be an example of a _consoleMessage.
    */
    static string SanitizeInput(string _inputString, string _consoleMessage)
    {
        Console.Write(_consoleMessage);
        _inputString = Console.ReadLine();

        while (_inputString == "")
        {
            Console.WriteLine("Please make sure you've given an input. \n");

            Console.Write(_consoleMessage);
            _inputString = Console.ReadLine();
        }

        return _inputString;
    }

    /*     SanitizeInput() [INTEGER]
     * Takes an input, makes sure its the correct type (integer) 
     * Makes sure it's not below 0 and makes sure the program wont crash via try,catch.
     * 
     * _consoleMessage is to remind the user what the prompt is. e.g. "Age : "
     * could be an example of a _consoleMessage.
    */
    static int SanitizeInput(int _inputInt, string _consoleMessage)
    {
        do
        {
            Console.Write(_consoleMessage);

            try
            {
                _inputInt = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Please make sure your input is a number. \n");
                continue;
            }

            if(_inputInt < 0)
            {
                Console.WriteLine("Please make sure your input is greater than 0. \n");
            }
            
        } while (_inputInt < 0);

        return _inputInt;
    }

    /*          FirstCharToUpper()
     * Takes an input string and converts it to an array of characters.
     * Sets the first index (letter) to be capitalized.
     * Returns the input string in the new format.
    */
    static string FirstCharToUpper(string _inputString)
    {
        _inputString = _inputString.ToLower();

        char[] inputToCharArray = _inputString.ToCharArray();

        inputToCharArray[0] = char.ToUpper(inputToCharArray[0]);

        return new string(inputToCharArray);

    }

}