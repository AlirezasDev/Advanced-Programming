using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace A3_cs.Tests
{
    [TestClass]
    public class EnigmaDecoderTests
    {
        [TestMethod]
        public void DecryptAllThirtyMessagesTest()
        {
            string a3Root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
            string inputDir = Path.Combine(a3Root, "Input");
            string outputDir = Path.Combine(a3Root, "Output");

            int count = EnigmaDecoder.ProcessDirectory(inputDir, outputDir);
            Assert.AreEqual(30, count);

            var msg1 = EnigmaDecoder.Decrypt(File.ReadAllText(Path.Combine(inputDir, "Text1.txt")));
            Assert.AreEqual(6, msg1.Hour);
            Assert.AreEqual("Airport", msg1.Target);
            Assert.AreEqual(290, msg1.Infantries);

            for (int i = 1; i <= 30; i++)
            {
                string outFile = Path.Combine(outputDir, $"Text{i}.txt");
                Assert.IsTrue(File.Exists(outFile), $"Missing output file Text{i}.txt");
                var msg = EnigmaDecoder.Decrypt(File.ReadAllText(Path.Combine(inputDir, $"Text{i}.txt")));
                Assert.IsTrue(msg.Hour >= 6 && msg.Hour <= 8, $"Unexpected hour {msg.Hour} in Text{i}.txt");
                Assert.IsFalse(string.IsNullOrWhiteSpace(msg.Target), $"Missing target in Text{i}.txt");
                Assert.IsTrue(msg.Infantries % 10 == 0, $"Infantries should be multiple of 10 in Text{i}.txt");
            }
        }
    }
}
