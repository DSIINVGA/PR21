using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentsApp;

namespace StudentsApp.Tests
{
    [TestClass]
    public class StudentRepositoryTests
    {
        [TestMethod]
        public void AddStudent_ValidStudent_InsertsRecordAndRollsBack()
        {
            using (new TransactionScope())
            {
                var repo = new StudentRepository();
                int id = repo.AddStudent(new Student
                {
                    FullName = "Петров Пётр",
                    GroupName = "ИС-21",
                    AverageGrade = 4.6
                });

                Assert.IsTrue(id > 0);
            }
        }

        [TestMethod]
        public void GetStudentById_ExistingStudent_ReturnsStudent()
        {
            using (new TransactionScope())
            {
                var repo = new StudentRepository();
                int id = repo.AddStudent(new Student
                {
                    FullName = "Сидорова Анна",
                    GroupName = "ИС-22",
                    AverageGrade = 5.0
                });

                Student loaded = repo.GetStudentById(id);

                Assert.IsNotNull(loaded);
                Assert.AreEqual("Сидорова Анна", loaded.FullName);
            }
        }

        [TestMethod]
        public void UpdateStudent_ExistingStudent_UpdatesRecord()
        {
            using (new TransactionScope())
            {
                var repo = new StudentRepository();
                int id = repo.AddStudent(new Student
                {
                    FullName = "Смирнов Олег",
                    GroupName = "ИС-21",
                    AverageGrade = 3.8
                });

                bool updated = repo.UpdateStudent(new Student
                {
                    Id = id,
                    FullName = "Смирнов Олег",
                    GroupName = "ИС-21",
                    AverageGrade = 4.5
                });

                Assert.IsTrue(updated);
                Assert.AreEqual(4.5, repo.GetStudentById(id).AverageGrade, 0.001);
            }
        }

        [TestMethod]
        public void DeleteStudent_ExistingStudent_RemovesRecord()
        {
            using (new TransactionScope())
            {
                var repo = new StudentRepository();
                int id = repo.AddStudent(new Student
                {
                    FullName = "Кузнецова Мария",
                    GroupName = "ИС-23",
                    AverageGrade = 4.1
                });

                bool deleted = repo.DeleteStudent(id);

                Assert.IsTrue(deleted);
                Assert.IsNull(repo.GetStudentById(id));
            }
        }
    }
}
