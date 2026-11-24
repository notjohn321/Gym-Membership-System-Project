using Gym_Membership_Program.Classes;

namespace Gym_Membership_Unit_Tests
{
    [TestClass]
    public sealed class JSONCommandsUnitTests
    {
        [TestMethod]
        public void DeSerializeGymMemberAccounts_Valid_ThreeObjectsInFile()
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

                //Preparation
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
                //Main Member Details.
                Assert.AreEqual(gymMemberExpectedOutput[i].getMemberID(), gymMemberOutput[i].getMemberID());
                Assert.AreEqual(gymMemberExpectedOutput[i].getMemberFirstName(), gymMemberOutput[i].getMemberFirstName());
                Assert.AreEqual(gymMemberExpectedOutput[i].getMemberSurname(), gymMemberOutput[i].getMemberSurname());
                Assert.AreEqual(gymMemberExpectedOutput[i].getMemberEmail(), gymMemberOutput[i].getMemberEmail());
                Assert.AreEqual(gymMemberExpectedOutput[i].getMemberAge(), gymMemberOutput[i].getMemberAge());

                //Membership Details.
                GymMembership gymMemberExpectedMembership = gymMemberExpectedOutput[i].getGymMembership();
                GymMembership gymMemberOutputMembership = gymMemberOutput[i].getGymMembership();

                Assert.AreEqual(gymMemberExpectedMembership.getMembershipType(), gymMemberOutputMembership.getMembershipType());
                Assert.AreEqual(gymMemberExpectedMembership.getMembershipCost(), gymMemberOutputMembership.getMembershipCost());
                Assert.AreEqual(gymMemberExpectedMembership.getFreeFitnessClassAmountPerMonth(), gymMemberOutputMembership.getFreeFitnessClassAmountPerMonth());
            }
        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Boundary_OneObjectInFile()
        {

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Boundary_NoObjectsInFile()
        {

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NoFileOnDisk()
        {

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NullValueInList()
        {

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_NonFormattedFileOnDisk()
        {

        }

        [TestMethod]
        public void DeSerializeGymMemberAccounts_Invalid_CorruptedFileOnDisk()
        {

        }
    }
}
