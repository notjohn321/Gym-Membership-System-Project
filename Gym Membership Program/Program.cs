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

        //temp test variables.
        JSONCommands command = new JSONCommands();

        do
        {
            //Display Menu
            DisplayHeading("Gym Membership System");

            Console.WriteLine("1. Create Member");
            Console.WriteLine("2. List Members");
            Console.WriteLine("3. Search for Member");
            Console.WriteLine("4. Update Member");
            Console.WriteLine("5. Remove Member");
            Console.WriteLine("6. Membership Summary");
            Console.WriteLine("7. Membership Details");
            Console.WriteLine("8. Temp Test Menu Option");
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
                case 8:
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
        InputSanitizer inputSanitizer = new InputSanitizer();

        //UI Setup
        DisplayHeading("Create Member");

        Console.WriteLine("Please enter the following details. \n");

        memberIDInput = inputSanitizer.SanitizeMemberIDInput(memberIDInput.ToUpper(), "Member ID : ");

        firstNameInput = inputSanitizer.SanitizeInputString("First Name : ");

        surnameInput = inputSanitizer.SanitizeInputString("Surname : ");

        emailInput = inputSanitizer.SanitizeInputString("Email Address : ");

        ageInput = inputSanitizer.SanitizeInputInt("Age : ");
        
        //Checks if the user is over 18 and allowed to make an account.
        if(ageInput < 18)
        {
            Console.WriteLine("Member cannot join the gym.");
            Console.WriteLine("Member was not created.");
        }
        else
        {
            //Lets the user choose which membership they want.
            membershipInput = SelectMembership();

            //Create GymMembership object
            GymMembership newGymMembership = new GymMembership(membershipInput);

            //Create GymMember object
            GymMember newMember = new GymMember(memberIDInput, firstNameInput, surnameInput, emailInput, ageInput, newGymMembership);

            //Populate a list of all the gym members
            List<GymMember>? listOfMembers = new List<GymMember>();
            listOfMembers = jsonCommands.DeSerializeGymMemberAccounts();

            //Add the new member in and then save that to the GymMembersFile.json file.
            listOfMembers!.Add(newMember);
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
                Console.WriteLine("Monthly Membership Fee: \u00A3{0}", newGymMembership.getMembershipCost());
            }
            else //Main code for all other memberships.
            {
                Console.WriteLine("Monthly Fee: \u00A3{0}", newGymMembership.getMembershipCost());
            }

            Console.WriteLine("\nMember created successfully.");
        }

        //Displays return to menu message.
        DisplayReturnToMenu();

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
        string memberFullName;
        string memberID;
        string memberMembership;

        decimal memberFee;

        //UI Setup
        DisplayHeading("List Members");
        Console.WriteLine("   ID        Name               Membership     Fee \n");
        Console.WriteLine("--------------------------------------------------- \n");

        //Deserialize list of users
        gymMemberList = jsonCommands.DeSerializeGymMemberAccounts();

        //Accounting for when no accounts are created yet.
        if(gymMemberList!.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("No members currently registered.");
        }
        else
        {
            //Iterate through list and output the relevant information
            foreach (GymMember member in gymMemberList)
            {
                //Get Gym Membership from Member
                GymMembership membership = member.getGymMembership();

                //Member Attributes
                memberID = member.getMemberID();
                memberFirstName = member.getMemberFirstName();
                memberSurname = member.getMemberSurname();

                memberFullName = memberFirstName + " " + memberSurname;

                //Membership Attributes
                memberMembership = FirstCharToUpper(membership.getMembershipType());
                memberFee = membership.getMembershipCost();

                //Formatting string, makes sure that no matter what input, it will always be displayed roughly evenly.
                Console.WriteLine($"  {memberID, -10}{memberFullName, -21}{memberMembership, -13}{memberFee,3:C}");
            }
        }

        //Displays return to menu message.
        DisplayReturnToMenu();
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
        InputSanitizer inputSanitizer = new InputSanitizer();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        GymMember? selectedMember = null;

        GymMembership? selectedMembersMembership = null;

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        DisplayHeading("Member Details");

        userInput = inputSanitizer.SanitizeInputString("Please enter a Member's ID: ").ToUpper();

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
            //Define the selected Member
            selectedMember = gymMembers![selectedMemberIndex];

            //Find that member's membership
            selectedMembersMembership = selectedMember.getGymMembership();

            //Makes way for the new UI
            Console.Clear();

            DisplayHeading("Member Details");

            //Find all the relevant member attributes.
            memberID = selectedMember.getMemberID();
            memberFirstName = selectedMember.getMemberFirstName();
            memberSurname = selectedMember.getMemberSurname();
            memberAge = selectedMember.getMemberAge();
            memberEmail = selectedMember.getMemberEmail();

            //Find all the relevant membership attributes
            memberMembership = selectedMembersMembership.getMembershipType();
            membershipCost = selectedMembersMembership.getMembershipCost();
            membershipFreeFitnessClassAmountPerMonth = selectedMembersMembership.getFreeFitnessClassAmountPerMonth();

            Console.WriteLine($"Member ID: {memberID}");
            Console.WriteLine($"First Name: {memberFirstName}");
            Console.WriteLine($"Surname: {memberSurname}");
            Console.WriteLine($"Age: {memberAge}");
            Console.WriteLine($"Email Address: {memberEmail}\n");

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

        //Displays return to menu message.
        DisplayReturnToMenu();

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

        GymMembership selectedMembersMembership;

        JSONCommands jsonCommands = new JSONCommands();
        InputSanitizer inputSanitizer = new InputSanitizer();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        DisplayHeading("Update Member");

        userInput = inputSanitizer.SanitizeInputString("Enter Member ID: ").ToUpper();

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
            selectedMembersMembership = selectedMember.getGymMembership();

            memberMembership = selectedMembersMembership.getMembershipType();
            membershipCost = selectedMembersMembership.getMembershipCost();

            Console.WriteLine("Member Found");
            Console.WriteLine($"Current Membership: {FirstCharToUpper(memberMembership)}");
            Console.WriteLine($"Monthly Fee: \u00A3{membershipCost}\n");
            Console.WriteLine("(Please press 'Enter' to pick a new membership.)");

            Console.ReadLine();

            //Retrieve the new Membership that the user wants.
            userInput = SelectMembership();

            //Update membership.
            selectedMembersMembership.setMembershipType(userInput);

            //Update selected member's membership.
            selectedMember.setGymMembership(selectedMembersMembership);

            //Reintroduce selected member into list.
            gymMembers![selectedMemberIndex] = selectedMember;

            //Serialize the list and write to GymMembersFile.json
            jsonCommands.SerializeGymMemberAccounts(gymMembers);

            //Final UI.
            Console.Clear();
            Console.WriteLine($"Membership Type: {FirstCharToUpper(selectedMembersMembership.getMembershipType())}");
            Console.WriteLine($"Monthly Fee: \u00A3{selectedMembersMembership.getMembershipCost()}");
            
        }

        //Displays return to menu message.
        DisplayReturnToMenu();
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
        InputSanitizer inputSanitizer = new InputSanitizer();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        DisplayHeading("Remove Member");

        if (gymMembers!.Count == 0)
        {
            Console.WriteLine("No members currently registered.");
        }
        else
        {
            userInput = inputSanitizer.SanitizeInputString("Please enter a Member's ID: ").ToUpper();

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

        //Displays return to menu message.
        DisplayReturnToMenu();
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
        standardMembers = gymMemberList.Count(m => m.getGymMembership().getMembershipType() == "STANDARD");
        premiumMembers = gymMemberList.Count(m => m.getGymMembership().getMembershipType() == "PREMIUM");   //REPLACE TO FIT SOLID PRINCIPLES
        studentMembers = gymMemberList.Count(m => m.getGymMembership().getMembershipType() == "STUDENT");

        //Membership Price Counting
        monthlyMembershipIncome = (standardMembers*30m) + (premiumMembers * 45m) + (studentMembers * 18m);
        annualMembershipIncome = monthlyMembershipIncome * 12m;

        //UI Setup.
        DisplayHeading("Membership Summary");

        Console.WriteLine($"Total Members: {totalMembers}");
        Console.WriteLine($"Standard Members: {standardMembers}");
        Console.WriteLine($"Premium Members: {premiumMembers}");
        Console.WriteLine($"Student Members: {studentMembers}");
        Console.WriteLine($"Total Monthly Membership Income: £{monthlyMembershipIncome:F2}");
        Console.WriteLine($"Total Annual Membership Income: £{annualMembershipIncome:F2}");

        //Displays return to menu message.
        DisplayReturnToMenu();
    }

    /*      MembershipDetails()
     * Specifically displays DisplayMemberships() under the title of "Membership Details".
    */
    static void MembershipDetails()
    {
        //UI Setup.
        DisplayHeading("Membership Details");

        DisplayMemberships();

        //Displays return to menu message.
        DisplayReturnToMenu();
    }

    #endregion

    #region UI

    /*          DisplayHeading()
     *  Takes a heading as a parameter and displays it.
     *  Made this a seperate function to prevent inconsistencies and reduce code.
    */
    static void DisplayHeading(string _heading)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"          {_heading.ToUpper()}");
        Console.WriteLine("==========================================");
    }

    /*          DisplayReturnToMenu()
     *  Displays the return to menu message. This keeps code consistent and prevents rewriting the same code repeatedly.
     *  Allows the user to see the UI before then requiring an 'input' to continue
    */
    static void DisplayReturnToMenu()
    {
        Console.WriteLine("\n(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }

    /*          DisplayMemberships()
     *  Displays UI showing all available memberships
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

    /*      SelectMembership()
     * Allows the user to input a membership
     * Returns the membership that the user selected.
    */
    static string SelectMembership()
    {
        string userInput = "";
        InputSanitizer inputSanitizer = new InputSanitizer();

        Console.Clear();

        //UI Setup.
        DisplayHeading("Select Membership Type");

        //Display list of all memberships.
        DisplayMemberships();

        //Do loop makes sure that a real option is selected.
        do
        {
            userInput = inputSanitizer.SanitizeInputString("Please select an option: ");
            userInput = userInput.ToUpper();    //ToUpper() is used to prevent case sensitivity.

        } while (userInput != "STANDARD" && userInput != "PREMIUM" && userInput != "STUDENT");      //REPLACE TO FIT SOLID PRINCIPLES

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
        selectedMemberIndex = gymMembers!.FindIndex(e => e.getMemberID() == _memberIDInput);

        if(selectedMemberIndex >= 0)
        {
            selectedMember = gymMembers[selectedMemberIndex];
        }

        return new Tuple<GymMember, int>(selectedMember, selectedMemberIndex);
    }

    #endregion
}