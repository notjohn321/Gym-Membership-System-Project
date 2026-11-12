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

            //If the parse for input fails then...
            if(!int.TryParse(Console.ReadLine(), out userInput))
            {
                //Reset userInput value
                userInput = -1;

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
                    SearchForMember();
                    break;
                case 4:
                    UpdateMember();
                    break;
                case 5:
                    RemoveMember();
                    break;
                case 6:
                    MembershipSummary();
                    break;
                case 7:
                    MembershipDetails();
                    break;
                default:
                    //Remind user on what to do.
                    Console.WriteLine("Please select a menu option. \n");
                    break;
            }

        } while (userInput != 0 || userInput < 0 || userInput > 7);
        
    }

    #region MENU FUNCTIONS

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

        memberIDInput = SanitizeMemberIDInput(memberIDInput.ToUpper(), "Member ID : ");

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
            List<GymMember>? listOfMembers = new List<GymMember>();
            listOfMembers = jsonCommands.DeSerializeGymMemberAccounts();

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
                Console.WriteLine("Monthly Fee: \u00A3{0}", newMember.getMembershipCost());
            }

            Console.WriteLine("\nMember created successfully.");
        }

        //These lines allow for the user to see the error message before the screen is cleared, requiring an 'input' to continue.
        Console.WriteLine("(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();


    }

    /*           ListMembers()
     * Deserializes the json file GymMembersFile.json via JSONCommands class
     * Iterates through the list that gets returned and then shows the relevant data
    */
    static void ListMembers()
    {
        //Variables
        List<GymMember>? gymMemberList = new List<GymMember>();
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
        gymMemberList = jsonCommands.DeSerializeGymMemberAccounts();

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

    /*      SearchForMember()
     * Allows for an input of a mmber's ID
     * deserialize json file and try find ID
     * if doesnt exist, display appropriate message
     * if it does, display all member data
     * also display membership data including free classes and discounts
    */
    static void SearchForMember()
    {
        string? userInput = "";
        string memberID;
        string memberFirstName;
        string memberSurname;
        string memberEmail;
        string memberMembership;

        int membershipFreeFitnessClassAmountPerMonth;
        int memberAge;
        int selectedMemberIndex = -1;

        decimal membershipCost;

        JSONCommands jsonCommands = new JSONCommands();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        GymMember? selectedMember = null;

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         MEMBER DETAILS");
        Console.WriteLine("========================================");

        userInput = SanitizeInput(userInput, "Please enter a Member's ID: ").ToUpper();

        //Find member.
        selectedGymMemberAndIndex = FindMember(userInput);

        //Declare selected member and index.
        selectedMember = selectedGymMemberAndIndex.Item1;
        selectedMemberIndex = selectedGymMemberAndIndex.Item2;

        if (selectedMemberIndex < 0)
        {
            Console.WriteLine("Member does not exist.");
        }
        else
        {
            selectedMember = gymMembers[selectedMemberIndex];

            //Makes way for the new UI
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("         MEMBER DETAILS");
            Console.WriteLine("========================================\n");

            //Find all the relevant main attributes.
            memberID = selectedMember.getMemberID();
            memberFirstName = selectedMember.getMemberFirstName();
            memberSurname = selectedMember.getMemberSurname();
            memberAge = selectedMember.getMemberAge();
            memberEmail = selectedMember.getMemberEmail();

            Console.WriteLine($"Member ID: {memberID}");
            Console.WriteLine($"First Name: {memberFirstName}");
            Console.WriteLine($"Surname: {memberSurname}");
            Console.WriteLine($"Age: {memberAge}");
            Console.WriteLine($"Email Address: {memberEmail}\n");

            //Find all the relevant membership attributes.
            memberMembership = selectedMember.getMemberMembership();
            membershipCost = selectedMember.getMembershipCost();
            membershipFreeFitnessClassAmountPerMonth = selectedMember.getFreeFitnessClassAmountPerMonth();

            Console.WriteLine($"Membership Type: {FirstCharToUpper(memberMembership)}");

            //If student, show discount
            if(memberMembership == "STUDENT")
            {
                Console.WriteLine("Monthly Fee Before Discount: \u00A320");
                Console.WriteLine("Student Discount: \u00A32");
            }

            Console.WriteLine($"Monthly Membership Fee: \u00A3{membershipCost}");
            Console.WriteLine($"Free Fitness Class: {membershipFreeFitnessClassAmountPerMonth} per month");
        }

        //Allows the user to see the listed member, requiring an 'input' to continue
        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();

    }

    /*      UpdateMember()
     * Takes a user input for Member ID, finds the relevant GymMember if exists
     * Allows the user to pick a new membership for the selected GymMember
     * Updates GymMembersFile.json to have the updated GymMember details.
    */
    static void UpdateMember()
    {
        //Variables
        string? userInput = "";
        string memberMembership;

        decimal membershipCost;

        int selectedMemberIndex = -1;

        GymMember selectedMember;

        JSONCommands jsonCommands = new JSONCommands();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("             UPDATE MEMBER");
        Console.WriteLine("========================================");

        userInput = SanitizeInput(userInput, "Enter Member ID: ").ToUpper();

        //Find member.
        selectedGymMemberAndIndex = FindMember(userInput);

        //Declare selected member and index.
        selectedMember = selectedGymMemberAndIndex.Item1;
        selectedMemberIndex = selectedGymMemberAndIndex.Item2;

        if(selectedMember == null)
        {
            Console.WriteLine("Member does not exist.");
        }
        else
        {
            //Retrieve Membership Details.
            memberMembership = selectedMember.getMemberMembership();
            membershipCost = selectedMember.getMembershipCost();

            Console.WriteLine("Member Found");
            Console.WriteLine($"Current Membership: {FirstCharToUpper(memberMembership)}");
            Console.WriteLine($"Monthly Fee: \u00A3{membershipCost}\n");
            Console.WriteLine("(Please press 'Enter' to pick a new membership.)");

            Console.ReadLine();

            //Retrieve the new Membership that the user wants.
            userInput = SelectMembership();

            //Update selected member.
            selectedMember.setMembership(userInput);

            //Reintroduce selected member into list.
            gymMembers[selectedMemberIndex] = selectedMember;

            //Serialize the list and write to GymMembersFile.json
            jsonCommands.SerializeGymMemberAccounts(gymMembers);

            //Final UI.
            Console.Clear();
            Console.WriteLine($"Membership Type: {FirstCharToUpper(selectedMember.getMemberMembership())}");
            Console.WriteLine($"Monthly Fee: \u00A3{selectedMember.getMembershipCost()}");
            
        }

        //Allows the user to see the listed member, requiring an 'input' to continue
        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    /*          RemoveMember()
     * Takes in a member ID as an input
     * Finds relevant GymMember if exists
     * Removes that GymMember from the list and updates GymMembersFile.json
    */
    static void RemoveMember()
    {
        string? userInput = "";

        int selectedMemberIndex = -1;
        GymMember? selectedMember = null;

        JSONCommands jsonCommands = new JSONCommands();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         REMOVE MEMBER");
        Console.WriteLine("========================================");

        if(gymMembers.Count == 0)
        {
            Console.WriteLine("No members currently registered.");
        }
        else
        {
            userInput = SanitizeInput(userInput, "Please enter a Member's ID: ").ToUpper();

            //Find member.
            selectedGymMemberAndIndex = FindMember(userInput);

            //Declare selected member and index.
            selectedMember = selectedGymMemberAndIndex.Item1;
            selectedMemberIndex = selectedGymMemberAndIndex.Item2;

            if (selectedMemberIndex < 0)
            {
                Console.WriteLine("Member does not exist.");
            }
            else
            {
                gymMembers.RemoveAt(selectedMemberIndex);

                jsonCommands.SerializeGymMemberAccounts(gymMembers);

                Console.WriteLine("Member removed successfully.");
            }
        }

        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    /*          MembershipSummary()
     * Mathematically finds the sums of the members
     * Also finds the total monthly and annual income from memberships.
    */
    static void MembershipSummary()
    {
        //Variables.
        int totalMembers;
        int standardMembers;
        int premiumMembers;
        int studentMembers;

        decimal monthlyMembershipIncome = 0m;
        decimal annualMembershipIncome = 0m;

        JSONCommands jsonCommands = new JSONCommands();

        List<GymMember>? gymMemberList = jsonCommands.DeSerializeGymMemberAccounts();

        //Membership Counting
        totalMembers = gymMemberList.Count();
        standardMembers = gymMemberList.Count(m => m.getMemberMembership() == "STANDARD");
        premiumMembers = gymMemberList.Count(m => m.getMemberMembership() == "PREMIUM");
        studentMembers = gymMemberList.Count(m => m.getMemberMembership() == "STUDENT");

        //Membership Price Counting
        monthlyMembershipIncome = (standardMembers*30m) + (premiumMembers * 45m) + (studentMembers * 18m);
        annualMembershipIncome = monthlyMembershipIncome * 12m;

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         MEMBERSHIP SUMMARY");
        Console.WriteLine("========================================");

        Console.WriteLine($"Total Members: {totalMembers}");
        Console.WriteLine($"Standard Members: {standardMembers}");
        Console.WriteLine($"Premium Members: {premiumMembers}");
        Console.WriteLine($"Student Members: {studentMembers}");
        Console.WriteLine($"Total Monthly Membership Income: £{monthlyMembershipIncome:F2}");
        Console.WriteLine($"Total Annual Membership Income: £{annualMembershipIncome:F2}");

        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    /*      MembershipDetails()
     * Specifically displays DisplayMemberships() under the title of "Membership Details".
    */
    static void MembershipDetails()
    {
        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         MEMBERSHIP DETAILS");
        Console.WriteLine("========================================");

        DisplayMemberships();

        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    #endregion

    #region SANITIZATION

    /*     SanitizeInput() [STRING]
     * Takes an input, makes sure its the correct type (string) 
     * Makes sure it's not null or white space, then returns that input.
     * 
     * _consoleMessage is to remind the user what the prompt is. e.g. "First Name : "
     * could be an example of a _consoleMessage.
    */
    static string SanitizeInput(string? _inputString, string _consoleMessage)
    {
        Console.Write(_consoleMessage);
        _inputString = Console.ReadLine();

        //Using string method to prevent WhiteSpace or null values from being accepted.
        while (string.IsNullOrWhiteSpace(_inputString))
        {
            Console.WriteLine("Please make sure you've given an input. \n");

            Console.Write(_consoleMessage);
            _inputString = Console.ReadLine();
        }

        return _inputString;
    }

    /*     SanitizeInput() [INTEGER]
     * Takes an input, makes sure its the correct type (integer) 
     * Makes sure it's not below or equal to 0 and makes sure the program wont crash via int.TryParse.
     * 
     * _consoleMessage is to remind the user what the prompt is. e.g. "Age : "
     * could be an example of a _consoleMessage.
    */
    static int SanitizeInput(int _inputInt, string _consoleMessage)
    {
        do
        {
            Console.Write(_consoleMessage);

            //If the parse fails, it will prompt the user again and inform them of the issue.
            if(!int.TryParse(Console.ReadLine(), out _inputInt))
            {
                Console.WriteLine("Please make sure your input is a number. \n");
                continue;
            }

            if(_inputInt <= 0)
            {
                Console.WriteLine("Please make sure your input is greater than 0. \n");
            }
            
        } while (_inputInt <= 0);

        return _inputInt;
    }

    /*          SanitizeMemberIDInput()
     * This specifically needs different rules to the previous SanitizeInput() methods
     * Will make sure that the ID is at least 5 characters long and that it has a char at the start.
     * Makes sure that the ID is always unique
     * Will also prevent null or whitespace inputs including ones in the middle of the ID.
    */
    static string SanitizeMemberIDInput(string? _inputString, string _consoleMessage)
    {
        bool isValid = false;

        //These will be required to ensure IDs are always unique
        JSONCommands jsonCommands = new JSONCommands();
        List<GymMember>? gymMemberList = jsonCommands.DeSerializeGymMemberAccounts();
        List<string>? gymMemberIDList = new List<string>();

        //Populate gymMemberIDList with all the members' IDs.
        foreach(GymMember gymMember in gymMemberList)
        {
            gymMemberIDList.Add(gymMember.getMemberID());
        }

        //Prevents index out of bounds exception.
        if(gymMemberIDList.Count == 0)
        {
            Console.WriteLine("(Member ID in format : M0001, M0002... Latest ID: 'none')");
        }
        else
        {
            Console.WriteLine("(Member ID in format : M0001, M0002... Latest ID: {0})", gymMemberIDList[gymMemberIDList.Count - 1]);
        }

        Console.Write(_consoleMessage);
        _inputString = Console.ReadLine().ToUpper();

        while (!isValid)
        {
            //All conditions are checked in a big if else statement to prevent any issues with validation.
            if (string.IsNullOrWhiteSpace(_inputString))
            {
                Console.WriteLine("Please make sure you've given an input. \n");
            }
            else if (_inputString.Length < 5)
            {
                Console.WriteLine("Please make sure your input is at least 5 characters long. \n");
            }
            else if (!char.IsLetter(_inputString[0]))
            {
                Console.WriteLine("Please make sure the first character of your input is a letter. \n");
            }
            else if (_inputString.Contains(" "))
            {
                Console.WriteLine("Please make sure your input does not contain any spaces. \n");
            }
            else if (gymMemberIDList.Contains(_inputString))
            {
                Console.WriteLine("Please make sure your ID is unique. \n");
            }
            else
            {
                isValid = true;
            }

            //This block gets repeated in every branch of the if else statement so it's been moved outside.
            if (!isValid)
            {
                Console.Write(_consoleMessage);
                _inputString = Console.ReadLine().ToUpper();
            }

        }

        return _inputString;
    }

    #endregion

    #region FREQUENTLY USED FUNCTIONS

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

    /*      DisplayMemberships()
     * Displays UI showing all available memberships
    */
    static void DisplayMemberships()
    { 
        //UI Setup.
        Console.WriteLine("Standard");
        Console.WriteLine("Monthly Fee: \u00A330 \n");

        Console.WriteLine("Premium");
        Console.WriteLine("Monthly Fee: \u00A345");
        Console.WriteLine("Free Fitness Class: 1 per month \n");

        Console.WriteLine("Student");
        Console.WriteLine("Monthly Fee Before Discount: \u00A320");
        Console.WriteLine("Student Discount: 10% \n");
    }

    /*      SelectMembership()
     * Allows the user to input a membership
     * Returns the membership that the user selected.
    */
    static string SelectMembership()
    {
        string userInput = "";

        Console.Clear();

        //UI Setup.
        Console.WriteLine("========================================");
        Console.WriteLine("         SELECT MEMBERSHIP TYPE");
        Console.WriteLine("========================================");

        //Display list of all memberships.
        DisplayMemberships();

        //Do loop makes sure that a real option is selected.
        do
        {
            userInput = SanitizeInput(userInput, "PLease select an option: ");
            userInput = userInput.ToUpper();    //ToUpper() is used to prevent case sensitivity.

        } while (userInput != "STANDARD" && userInput != "PREMIUM" && userInput != "STUDENT");

        //Returns the membership which the user selected.
        return userInput;

    }

    /*                  FindMember()
     * Takes a member ID as an input and returns a GymMember object that has the same MemberID
     * Additionally returns the index that it is found at within GymMembersFile.json
    */
    static Tuple<GymMember, int> FindMember(string _memberIDInput)
    {
        //Variables.
        int selectedMemberIndex = -1;

        JSONCommands jsonCommands = new JSONCommands();

        GymMember? selectedMember = null;

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        //Find the selected member's index.
        selectedMemberIndex = gymMembers.FindIndex(e => e.getMemberID() == _memberIDInput);

        if(selectedMemberIndex >= 0)
        {
            selectedMember = gymMembers[selectedMemberIndex];
        }

        return new Tuple<GymMember, int>(selectedMember, selectedMemberIndex);
    }

    #endregion
}