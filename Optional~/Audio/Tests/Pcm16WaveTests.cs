using System;
using System.Linq;
using GGFramework.Core.Audio;
using NUnit.Framework;

public sealed class Pcm16WaveTests
{
    [Test]
    public void StereoRoundTripKeepsInterleavingAndClampsSamples()
    {
        var input = new[] { -2f, 0.5f, 2f, float.NaN, 0.25f, -0.25f };
        byte[] wave = Pcm16Wave.Encode(input, 4, 2, 22050);

        Assert.AreEqual(52, wave.Length);
        CollectionAssert.AreEqual(
            new byte[] { 0x01, 0x80, 0x00, 0x40, 0xff, 0x7f, 0x00, 0x00 },
            wave.Skip(44).ToArray());
        Assert.IsTrue(Pcm16Wave.TryDecode(wave, out var samples, out int channels, out int rate));
        Assert.AreEqual(2, channels);
        Assert.AreEqual(22050, rate);
        Assert.That(samples, Is.EqualTo(new[] { -1f, 0.5f, 1f, 0f }).Within(1f / 32768));
    }

    [Test]
    public void DecoderSkipsOddSizedMetadataWithRiffPadding()
    {
        byte[] wave = Pcm16Wave.Encode(new[] { 0.5f }, 1, 1, 22050);
        byte[] metadata = { (byte)'J', (byte)'U', (byte)'N', (byte)'K', 1, 0, 0, 0, 42, 0 };
        byte[] withMetadata = wave.Take(12).Concat(metadata).Concat(wave.Skip(12)).ToArray();
        withMetadata[4] += (byte)metadata.Length;

        Assert.IsTrue(Pcm16Wave.TryDecode(withMetadata, out var samples, out int channels, out int rate));
        Assert.AreEqual(1, channels);
        Assert.AreEqual(22050, rate);
        Assert.AreEqual(0.5f, samples.Single());
    }

    [Test]
    public void TruncatedPayloadAndConfiguredLimitsReturnNoDecodedData()
    {
        byte[] wave = Pcm16Wave.Encode(new[] { 0f, 0f }, 2, 2, 22050);

        Assert.IsFalse(Pcm16Wave.TryDecode(wave.Take(wave.Length - 1).ToArray(), out _, out _, out _));
        Assert.IsFalse(Pcm16Wave.TryDecode(wave, out var samples, out int channels, out int rate, maxChannels: 1));
        Assert.IsNull(samples);
        Assert.Zero(channels);
        Assert.Zero(rate);
        Assert.IsFalse(Pcm16Wave.TryDecode(wave, out _, out _, out _, minSampleRate: 24000));
        Assert.IsFalse(Pcm16Wave.TryDecode(wave, out _, out _, out _, maxSamples: 1));
    }

    [Test]
    public void EncoderRejectsIncompleteFrames()
    {
        Assert.Throws<ArgumentException>(() => Pcm16Wave.Encode(new[] { 0f }, 1, 2, 22050));
    }
}
