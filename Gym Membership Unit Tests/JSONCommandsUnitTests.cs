using Gym_Membership_Program.Classes;

namespace Gym_Membership_Unit_Tests
{
    /*The Method Name formatting for this test class follows this convention:
     * 'Name of method that is being tested'_'Test Type'_'Test Conditions'
     *  e.g. DeserializeGymMemberAccounts_Valid_ThreeObjectsInFile()
     *  - Tests the 'DeserializeGymMemberAccounts()' method in JSONCommands
     *  - Is a 'Valid' test type
     *  - Is being tested by having three objects in the file
    */

    //Contains the unit tests for the JSONCommands.cs class
    [TestClass]
    [DoNotParallelize]
    public sealed class JSONCommandsUnitTests
    {

        //The functions below are used to clear the tests before and after they run as to prevent any one test from interfering with another
        private void ClearGymMembersFile()
        {
            File.WriteAllText("GymMembersFile.json", "[\n]");
        }

        [TestInitialize]
        public void Setup()
        {
            ClearGymMembersFile();
        }

        [TestCleanup]
        public void Cleanup()
        {
            ClearGymMembersFile();
        }

        #region DeserializeGymMemberAccounts UNIT TESTS

        /*          DeserializeGymMemberAccounts_Valid_ThreeObjectsInFile()
         * Checks if deserializing a JSON File with 3 valid objects in it returns the expected GymMember objects
        */
        [TestMethod]
        public void DeSerializeGymMemberAccounts_Valid_ThreeObjectsInFile()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            string gymMembersFileContents = """
            [
              {
                "MemberID": "M0001",
                "FirstName": "Nat",
                "Surname": "Lub",
                "EmailAddress": "lubis@gmail.com",
                "Age": 22,
                "GymMembership": {
                  "MembershipType": "STANDARD",
                  "MembershipCost": 30,
                  "FreeFitnessClassAmountPerMonth": 0
                }
              },
              {
                "MemberID": "M0002",
                "FirstName": "Nat2",
                "Surname": "Lub2",
                "EmailAddress": "lubis2@gmail.com",
                "Age": 23,
                "GymMembership": {
                  "MembershipType": "PREMIUM",
                  "MembershipCost": 45,
                  "FreeFitnessClassAmountPerMonth": 1
                }
              },
              {
                "MemberID": "M0003",
                "FirstName": "Nat3",
                "Surname": "Lub3",
                "EmailAddress": "lubis3@gmail.com",
                "Age": 24,
                "GymMembership": {
                  "MembershipType": "STUDENT",
                  "MembershipCost": 18,
                  "FreeFitnessClassAmountPerMonth": 0
                }
              }
            ]
            """;

            List<GymMember> gymMemberOutput = new List<GymMember>();

            //Method Output
            File.WriteAllText("GymMembersFile.json", gymMembersFileContents);

            //Expected Result
            List<GymMember> gymMemberExpectedOutput = new List<GymMember>
            {
                new GymMember("M0001", "Nat", "Lub", "lubis@gmail.com", 22, new GymMembership("STANDARD")),
                new GymMember("M0002", "Nat2", "Lub2", "lubis2@gmail.com", 23, new GymMembership("PREMIUM")),
                new GymMember("M0003", "Nat3", "Lub3", "lubis3@gmail.com", 24, new GymMembership("STUDENT"))
            };

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert
            Assert.AreEqual(gymMemberExpectedOutput.Count, gymMemberOutput.Count);

