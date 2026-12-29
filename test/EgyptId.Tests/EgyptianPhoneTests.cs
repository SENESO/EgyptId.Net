using NUnit.Framework;

namespace EgyptId.Tests
{
    [TestFixture]
    public class EgyptianPhoneTests
    {
        [TestCase("01012345678", "+201012345678")]
        [TestCase("+201012345678", "+201012345678")]
        [TestCase("00201012345678", "+201012345678")]
        [TestCase("201012345678", "+201012345678")]
        [TestCase("010 1234 5678", "+201012345678")]
        [TestCase("010-1234-5678", "+201012345678")]
        [TestCase("(010) 1234-5678", "+201012345678")]
        [TestCase("٠١٠١٢٣٤٥٦٧٨", "+201012345678")] // Arabic-Indic digits
        [TestCase("0227950000", "+20227950000")]   // Cairo landline
        [TestCase("+20227950000", "+20227950000")]
        [TestCase("034870000", "+2034870000")]     // Alexandria landline
        [TestCase("0131234567", "+20131234567")]   // Benha landline (area 013)
        public void Normalize_AcceptsAllForms(string input, string expected)
        {
            Assert.That(EgyptianPhone.Normalize(input), Is.EqualTo(expected));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("hello")]
        [TestCase("0101234567")]      // too short
        [TestCase("010123456789")]    // too long
        [TestCase("+442071234567")]   // not Egypt
        [TestCase("01A12345678")]     // bad character
        public void Normalize_RejectsGarbage(string input)
        {
            Assert.That(EgyptianPhone.Normalize(input), Is.Null);
        }

        [TestCase("01012345678")]
        [TestCase("01112345678")]
        [TestCase("01212345678")]
        [TestCase("01512345678")]
        [TestCase("+201112345678")]
        [TestCase("00201212345678")]
        public void IsValidMobile_AcceptsAllCarriers(string input)
        {
            Assert.That(EgyptianPhone.IsValidMobile(input), Is.True, input);
        }

        [TestCase("01912345678")] // unknown prefix
        [TestCase("0101234567")]  // 10 digits
        [TestCase("0227950000")]  // landline
        [TestCase(null)]
        public void IsValidMobile_RejectsOthers(string input)
        {
            Assert.That(EgyptianPhone.IsValidMobile(input), Is.False);
        }

        [TestCase("01012345678", PhoneCarrier.Vodafone)]
        [TestCase("01112345678", PhoneCarrier.Etisalat)]
        [TestCase("01212345678", PhoneCarrier.Orange)]
        [TestCase("01512345678", PhoneCarrier.WE)]
        [TestCase("+201512345678", PhoneCarrier.WE)]
        public void GetCarrier_DetectsAll(string input, PhoneCarrier expected)
        {
            Assert.That(EgyptianPhone.GetCarrier(input), Is.EqualTo(expected));
        }

        [TestCase("01912345678")]
        [TestCase("0227950000")]
        [TestCase(null)]
        public void GetCarrier_ReturnsNullForNonMobile(string input)
        {
            Assert.That(EgyptianPhone.GetCarrier(input), Is.Null);
        }

        [Test]
        public void GetCarrierName_ReturnsDisplayNames()
        {
            Assert.That(EgyptianPhone.GetCarrierName(PhoneCarrier.Vodafone), Is.EqualTo("Vodafone"));
            Assert.That(EgyptianPhone.GetCarrierName(PhoneCarrier.Etisalat), Is.EqualTo("Etisalat e&"));
            Assert.That(EgyptianPhone.GetCarrierName(PhoneCarrier.Orange), Is.EqualTo("Orange"));
            Assert.That(EgyptianPhone.GetCarrierName(PhoneCarrier.WE), Is.EqualTo("WE"));
        }

        [TestCase("0227950000")]   // Cairo
        [TestCase("034870000")]    // Alexandria
        [TestCase("0401234567")]   // Tanta
        [TestCase("+20501234567")] // Mansoura
        [TestCase("0131234567")]   // Benha (area 013 — starts with '1', still a landline)
        public void IsValidLandline_AcceptsKnownAreas(string input)
        {
            Assert.That(EgyptianPhone.IsValidLandline(input), Is.True, input);
        }

        [TestCase("01012345678")] // mobile
        [TestCase("0991234567")]  // unknown area
        [TestCase(null)]
        public void IsValidLandline_RejectsOthers(string input)
        {
            Assert.That(EgyptianPhone.IsValidLandline(input), Is.False);
        }

        [TestCase("0227950000", "Cairo / Giza")]
        [TestCase("034870000", "Alexandria")]
        [TestCase("0401234567", "Tanta")]
        [TestCase("0881234567", "Asyut")]
        [TestCase("0971234567", "Aswan")]
        [TestCase("0131234567", "Benha")]
        [TestCase("+20131234567", "Benha")]
        public void GetAreaName_ReturnsEnglishName(string input, string expected)
        {
            Assert.That(EgyptianPhone.GetAreaName(input), Is.EqualTo(expected));
        }

        [Test]
        public void GetAreaName_Arabic_ReturnsArabicName()
        {
            Assert.That(EgyptianPhone.GetAreaName("0227950000", english: false), Is.EqualTo("القاهرة / الجيزة"));
            Assert.That(EgyptianPhone.GetAreaName("034870000", english: false), Is.EqualTo("الإسكندرية"));
            Assert.That(EgyptianPhone.GetAreaName("0881234567", english: false), Is.EqualTo("أسيوط"));
            Assert.That(EgyptianPhone.GetAreaName("0131234567", english: false), Is.EqualTo("بنها"));
        }

        [TestCase("01012345678")] // mobile has no area
        [TestCase("0991234567")]  // unknown area
        [TestCase(null)]
        public void GetAreaName_ReturnsNullWhenUnknown(string input)
        {
            Assert.That(EgyptianPhone.GetAreaName(input), Is.Null);
        }

        [Test]
        public void GetPhoneType_ClassifiesCorrectly()
        {
            Assert.That(EgyptianPhone.GetPhoneType("01012345678"), Is.EqualTo(PhoneType.Mobile));
            Assert.That(EgyptianPhone.GetPhoneType("+201512345678"), Is.EqualTo(PhoneType.Mobile));
            Assert.That(EgyptianPhone.GetPhoneType("0227950000"), Is.EqualTo(PhoneType.Landline));
            Assert.That(EgyptianPhone.GetPhoneType("0131234567"), Is.EqualTo(PhoneType.Landline)); // Benha
            Assert.That(EgyptianPhone.GetPhoneType("0991234567"), Is.EqualTo(PhoneType.Unknown));
            Assert.That(EgyptianPhone.GetPhoneType("hello"), Is.EqualTo(PhoneType.Unknown));
        }

        [TestCase("+201012345678", "01012345678")]
        [TestCase("201012345678", "01012345678")]
        [TestCase("0020227950000", "0227950000")]
        [TestCase("0227950000", "0227950000")]
        [TestCase("0131234567", "0131234567")] // Benha
        public void FormatLocal_ReturnsTrunkForm(string input, string expected)
        {
            Assert.That(EgyptianPhone.FormatLocal(input), Is.EqualTo(expected));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("hello")]
        [TestCase("0991234567")] // unknown area
        public void FormatLocal_ReturnsNullWhenUnknown(string input)
        {
            Assert.That(EgyptianPhone.FormatLocal(input), Is.Null);
        }
    }
}
