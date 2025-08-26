using NUnit.Framework;
using Compuesto.Core;
using Compuesto.Systems;

namespace Compuesto.Tests.EditMode
{
    public class TestServiceLocator
    {
        [SetUp]
        public void Setup()
        {
            ServiceLocator.Clear();
        }

        [Test]
        public void Register_And_Resolve_Work()
        {
            var service = new EnergyService(100f, 50f);
            ServiceLocator.Register<IEnergyService>(service);
            
            var resolved = ServiceLocator.Resolve<IEnergyService>();
            Assert.AreSame(service, resolved);
        }

        [Test]
        public void TryResolve_Returns_True_When_Service_Exists()
        {
            var service = new EnergyService(100f, 50f);
            ServiceLocator.Register<IEnergyService>(service);
            
            bool success = ServiceLocator.TryResolve<IEnergyService>(out var resolved);
            Assert.IsTrue(success);
            Assert.AreSame(service, resolved);
        }

        [Test]
        public void TryResolve_Returns_False_When_Service_Not_Exists()
        {
            bool success = ServiceLocator.TryResolve<IEnergyService>(out var resolved);
            Assert.IsFalse(success);
            Assert.IsNull(resolved);
        }

        [Test]
        public void Resolve_Throws_When_Service_Not_Exists()
        {
            Assert.Throws<System.InvalidOperationException>(() => 
                ServiceLocator.Resolve<IEnergyService>());
        }
    }
} 