            for(int i = 0; i < 3; i++)
            {
                Assert.AreEqual(true, gymMemberExpectedOutput[i].Equals(gymMemberOutput[i]));
            }

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Boundary_OneObjectInFile()
        {
            //Arrange
            //Variables
            JSONCommands jsonCommands = new JSONCommands();

            string gymMembersFileContents = """
            [
              {
                "MemberID": "M0001",
                "FirstName": "Nat",
                "Surname": "Lub",
                "EmailAddress": "lubis@gmail.com",
                "Age": 22,
                "GymMembership": {
                  "MembershipType": "STANDARD",
                  "MembershipCost": 30,
                  "FreeFitnessClassAmountPerMonth": 0
                }
              }
            ]
            """;

            List<GymMember> gymMemberOutput = new List<GymMember>();

            File.WriteAllText("GymMembersFile.json", gymMembersFileContents);

            //Expected Result
            List<GymMember> gymMemberExpectedOutput = new List<GymMember>
            {
                new GymMember("M0001", "Nat", "Lub", "lubis@gmail.com", 22, new GymMembership("STANDARD"))
            };

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert
            Assert.AreEqual(gymMemberExpectedOutput.Count, gymMemberOutput.Count);

            Assert.AreEqual(true, gymMemberExpectedOutput[0].Equals(gymMemberOutput[0]));

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Boundary_NoObjectsInFile()
        {
            //Arrange
            //Variables
            JSONCommands jsonCommands = new JSONCommands();

            string gymMembersFileContents = """
            [
            ]
            """;

            List<GymMember> gymMemberOutput = new List<GymMember>();

            File.WriteAllText("GymMembersFile.json", gymMembersFileContents);

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert
            Assert.AreEqual(0, gymMemberOutput.Count);

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NoFileOnDisk()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            List<GymMember> gymMemberOutput = new List<GymMember>();

            //Ensure there is no file called 'GymMembersFile.json'
            if (File.Exists("GymMembersFile.json"))
            {
                File.Delete("GymMembersFile.json");
            }

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert
            Assert.AreEqual(0, gymMemberOutput.Count);

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NullValueInList()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            string gymMembersFileContents = """
            [
              {
                "MemberID": "M0001",
                "FirstName": "Nat",
                "Surname": "Lub",
                "EmailAddress": "lubis@gmail.com",
                "Age": 22,
                "GymMembership": {
                  "MembershipType": "STANDARD",
                  "MembershipCost": 30,
                  "FreeFitnessClassAmountPerMonth": 0
                }
              },
              null,
              {
                "MemberID": "M0002",
                "FirstName": "Nat2",
                "Surname": "Lub2",
                "EmailAddress": "lubis2@gmail.com",
                "Age": 23,
                "GymMembership": {
                    "MembershipType": "STUDENT",
                    "MembershipCost": 18,
                    "FreeFitnessClassAmountPerMonth": 0
                }
              }
            ]
            """;

            List<GymMember> gymMemberOutput = new List<GymMember>();

            File.WriteAllText("GymMembersFile.json", gymMembersFileContents);

            //Expected Result
            List<GymMember> gymMemberExpectedOutput = new List<GymMember>
            {
                new GymMember("M0001", "Nat", "Lub", "lubis@gmail.com", 22, new GymMembership("STANDARD")),
                new GymMember("M0002", "Nat2", "Lub2", "lubis2@gmail.com", 23, new GymMembership("STUDENT"))
            };

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert

            Assert.AreEqual(gymMemberExpectedOutput.Count, gymMemberOutput.Count);

            for(int i = 0; i < 2; i++)
            {
                Assert.AreEqual(true, gymMemberExpectedOutput[i].Equals(gymMemberOutput[i]));
            }

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NonFormattedFileOnDisk()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();
            string gymMembersFileContents = """
            [
              
            """;

            List<GymMember> gymMemberOutput = new List<GymMember>();

            File.WriteAllText("GymMembersFile.json", gymMembersFileContents);

            //Act
            gymMemberOutput = jsonCommands.DeSerializeGymMemberAccounts();

            //Assert
            Assert.AreEqual(0, gymMemberOutput.Count);

        }

        #endregion

        #region FindMember UNIT TESTS

        [TestMethod]
        public void FindMember_Valid_MemberExists()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            GymMember expectedGymMember = new GymMember("M0001", "Nat", "Lub", "lubis@gmail.com", 22, new GymMembership("STANDARD"));
            int expectedIndex = 0;

            Tuple<GymMember, int> returnedTuple;

            //Act
            jsonCommands.SerializeGymMemberAccounts(new List<GymMember> { expectedGymMember });
            returnedTuple = jsonCommands.FindMember("M0001");

            //Assert
            Assert.AreEqual(true, expectedGymMember.Equals(returnedTuple.Item1));
            Assert.AreEqual(expectedIndex, returnedTuple.Item2 );

        }

        [TestMethod]
        public void FindMember_Boundary_MemberDoesntExist()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            int expectedIndex = -1;

            Tuple<GymMember, int> returnedTuple;

            //Act
            returnedTuple = jsonCommands.FindMember("M0001");

            //Assert
            Assert.AreEqual(expectedIndex, returnedTuple.Item2);
            Assert.AreEqual(null, returnedTuple.Item1);

        }

        [TestMethod]
        public void FindMember_Invalid_NullInput()
        {
            //Arrange
            JSONCommands jsonCommands = new JSONCommands();

            int expectedIndex = -1;

            Tuple<GymMember, int> returnedTuple;

            //Act
            returnedTuple = jsonCommands.FindMember(null);

            //Assert
            Assert.AreEqual(expectedIndex, returnedTuple.Item2);
            Assert.AreEqual(null, returnedTuple.Item1);

        }

        #endregion
    }
}
