using Gym_Membership_Program.Classes;

namespace Gym_Membership_Unit_Tests;

/*The Method Name formatting for this test class follows this convention:
 * 'Name of method that is being tested'_'Test Type'_'Test Conditions'
 *  e.g. DisplayHeading_Valid_NormalText()
 *  - Tests the 'DisplayHeading()' method in DisplayUI
 *  - Is a 'Valid' test type
 *  - Is being tested by inputting normal text.
*/

//Contains the unit tests for the DisplayUI.cs class.
//I learnt how to unit test console output via the link below.
//https://makolyte.com/csharp-how-to-unit-test-code-that-reads-and-writes-to-the-console/
[DoNotParallelize]
[TestClass]
public class DisplayUIUnitTests
{
#region DisplayHeading() Unit Tests

    [TestMethod]
    public void DisplayHeading_Valid_NormalText()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = "Test";

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("          TEST", consoleOutput[1]);
    }

    [TestMethod]
    public void DisplayHeading_Valid_LowercaseText()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = "test";

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("          TEST", consoleOutput[1]);
    }

    [TestMethod]
    public void DisplayHeading_Valid_TwoWords()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = "test Test";

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("          TEST TEST", consoleOutput[1]);
    }

    [TestMethod]
    public void DisplayHeading_Boundary_EmptyString()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = "";

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("          ", consoleOutput[1]);
    }

    [TestMethod]
    public void DisplayHeading_Boundary_WhitespaceString()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = " ";

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("           ", consoleOutput[1]);
    }

    [TestMethod]
    public void DisplayHeading_Invalid_NullString()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string heading = null;

        //Captures the console output
        StringWriter stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        //Act
        displayUI.DisplayHeading(heading);

        //Assert
        //Compares the second line since that's the only one that changes.
        var consoleOutput = stringWriter.ToString().Split(Environment.NewLine, StringSplitOptions.None);
        Assert.AreEqual("          ", consoleOutput[1]);
    }
    #endregion

    #region FirstCharToUpper() Unit Tests
    [TestMethod]
    public void FirstCharToUpper_Valid_NormalText()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = "Test";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("Test", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Valid_LowercaseText()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = "test";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("Test", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Valid_SingleLetter()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = "t";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("T", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Valid_FullCaps()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = "TEST";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("Test", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Boundary_Whitespace()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = " ";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual(" ", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Boundary_EmptyString()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = "";

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("", outputString);
    }

    [TestMethod]
    public void FirstCharToUpper_Invalid_Null()
    {
        //Arrange
        DisplayUI displayUI = new DisplayUI();
        string inputString = null;

        //Act
        string outputString = displayUI.FirstCharToUpper(inputString);

        //Assert
        Assert.AreEqual("", outputString);
    }
    #endregion
}
