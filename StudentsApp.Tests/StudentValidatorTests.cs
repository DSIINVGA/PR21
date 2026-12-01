using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentsApp;

namespace StudentsApp.Tests
{
    [TestClass]
    public class StudentValidatorTests
    {
        [TestMethod]
        public void IsValidFullName_ValidName_ReturnsTrue()
        {
            Assert.IsTrue(StudentValidator.IsValidFullName("Иванов Иван"));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void IsValidFullName_EmptyOrWhitespace_ReturnsFalse(string name)
        {
            Assert.IsFalse(StudentValidator.IsValidFullName(name));
        }

        [TestMethod]
        public void IsValidGroup_ValidFormat_ReturnsTrue()
        {
            Assert.IsTrue(StudentValidator.IsValidGroup("ИС-21"));
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("12")]
        public void IsValidGroup_InvalidFormat_ReturnsFalse(string group)
        {
            Assert.IsFalse(StudentValidator.IsValidGroup(group));
        }
    }
}
