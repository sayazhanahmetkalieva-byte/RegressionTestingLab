using NUnit.Framework;
using WhiteBoxTestingDemo;

namespace WhiteBoxTestingDemo.Tests
{
    public class UnitTest1
    {
        [Test]
        [Category("Smoke")]
        public void EqualNumbers_ReturnsEqual()
        {
            Assert.That(Classifier.Classify(3, 3), Is.EqualTo("equal"));
        }

        [Test]
        [Category("Regression")]
        public void NegativeFirstNumber_ReturnsError()
        {
            Assert.That(Classifier.Classify(-1, 5), Is.EqualTo("error"));
        }

        [Test]
        [Category("Regression")]
        public void NegativeSecondNumber_ReturnsError()
        {
            Assert.That(Classifier.Classify(5, -2), Is.EqualTo("error"));
        }

        [Test]
        [Category("Regression")]
        public void FirstNumberGreater_ReturnsA()
        {
            Assert.That(Classifier.Classify(5, 2), Is.EqualTo("a"));
        }

        [Test]
        [Category("Regression")]
        public void SecondNumberGreater_ReturnsB()
        {
            Assert.That(Classifier.Classify(2, 5), Is.EqualTo("b"));
        }
    }
}
