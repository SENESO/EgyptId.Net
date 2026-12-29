using System;
using NUnit.Framework;

namespace EgyptId.Tests
{
    [TestFixture]
    public class NationalIdTests
    {
        // Male, born 1995-08-15 in Cairo: 2|95|08|15|01|0001|0
        private const string ValidMale = "29508150100010";

        // Female, born 2004-02-29 (leap day) in Alexandria: 3|04|02|29|02|0002|4
        private const string ValidFemale = "30402290200024";

        [Test]
        public void TryParse_ValidMale_DecodesEverything()
        {
            var info = NationalId.TryParse(ValidMale);

            Assert.That(info.IsValid, Is.True, info.InvalidReason);
            Assert.That(info.Number, Is.EqualTo(ValidMale));
            Assert.That(info.BirthDate, Is.EqualTo(new DateTime(1995, 8, 15)));
            Assert.That(info.Gender, Is.EqualTo(Gender.Male));
            Assert.That(info.GovernorateCode, Is.EqualTo("01"));
            Assert.That(info.GovernorateNameEn, Is.EqualTo("Cairo"));
            Assert.That(info.GovernorateNameAr, Is.EqualTo("القاهرة"));
            Assert.That(info.CheckDigit, Is.EqualTo('0'));
            Assert.That(info.InvalidReason, Is.Null);
        }

        [Test]
        public void TryParse_ValidFemale_LeapDay_DecodesGender()
        {
            var info = NationalId.TryParse(ValidFemale);

            Assert.That(info.IsValid, Is.True, info.InvalidReason);
            Assert.That(info.BirthDate, Is.EqualTo(new DateTime(2004, 2, 29)));
            Assert.That(info.Gender, Is.EqualTo(Gender.Female));
            Assert.That(info.GovernorateCode, Is.EqualTo("02"));
            Assert.That(info.GovernorateNameAr, Is.EqualTo("الإسكندرية"));
        }

        [Test]
        public void TryParse_BornAbroad_Decodes88()
        {
            // 2|90|01|01|88|0001|5
            var info = NationalId.TryParse("29001018800015");

            Assert.That(info.IsValid, Is.True, info.InvalidReason);
            Assert.That(info.GovernorateCode, Is.EqualTo("88"));
            Assert.That(info.GovernorateNameEn, Is.EqualTo("Born abroad"));
            Assert.That(info.GovernorateNameAr, Is.EqualTo("خارج الجمهورية"));
        }

        [Test]
        public void TryParse_AllGovernorates_AreAccepted()
        {
            foreach (var gov in Governorates.All)
            {
                // 2|85|06|10|<gov>|0001|0
                var number = "2850610" + gov.Code + "00010";
                var info = NationalId.TryParse(number);
                Assert.That(info.IsValid, Is.True, "Governorate " + gov.Code + ": " + info.InvalidReason);
                Assert.That(info.GovernorateNameEn, Is.EqualTo(gov.NameEn));
                Assert.That(info.GovernorateNameAr, Is.EqualTo(gov.NameAr));
            }
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void TryParse_NullOrEmpty_IsInvalid(string number)
        {
            var info = NationalId.TryParse(number);
            Assert.That(info.IsValid, Is.False);
            Assert.That(info.InvalidReason, Is.Not.Null);
        }

        [TestCase("2950815010001")]   // 13 digits
        [TestCase("295081501000100")] // 15 digits
        [TestCase("2950815010001A")]  // non-digit
        public void TryParse_WrongShape_IsInvalid(string number)
        {
            Assert.That(NationalId.TryParse(number).IsValid, Is.False);
        }

        [Test]
        public void TryParse_BadCentury_IsInvalid()
        {
            // starts with 1
            Assert.That(NationalId.TryParse("19508150100010").IsValid, Is.False);
        }

        [TestCase("29513010100010")] // month 13
        [TestCase("29508320100010")] // day 32
        [TestCase("29502300100010")] // Feb 30
        [TestCase("30302290100010")] // Feb 29 on non-leap year
        public void TryParse_ImpossibleDate_IsInvalid(string number)
        {
            var info = NationalId.TryParse(number);
            Assert.That(info.IsValid, Is.False, number);
            Assert.That(info.InvalidReason.ToLower(), Does.Contain("date"));
        }

        [Test]
        public void TryParse_FutureBirthDate_IsInvalid()
        {
            var future = DateTime.Today.AddDays(1);
            var century = future.Year < 2000 ? "2" : "3";
            var number = century
                + (future.Year % 100).ToString("D2")
                + future.Month.ToString("D2")
                + future.Day.ToString("D2")
                + "0100010";
            Assert.That(NationalId.TryParse(number).IsValid, Is.False);
        }

        [Test]
        public void TryParse_UnknownGovernorate_IsInvalid()
        {
            var info = NationalId.TryParse("29508159900010");
            Assert.That(info.IsValid, Is.False);
            Assert.That(info.InvalidReason, Does.Contain("99"));
        }

        [Test]
        public void TryParse_ArabicIndicDigits_AreAccepted()
        {
            var info = NationalId.TryParse("٢٩٥٠٨١٥٠١٠٠٠١٠");
            Assert.That(info.IsValid, Is.True, info.InvalidReason);
            Assert.That(info.Number, Is.EqualTo(ValidMale));
            Assert.That(info.Gender, Is.EqualTo(Gender.Male));
        }

        [Test]
        public void TryParse_CheckDigit_IsExposedNotEnforced()
        {
            // Same valid number with every possible last digit stays valid.
            for (var d = '0'; d <= '9'; d++)
            {
                var number = ValidMale.Substring(0, 13) + d;
                var info = NationalId.TryParse(number);
                Assert.That(info.IsValid, Is.True, "digit " + d + ": " + info.InvalidReason);
                Assert.That(info.CheckDigit, Is.EqualTo(d));
            }
        }

        [Test]
        public void IsValidNationalId_MatchesTryParse()
        {
            Assert.That(NationalId.IsValidNationalId(ValidMale), Is.True);
            Assert.That(NationalId.IsValidNationalId(ValidFemale), Is.True);
            Assert.That(NationalId.IsValidNationalId("123"), Is.False);
            Assert.That(NationalId.IsValidNationalId(null), Is.False);
        }

        [Test]
        public void GetAge_ComputesFullYears()
        {
            var info = NationalId.TryParse(ValidMale); // 1995-08-15
            Assert.That(info.GetAge(new DateTime(2026, 8, 15)), Is.EqualTo(31));
            Assert.That(info.GetAge(new DateTime(2026, 1, 1)), Is.EqualTo(30));
            Assert.That(info.GetAge(new DateTime(2026, 8, 16)), Is.EqualTo(31));
        }

        [Test]
        public void GetAge_InvalidId_Throws()
        {
            var info = NationalId.TryParse("123");
            Assert.Throws<InvalidOperationException>((Action)(() => info.GetAge()));
        }
    }
}
