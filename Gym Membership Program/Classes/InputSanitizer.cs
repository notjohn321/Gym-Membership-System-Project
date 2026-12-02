using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Gym_Membership_Program.Classes
{
    public class InputSanitizer
    {
        /*     SanitizeInputString()
         * Takes an input, makes sure its the correct type (string) 
         * Makes sure it's not null or white space, then returns that input.
         * 
         * _consoleMessage is to remind the user what the prompt is. e.g. "First Name : "
         * could be an example of a _consoleMessage.
        */
        /*      TEST PLAN
         *      (For the below plan, all invalid inputs then iterated until a valid input was given, as expected.)
         *
         *  Type   |     Input     |                         Expected                         |                  Output                   | Result  |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "ValidText"   | "ValidText"                                              | "ValidText"                               | SUCCESS |
         *         |               |                                                          |                                           |         |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "ValidText "  | "ValidText "                                             | "ValidText "                              | SUCCESS |
         *         |               |                                                          |                                           |         |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "Valid Text " | "Valid Text"                                             | "Valid Text"                              | SUCCESS |
         *         |               |                                                          |                                           |         |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | " "           | Code Iterates until valid text reached                   | "Please make sure you've given an input." | SUCCESS |
         *         |               | Console Output "Please make sure you've given an input." |                                           |         |
         *         |               |                                                          |                                           |         |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | ""            | Code Iterates until valid text reached                   | "Please make sure you've given an input." | SUCCESS |
         *         |               | Console Output "Please make sure you've given an input." |                                           |         |
         *         |               |                                                          |                                           |         |
         *-------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | null          | Code Iterates until valid text reached                   | "Please make sure you've given an input"  | SUCCESS |
         *         |               | Console Output "Please make sure you've given an input." |                                           |         |
         *         |               |                                                          |                                           |         |
        */
        public string SanitizeInputString(string _consoleMessage)
        {
            string InputString = "";

            Console.Write(_consoleMessage);
            InputString = Console.ReadLine();

            //Using string method to prevent WhiteSpace or null values from being accepted.
            while (string.IsNullOrWhiteSpace(InputString))
            {
                Console.WriteLine("Please make sure you've given an input. \n");

                Console.Write(_consoleMessage);
                InputString = Console.ReadLine();
            }

            return InputString;
        }

        /*     SanitizeInputInt()
         * Takes an input, makes sure its the correct type (integer) 
         * Makes sure it's not below or equal to 0 and makes sure the program wont crash via int.TryParse.
         * 
         * _consoleMessage is to remind the user what the prompt is. e.g. "Age : "
         * could be an example of a _consoleMessage.
        */
        /*      TEST PLAN
         *     (For the below plan, all invalid inputs then iterated until a valid input was given, as expected.)
         *   Type   | Input  |                            Expected                             |                      Output                      | Result  |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | 25     | 25                                                              | 25                                               | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | 1      | 1                                                               | 1                                                | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | 0      | Console Output "Please make sure your input is greater than 0." | "Please make sure your input is greater than 0." | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | -5     | Console Output "Please make sure your input is greater than 0." | "Please make sure your input is greater than 0." | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | null   | Console Output "Please make sure your input is a number"        | "Please make sure your input is a number."       | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "Text" | Console Output "Please make sure your input is a number"        | "Please make sure your input is a number."       | SUCCESS |
         *          |        |                                                                 |                                                  |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | ""     | Console Output "Please make sure your input is a number"        | "Please make sure your input is a number."       | SUCCESS |
         *          |        |                                                                 |                                                  |         |
        */
        public int SanitizeInputInt(string _consoleMessage)
        {
            int InputInt = 0;

            do
            {
                Console.Write(_consoleMessage);

                //If the parse fails, it will prompt the user again and i
                //nform them of the issue.
                if (!int.TryParse(Console.ReadLine(), out InputInt))
                {
                    Console.WriteLine("Please make sure your input is a number. \n");
                    continue;
                }

                if (InputInt <= 0)
                {
                    Console.WriteLine("Please make sure your input is greater than 0. \n");
                }

            } while (InputInt <= 0);

            return InputInt;
        }

        /*          SanitizeEmailInput()
         * This function ensures that the provided user input is a valid email address.
         * Checks for '@' and '.' characters and returns the santized email if valid.
         * 
         * _consoleMessage is to remind the user what the prompt is. e.g. "Email : "
         * could be an example of a _consoleMessage.
        */
        /*          TEST PLAN
         *          (For the below plan, all invalid inputs then iterated until a valid input was given, as expected.)
         * 
         *  Type   |         Input         |                         Expected                         |                  Output                   | Result  |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "test@email.com"      | "test@email.com"                                         | "test@email.com"                          | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "test@email"          | "test@email"                                             | "test@email"                              | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "te.st@email.co.uk"   | "te.st@email.co.uk"                                      | "te.st@email.co.uk"                       | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid   | "te-st05@email.com"   | "te-st05@email.com"                                      | "te-st05@email.com"                       | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | ""                    | Console Output "Please make sure you've given an input." | "Please make sure you've given an input." | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | null                  | Console Output "Please make sure you've given an input." | "Please make sure you've given an input." | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | "test test@email.com" | Console Output "Please enter a valid email."             | "Please enter a valid email."             | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | "te st@email.com"     | Console Output "Please enter a valid email."             | "Please enter a valid email."             | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid | "test@email.com "     | Console Output "Please enter a valid email."             | "Please enter a valid email."             | SUCCESS |
         *         |                       |                                                          |                                           |         |
         *---------------------------------------------------------------------------------------------------------------------------------------------------
         * 
        */
        public string SanitizeEmailInput(string _consoleMessage)
        {
            string InputString = "";

            bool isValid = false;

            //[I learnt of this class via this stackoverflow link, it seems like a simpler approach rather than using a Regex pattern.]
            //https://stackoverflow.com/questions/201323/how-can-i-validate-an-email-address-using-a-regular-expression
            MailAddress emailValidityComparer;

            while (true)
            {
                //Checks if the input is a valid string.
                InputString = SanitizeInputString(_consoleMessage);

                //An email is considered valid if:
                //MailAddress.TryCreate() doesnt fail [i.e. parses correctly via the provided class constructor]
                //AND if the input matches the email output [to prevent whitespace from causing issues].
                if(MailAddress.TryCreate(InputString, out emailValidityComparer) && 
                   emailValidityComparer.Address == InputString)
                {
                    return InputString;
                }

                Console.WriteLine("Please enter a valid email. \n");
            }
        }

        /*          SanitizeMemberIDInput()
         * This specifically needs different rules to the previous SanitizeInput() methods
         * Will make sure that the ID is at least 5 characters long and that it has a char at the start.
         * Makes sure that the ID is always unique
         * Will also prevent null or whitespace inputs including ones in the middle of the ID.
         *
         * _consoleMessage is to remind the user what the prompt is. e.g. "Member ID : "
         * could be an example of a _consoleMessage.
        */
        /*      TEST PLAN
         *      (For the below plan, all invalid inputs then iterated until a valid input was given, as expected.)
         *      
         *   Type   |            Input            |                                     Expected                                     |                              Output                               | Result  |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "M00001"                    | "M00001"                                                                         | "M00001"                                                          | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "M0-0-01"                   | "M0-0-01"                                                                        | "M0-0-01"                                                         | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Valid    | "a12345"                    | "A12345"                                                                         | "A12345"                                                          | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | "M0001"                     | "M0001"                                                                          | "M0001"                                                           | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | "M00000001"                 | "M00000001"                                                                      | "M00000001"                                                       | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Boundary | "M0001" followed by "M0002" | "M0001" and "M0002" after                                                        | "M0001" and "M0002" in order.                                     | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | ""                          | Console Output "Please make sure you've given an input."                         | "Please make sure you've given an input."                         | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | null                        | Console Output "Please make sure you've given an input."                         | "Please make sure you've given an input."                         | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "M01"                       | Console Output "Please make sure your input is at least 5 characters long."      | "Please make sure your input is at least 5 characters long."      | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "M0000000001"               | Console Output "Please make sure your input is below 10 characters long."        | "Please make sure your input is below 10 characters long."        | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "00001"                     | Console Output "Please make sure the first character of your input is a letter." | "Please make sure the first character of your input is a letter." | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "M0 001"                    | Console Output "Please make sure your input does not contain any spaces."        | "Please make sure your input does not contain any spaces."        | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         * Invalid  | "M0001" followed by "M0001" | Console Output "Please make sure your ID is unique."                             | "Please make sure your ID is unique."                             | SUCCESS |
         *          |                             |                                                                                  |                                                                   |         |
         *      
        */
        public string SanitizeMemberIDInput(string? _inputString, string _consoleMessage)
        {
            bool isValid = false;

            //These will be required to ensure IDs are always unique
            JSONCommands jsonCommands = new JSONCommands();
            List<GymMember>? gymMemberList = jsonCommands.DeSerializeGymMemberAccounts();
            List<string>? gymMemberIDList = new List<string>();

            //Populate gymMemberIDList with all the members' IDs.
            foreach (GymMember gymMember in gymMemberList!)
            {
                gymMemberIDList.Add(gymMember.getMemberID());
            }

            //Prevents index out of bounds exception.
            if (gymMemberIDList.Count == 0)
            {
                Console.WriteLine("(Member ID in format : M0001, M0002... Latest ID: 'none')");
            }
            else
            {
                Console.WriteLine("(Member ID in format : M0001, M0002... Latest ID: {0})", gymMemberIDList[gymMemberIDList.Count - 1]);
            }

            Console.Write(_consoleMessage);
            _inputString = Console.ReadLine()!.ToUpper();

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
                else if (_inputString.Length > 9)
                {
                    Console.WriteLine("Please make sure your input is below 10 characters long. \n");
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
                    _inputString = Console.ReadLine()!.ToUpper();
                }

            }

            return _inputString;
        }
    }
}
