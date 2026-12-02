using Gym_Membership_Program.Classes;

namespace Gym_Membership_Unit_Tests;

/*The Method Name formatting for this test class follows this convention:
 * 'Name of method that is being tested'_'Test Type'_'Test Conditions'
 *  e.g. setMembershipType_Invalid_TrailingWhitespace()
 *  - Tests the 'setMembershipType()' method in GymMembership
 *  - Is an 'Invalid' test type
 *  - Is being tested by inputting a string with trailing whitespace.
*/

//Contains the unit tests for the GymMembership.cs class.
//The following unit tests will use the GymMembership constructor to test setMembershipType(), as all the constructor does is pass control flow to that function.
[TestClass]
[DoNotParallelize]
public sealed class GymMembershipUnitTests
{
    [TestMethod]
    public void setMembershipType_Valid_StandardMembership()
    {
        //Arrange
        string InputString = "STANDARD";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("STANDARD", OutputGymMembership.getMembershipType());
        Assert.AreEqual(30m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Valid_PremiumMembership()
    {
        //Arrange
        string InputString = "PREMIUM";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("PREMIUM", OutputGymMembership.getMembershipType());
        Assert.AreEqual(45m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(1, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Valid_StudentMembership()
    {
        //Arrange
        string InputString = "STUDENT";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("STUDENT", OutputGymMembership.getMembershipType());
        Assert.AreEqual(18m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Boundary_PremiumToStudent()
    {
        //Arrange
        string InputStringPremium = "PREMIUM";
        string InputStringStudent = "STUDENT";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputStringPremium);

        OutputGymMembership.setMembershipType(InputStringStudent);

        //Assert
        Assert.AreEqual("STUDENT", OutputGymMembership.getMembershipType());
        Assert.AreEqual(18m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());

    }

    [TestMethod]
    public void setMembershipType_Boundary_LowercaseStandardMembership()
    {
        //Arrange
        string InputString = "standard";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("STANDARD", OutputGymMembership.getMembershipType());
        Assert.AreEqual(30m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }
    
    [TestMethod]
    public void setMembershipType_Boundary_LowercasePremiumMembership()
    {
        //Arrange
        string InputString = "premium";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("PREMIUM", OutputGymMembership.getMembershipType());
        Assert.AreEqual(45m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(1, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Boundary_LowercaseStudentMembership()
    {
        //Arrange
        string InputString = "student";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("STUDENT", OutputGymMembership.getMembershipType());
        Assert.AreEqual(18m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Invalid_EmptyString()
    {
        //Arrange
        string InputString = "";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("ERROR", OutputGymMembership.getMembershipType());
        Assert.AreEqual(0m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());

    }
    [TestMethod]
    public void setMembershipType_Invalid_NullString()
    {
        //Arrange
        string InputString = null;

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("ERROR", OutputGymMembership.getMembershipType());
        Assert.AreEqual(0m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }

    [TestMethod]
    public void setMembershipType_Invalid_NonExistentMembership()
    {
        //Arrange
        string InputString = "value";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("ERROR", OutputGymMembership.getMembershipType());
        Assert.AreEqual(0m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());

    }

    [TestMethod]
    public void setMembershipType_Invalid_TrailingWhitespace()
    {
        //Arrange
        string InputString = "STANDARD ";

        //Act
        GymMembership OutputGymMembership = new GymMembership(InputString);

        //Assert
        Assert.AreEqual("ERROR", OutputGymMembership.getMembershipType());
        Assert.AreEqual(0m, OutputGymMembership.getMembershipCost());
        Assert.AreEqual(0, OutputGymMembership.getFreeFitnessClassAmountPerMonth());
    }
}
