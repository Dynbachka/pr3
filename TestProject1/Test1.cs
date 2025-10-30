using Microsoft.VisualStudio.TestTools.UnitTesting;


[TestClass]
public class PolybiusSquareTests
{
    [TestMethod]
    public void Encrypt_EmptyString_ReturnsEmptyString()
    {
        // Arrange
        string input = "";

        // Act
        string result = PolybiusSquare.Encrypt(input);

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void Encrypt_Hello_ReturnsCorrectCipher()
    {
        // Arrange
        string input = "HELLO";

        // Act
        string result = PolybiusSquare.Encrypt(input);

        // Assert
        Assert.AreEqual("23 15 31 31 34", result);
    }

    [TestMethod]
    public void Encrypt_WithSpaces_ReturnsCorrectCipher()
    {
        // Arrange
        string input = "HELLO WORLD";

        // Act
        string result = PolybiusSquare.Encrypt(input);

        // Assert
        Assert.AreEqual("23 15 31 31 34   52 34 42 31 14", result);
    }

    [TestMethod]
    public void Encrypt_LetterJ_ReplacedWithI()
    {
        // Arrange
        string input = "JAVA";

        // Act
        string result = PolybiusSquare.Encrypt(input);

        // Assert
        Assert.AreEqual("24 11 51 11", result);
    }

    [TestMethod]
    public void Decrypt_EmptyString_ReturnsEmptyString()
    {
        // Arrange
        string input = "";

        // Act
        string result = PolybiusSquare.Decrypt(input);

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void Decrypt_ValidCipher_ReturnsCorrectText()
    {
        // Arrange
        string input = "23 15 31 31 34";

        // Act
        string result = PolybiusSquare.Decrypt(input);

        // Assert
        Assert.AreEqual("HELLO", result);
    }

    [TestMethod]
    public void Decrypt_InvalidNumbers_ReturnsEmptyForInvalid()
    {
        // Arrange
        string input = "99 00 23";

        // Act
        string result = PolybiusSquare.Decrypt(input);

        // Assert
        Assert.AreEqual("H", result); // только валидная пара
    }

    [TestMethod]
    public void IntegrationTest_EncryptThenDecrypt_ReturnsOriginal()
    {
        // Arrange
        string original = "TEST MESSAGE";

        // Act
        string encrypted = PolybiusSquare.Encrypt(original);
        string decrypted = PolybiusSquare.Decrypt(encrypted);

        // Assert
        Assert.AreEqual("TESTMESSAGE", decrypted); // пробелы не сохраняются
    }
}