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

        DisplayUI displayUI = new DisplayUI();

        //temp test variables.
        JSONCommands command = new JSONCommands();

        do
        {
            //Display Menu
            displayUI.DisplayHeading("Gym Membership System");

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
                    displayUI.MembershipDetails();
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
    /*      TEST PLAN
     * 
     *|   Type   |                              Input                              |                        Expected                        |                       Output                       | Result  |
     *|----------|-----------------------------------------------------------------|--------------------------------------------------------|----------------------------------------------------|---------|
     *| Valid    | "M0001", "Nat", "Lub", "lubiszewskin@gmail.com", 22, "STANDARD" | GymMember account with the correct attributes          | GymMember account that matches the attributes      | SUCCESS |
     *|----------|-----------------------------------------------------------------|--------------------------------------------------------|----------------------------------------------------|---------|
     *| Valid    | "M0001", "Nat", "Lub", "lubiszewskin@gmail.com", 22, "STUDENT"  | GymMember account with the discounted rate             | Successful discounted rate applied                 | SUCCESS |
     *|----------|-----------------------------------------------------------------|--------------------------------------------------------|----------------------------------------------------|---------|
     *| Boundary | "M0001", "Nat, "Lub", "lubiszewskin@gmail.com", 18, "STANDARD"  | GymMember account with the correct attributes          | GymMember account that matches the attributes      | SUCCESS |
     *|----------|-----------------------------------------------------------------|--------------------------------------------------------|----------------------------------------------------|---------|
     *| Invalid  | "M0001", "Nat", "Lub", "lubiszewskin@gmail.com", 17             | GymMember account does not get created due to age < 18 | No GymMember account created with conspole message | SUCCESS |
     *|----------|-----------------------------------------------------------------|--------------------------------------------------------|----------------------------------------------------|---------|   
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
        DisplayUI displayUI = new DisplayUI();

        //UI Setup
        displayUI.DisplayHeading("Create Member");

        Console.WriteLine("Please enter the following details. \n");

        memberIDInput = inputSanitizer.SanitizeMemberIDInput("Member ID : ");

        firstNameInput = inputSanitizer.SanitizeInputString("First Name : ");

        surnameInput = inputSanitizer.SanitizeInputString("Surname : ");

        emailInput = inputSanitizer.SanitizeEmailInput("Email Address : ");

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
            membershipInput = displayUI.SelectMembership();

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
            Console.WriteLine("Membership Type: {0}", displayUI.FirstCharToUpper(membershipInput));
            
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
        displayUI.DisplayReturnToMenu();

    }

    /*           ListMembers()
     * Deserializes the json file GymMembersFile.json via JSONCommands class
     * Iterates through the list that gets returned and then shows the relevant data
     * 
     * This function relies on jsonCommands & displayUI, which have been tested already.
    */
    static void ListMembers()
    {
        //Variables
        List<GymMember>? gymMemberList = new List<GymMember>();
        JSONCommands jsonCommands = new JSONCommands();
        DisplayUI displayUI = new DisplayUI();

        string memberFirstName;
        string memberSurname;
        string memberFullName;
        string memberID;
        string memberMembership;

        decimal memberFee;

        //UI Setup
        displayUI.DisplayHeading("List Members");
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
                memberMembership = displayUI.FirstCharToUpper(membership.getMembershipType());
                memberFee = membership.getMembershipCost();

                //Formatting string, makes sure that no matter what input, it will always be displayed roughly evenly.
                Console.WriteLine($"  {memberID, -10}{memberFullName, -21}{memberMembership, -13}{memberFee,3:C}");
            }
        }

        //Displays return to menu message.
        displayUI.DisplayReturnToMenu();
    }

    /*      SearchForMember()
     * Allows for an input of a mmber's ID
     * deserialize json file and try find ID
     * if doesnt exist, display appropriate message
     * if it does, display all member data
     * also display membership data including free classes and discounts
    */
    /*      TEST PLAN
     *
     *|   Type   |                     Input                      |                    Expected                    |                  Output                  | Result  |
     *|----------|------------------------------------------------|------------------------------------------------|------------------------------------------|---------|
     *| Valid    | GymMember accounts with "M0001" and "M0002" ID | Details for both accounts to show successfully | Both accounts showed up with all details | SUCCESS |
     *|----------|------------------------------------------------|------------------------------------------------|------------------------------------------|---------|
     *| Boundary | GymMember account with "M0001" ID              | Details for that account to show               | "M0001" Showed up successfully           | SUCCESS |
     *|----------|------------------------------------------------|------------------------------------------------|------------------------------------------|---------|
     *| Boundary | No GymMember accounts with "M0001" ID          | No GymMember accounts show up                  | No GymMember account gets retrieved      | SUCCESS |
     *|----------|------------------------------------------------|------------------------------------------------|------------------------------------------|---------|
     *
     *Many alternative inputs cannot occur due to InputSanitizer, which has already been tested.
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
        DisplayUI displayUI = new DisplayUI();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        GymMember? selectedMember = null;

        GymMembership? selectedMembersMembership = null;

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        displayUI.DisplayHeading("Member Details");

        userInput = inputSanitizer.SanitizeInputString("Please enter a Member's ID: ").ToUpper();

        //Find member.
        selectedGymMemberAndIndex = jsonCommands.FindMember(userInput);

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

            displayUI.DisplayHeading("Member Details");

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

            Console.WriteLine($"Membership Type: {displayUI.FirstCharToUpper(memberMembership)}");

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
        displayUI.DisplayReturnToMenu();

    }

    /*      UpdateMember()
     * Takes a user input for Member ID, finds the relevant GymMember if exists
     * Allows the user to pick a new membership for the selected GymMember
     * Updates GymMembersFile.json to have the updated GymMember details.
     * 
     * This function relies on existing functions within JSONCommands, GymMember, InputSanitizer and DisplayUI, which have been tested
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
        DisplayUI displayUI = new DisplayUI();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        displayUI.DisplayHeading("Update Member");

        userInput = inputSanitizer.SanitizeInputString("Enter Member ID: ").ToUpper();

        //Find member.
        selectedGymMemberAndIndex = jsonCommands.FindMember(userInput);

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
            Console.WriteLine($"Current Membership: {displayUI.FirstCharToUpper(memberMembership)}");
            Console.WriteLine($"Monthly Fee: \u00A3{membershipCost}\n");
            Console.WriteLine("(Please press 'Enter' to pick a new membership.)");

            Console.ReadLine();

            //Retrieve the new Membership that the user wants.
            userInput = displayUI.SelectMembership();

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
            Console.WriteLine($"Membership Type: {displayUI.FirstCharToUpper(selectedMembersMembership.getMembershipType())}");
            Console.WriteLine($"Monthly Fee: \u00A3{selectedMembersMembership.getMembershipCost()}");
            
        }

        //Displays return to menu message.
        displayUI.DisplayReturnToMenu();
    }

    /*          RemoveMember()
     * Takes in a member ID as an input
     * Finds relevant GymMember if exists
     * Removes that GymMember from the list and updates GymMembersFile.json
    */
    /*      TEST PLAN
     *
     *|   Type   |                   Input                   |            Expected            |                        Output                         | Result  |
     *|----------|-------------------------------------------|--------------------------------|-------------------------------------------------------|---------|
     *| Valid    | Existing GymMemberAccount with ID "M0001" | Account gets removed from list | Account gets removed from list                        | SUCCESS |
     *| -        | Input "M0001"                             |                                |                                                       |         |
     *|----------|-------------------------------------------|--------------------------------|-------------------------------------------------------|---------|
     *| Boundary | No account existing, Input "M0001"        | No account gets removed        | No account gets removed, with correct console message | SUCCESS |
     *|----------|-------------------------------------------|--------------------------------|-------------------------------------------------------|---------|
     *
     *  Other inputs cannot be input due to InputSanitizer, which has already been tested.
     */
    static void RemoveMember()
    {
        string? userInput = "";

        int selectedMemberIndex = -1;
        GymMember? selectedMember = null;

        JSONCommands jsonCommands = new JSONCommands();
        InputSanitizer inputSanitizer = new InputSanitizer();
        DisplayUI displayUI = new DisplayUI();

        List<GymMember>? gymMembers = jsonCommands.DeSerializeGymMemberAccounts();

        Tuple<GymMember, int> selectedGymMemberAndIndex;

        //UI Setup.
        displayUI.DisplayHeading("Remove Member");

        if (gymMembers!.Count == 0)
        {
            Console.WriteLine("No members currently registered.");
        }
        else
        {
            userInput = inputSanitizer.SanitizeInputString("Please enter a Member's ID: ").ToUpper();

            //Find member.
            selectedGymMemberAndIndex = jsonCommands.FindMember(userInput);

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
        displayUI.DisplayReturnToMenu();
    }

    /*          MembershipSummary()
     * Mathematically finds the sums of the members
     * Also finds the total monthly and annual income from memberships.
    */
    /*      TEST PLAN
     *
     *|   Type   |                 Input                  |                                           Expected                                            |   Output    | Result  |
     *|----------|----------------------------------------|-----------------------------------------------------------------------------------------------|-------------|---------|
     *| Valid    | One Standard Account                   | Standard Accounts: 1, Monthly Pay: 30, Annual: 360                                            | As expected | SUCCESS |
     *|----------|----------------------------------------|-----------------------------------------------------------------------------------------------|-------------|---------|
     *| Valid    | Three Standard Accounts                | Standard Accounts: 3 , Monthly Pay: 90, Annual: 1080                                          | As expected | SUCCESS |
     *|----------|----------------------------------------|-----------------------------------------------------------------------------------------------|-------------|---------|
     *| Valid    | One Standard, One Premium, One Student | Student Accounts: 1, Standard Accounts: 1, Premium Accounts: 1, Monthly Pay: 93, Annual: 1116 | As expected | SUCCESS |
     *|----------|----------------------------------------|-----------------------------------------------------------------------------------------------|-------------|---------|
     *| Boundary | Zero accounts                          | Zero accounts, Monthly Pay: 0, Annual: 0                                                      | As expected | SUCCESS |
     *|----------|----------------------------------------|-----------------------------------------------------------------------------------------------|-------------|---------|
     * 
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
        DisplayUI displayUI = new DisplayUI();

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
        displayUI.DisplayHeading("Membership Summary");

        Console.WriteLine($"Total Members: {totalMembers}");
        Console.WriteLine($"Standard Members: {standardMembers}");
        Console.WriteLine($"Premium Members: {premiumMembers}");
        Console.WriteLine($"Student Members: {studentMembers}");
        Console.WriteLine($"Total Monthly Membership Income: £{monthlyMembershipIncome:F2}");
        Console.WriteLine($"Total Annual Membership Income: £{annualMembershipIncome:F2}");

        //Displays return to menu message.
        displayUI.DisplayReturnToMenu();
    }

    

    #endregion
}