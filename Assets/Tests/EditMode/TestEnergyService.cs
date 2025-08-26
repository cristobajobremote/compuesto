using NUnit.Framework;
using Compuesto.Systems;

namespace Compuesto.Tests.EditMode
{
    public class TestEnergyService
    {
        [Test]
        public void Consume_And_Recharge_Work()
        {
            var svc = new EnergyService(100f, 50f);
            Assert.IsTrue(svc.Consume(10f));
            Assert.AreEqual(40f, svc.CurrentEnergy, 1e-5f);
            Assert.IsFalse(svc.Consume(100f));
            svc.Recharge(80f);
            Assert.AreEqual(100f, svc.CurrentEnergy, 1e-5f);
        }

        [Test]
        public void SetMax_KeepRatio_Works()
        {
            var svc = new EnergyService(100f, 50f); // 50%
            svc.SetMax(200f, true);
            Assert.AreEqual(200f, svc.MaxEnergy, 1e-5f);
            Assert.AreEqual(100f, svc.CurrentEnergy, 1e-5f);
        }
    }
}

