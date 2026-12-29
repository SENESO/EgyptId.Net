using NUnit.Framework;

namespace EgyptId.Tests
{
    [TestFixture]
    public class ArabicTextTests
    {
        [TestCase("أحمد", "احمد")]
        [TestCase("إبراهيم", "ابراهيم")]
        [TestCase("آية", "ايه")]
        [TestCase("فاطمة", "فاطمه")]
        [TestCase("مصطفى", "مصطفي")]
        [TestCase("مؤمن", "مومن")]
        [TestCase("شائعة", "شايعه")]
        [TestCase("مُحَمَّد", "محمد")]       // diacritics stripped
        [TestCase("آمٓين", "امين")]          // maddah above (U+0653) stripped
        [TestCase("عـربـي", "عربي")]          // tatweel stripped
        [TestCase("  أحمد   علي  ", "احمد علي")] // whitespace collapsed
        [TestCase("", "")]
        public void Normalize_UnifiesVariants(string input, string expected)
        {
            Assert.That(ArabicText.Normalize(input), Is.EqualTo(expected));
        }

        [Test]
        public void Normalize_Null_ReturnsNull()
        {
            Assert.That(ArabicText.Normalize(null), Is.Null);
        }

        [TestCase("أحمد", "احمد", true)]
        [TestCase("أحمد", "أحمـد", true)]   // tatweel ignored
        [TestCase("فاطمة", "فاطمه", true)]
        [TestCase("أحمد", "محمد", false)]
        [TestCase("أحمد", "أحمد علي", false)]
        public void EqualsNormalized_ComparesCorrectly(string a, string b, bool expected)
        {
            Assert.That(ArabicText.EqualsNormalized(a, b), Is.EqualTo(expected));
        }

        [Test]
        public void EqualsNormalized_NullHandling()
        {
            Assert.That(ArabicText.EqualsNormalized(null, null), Is.True);
            Assert.That(ArabicText.EqualsNormalized(null, "أحمد"), Is.False);
            Assert.That(ArabicText.EqualsNormalized("أحمد", null), Is.False);
        }

        [TestCase("أهلاً وسهلاً بك", "اهلا", true)]
        [TestCase("جمهورية مصر العربية", "مصر", true)]
        [TestCase("جمهورية مصر العربية", "السعودية", false)]
        public void ContainsNormalized_SearchesCorrectly(string text, string term, bool expected)
        {
            Assert.That(ArabicText.ContainsNormalized(text, term), Is.EqualTo(expected));
        }
    }
}
