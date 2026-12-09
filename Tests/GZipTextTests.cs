using System;
using NUnit.Framework;

namespace GGFramework.Core.Tests
{
    public class GZipTextTests
    {
        [TestCase("")]
        [TestCase("hello")]
        [TestCase("旧协议 😀")]
        public void RoundTripsUtf8Text(string text)
        {
            byte[] payload = GZipText.Compress(text);
            Assert.That(payload.Length, Is.GreaterThanOrEqualTo(20));
            Assert.That(payload[0], Is.EqualTo(31));
            Assert.That(payload[1], Is.EqualTo(139));
            Assert.That(GZipText.Decompress(payload), Is.EqualTo(text));
        }

        [Test]
        public void DecodesExistingGZipFixtureFromBase64()
        {
            Assert.That(GZipText.DecompressBase64("H4sIAAAAAAAAA8tIzcnJBwCGphA2BQAAAA=="), Is.EqualTo("hello"));
        }

        [Test]
        public void InvalidBase64RemainsAnError()
        {
            Assert.Throws<FormatException>(() => GZipText.DecompressBase64("invalid!"));
        }
    }
}
