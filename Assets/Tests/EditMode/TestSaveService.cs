using NUnit.Framework;
using Compuesto.Systems;

namespace Compuesto.Tests.EditMode
{
    public class TestSaveService
    {
        private ISaveService saveService;

        [SetUp]
        public void Setup()
        {
            saveService = new SaveService();
        }

        [Test]
        public void Save_And_Load_Work()
        {
            var testData = new TestData { value = 42, text = "test" };
            saveService.Save("test_key", testData);
            
            bool success = saveService.TryLoad("test_key", out TestData loaded);
            Assert.IsTrue(success);
            Assert.AreEqual(testData.value, loaded.value);
            Assert.AreEqual(testData.text, loaded.text);
        }

        [Test]
        public void TryLoad_Returns_False_For_Non_Existent_Key()
        {
            bool success = saveService.TryLoad("non_existent", out TestData data);
            Assert.IsFalse(success);
        }

        [Test]
        public void Delete_Removes_Key()
        {
            var testData = new TestData { value = 42 };
            saveService.Save("test_key", testData);
            saveService.Delete("test_key");
            
            bool success = saveService.TryLoad("test_key", out TestData loaded);
            Assert.IsFalse(success);
        }

        [System.Serializable]
        private class TestData
        {
            public int value;
            public string text;
        }
    }
} 