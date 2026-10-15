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
        string memberIDInput;
        string firstNameInput;
        string surnameInput;
        string emailInput;

        int ageInput = -1;

        //Variable used to prevent invalid inputs whilst also allowing the user to keep trying to input an age.
        bool isAgeInputSanitized = false;

        JSONCommands jsonCommands = new JSONCommands();

        //UI Setup
        Console.WriteLine("========================================");
        Console.WriteLine("             CREATE MEMBER");
        Console.WriteLine("========================================");

        Console.WriteLine("Please enter the following details. \n");

        Console.Write("Member ID : ");
        memberIDInput = Console.ReadLine();

        Console.Write("First Name : ");
        firstNameInput = Console.ReadLine();

        Console.Write("Surname : ");
        surnameInput = Console.ReadLine();

        Console.Write("Email Address : ");
        emailInput = Console.ReadLine();

        /*
         * This input is a special case
         * First it validates the input to prevent crashes
         * Then it checks if a user is over 18, which is required to create an account.
         */
        do
        {
            isAgeInputSanitized = true;

            Console.Write("Age : ");

            try
            {
                ageInput = int.Parse(Console.ReadLine());

                if(ageInput < 0)
                {
                    isAgeInputSanitized = false;
                    Console.WriteLine("Age cannot be negative. Please check your input and try again.");
                }
            }
            catch
            {
                isAgeInputSanitized = false;
                Console.WriteLine("Age must be an integer value. Please try again.");
            }

        } while (!isAgeInputSanitized);
        
        //Checks if the user is over 18 and allowed to make an account.
        if(ageInput < 18)
        {
            Console.WriteLine("Member cannot join the gym.");
            Console.WriteLine("Member was not created.");
        }
        else
        {
            Console.WriteLine("Member can join the gym");

            //Create GymMember object
            GymMember newMember = new GymMember(memberIDInput, firstNameInput, surnameInput, emailInput, ageInput);

            //Populate a list of all the gym members
            List<GymMember> listOfMembers = new List<GymMember>();
            listOfMembers = jsonCommands.DeSerializeGymMemberAccount();

            //Add the new member in and then save that to the GymMembersFile.json file.
            listOfMembers.Add(newMember);
            jsonCommands.SerializeGymMemberAccounts(listOfMembers);

            Console.WriteLine("Member created successfully.");
        }

        
        Console.WriteLine("(Please press 'Enter' to return to menu screen.)");

        //These lines allow for the user to see the error message before the screen is cleared, requiring an 'input' to continue.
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
        List<GymMember> gymMemberList = new List<GymMember>();
        JSONCommands jsonCommands = new JSONCommands();

        int memberAge;

        string memberFirstName;
        string memberSurname;
        string memberID;

        //UI Setup
        Console.WriteLine("========================================");
        Console.WriteLine("             LIST MEMBERS");
        Console.WriteLine("======================================== \n");
        Console.WriteLine("   ID        Name                   Age \n");
        Console.WriteLine("---------------------------------------- \n");

        //Deserialize list of users
        gymMemberList = jsonCommands.DeSerializeGymMemberAccount();

        //Iterate through list and output the relevant information
        foreach(GymMember member in gymMemberList)
        {
            memberID = member.getMemberID();
            memberFirstName = member.getMemberFirstName();
            memberSurname = member.getMemberSurname();
            memberAge = member.getMemberAge();

            Console.WriteLine($"  {memberID}    {memberFirstName} {memberSurname}      {memberAge}");
        }

        //Allows the user to see the listed members, requiring an 'input' to continue
        Console.WriteLine("(Please press 'Enter' to return to menu screen.)");
        Console.ReadLine();
        Console.Clear();
    }
}