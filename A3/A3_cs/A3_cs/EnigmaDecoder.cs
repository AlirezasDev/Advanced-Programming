using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace A3_cs
{
    public class DecryptedMessage
    {
        public int Hour { get; set; }
        public string Commander { get; set; }
        public string Target { get; set; }
        public int Panzers { get; set; }
        public int Bombers { get; set; }
        public int Infantries { get; set; }
        public string PlainText { get; set; }
    }

    public static class EnigmaDecoder
    {
        private static readonly string[] KnownTargets =
        {
            "Highway",
            "Land",
            "Airport",
            "Residental Area",
            "Residential Area",
            "Millitary Base",
            "Military Base",
            "Byway"
        };

        private static readonly string[] KnownUnits =
        {
            "panzers",
            "panzer",
            "bombers",
            "bomber",
            "infantries",
            "infantry"
        };

        private static void LearnMapping(Dictionary<char, char> map, string cipher, string plain)
        {
            if (cipher.Length != plain.Length)
            {
                return;
            }
            for (int i = 0; i < cipher.Length; i++)
            {
                char c = char.ToLowerInvariant(cipher[i]);
                char p = char.ToLowerInvariant(plain[i]);
                if (char.IsLetter(c) && char.IsLetter(p))
                {
                    map[c] = p;
                }
            }
        }

        private static bool MatchesPattern(string cipher, string candidate, Dictionary<char, char> map)
        {
            if (cipher.Length != candidate.Length)
            {
                return false;
            }
            var local = new Dictionary<char, char>(map);
            var usedPlain = new HashSet<char>(local.Values);
            for (int i = 0; i < cipher.Length; i++)
            {
                char c = char.ToLowerInvariant(cipher[i]);
                char p = char.ToLowerInvariant(candidate[i]);
                if (!char.IsLetter(c))
                {
                    if (c != p) return false;
                    continue;
                }
                if (local.TryGetValue(c, out char mapped))
                {
                    if (mapped != p) return false;
                }
                else
                {
                    if (usedPlain.Contains(p)) return false;
                    local[c] = p;
                    usedPlain.Add(p);
                }
            }
            return true;
        }

        public static DecryptedMessage Decrypt(string cipherText)
        {
            var lines = cipherText
                .Replace("\r\n", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .ToArray();

            var map = new Dictionary<char, char>();

            // Line 1: "<d> A.M. February"
            if (lines.Length >= 1)
            {
                var parts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    LearnMapping(map, parts[1], "A.M.");
                    LearnMapping(map, parts[2], "February");
                }
            }

            // Line 2: "From : Commander-in-chief <Name>"
            if (lines.Length >= 2)
            {
                var colonIdx = lines[1].IndexOf(':');
                if (colonIdx > 0)
                {
                    LearnMapping(map, lines[1].Substring(0, colonIdx).Trim(), "From");
                    var rhs = lines[1].Substring(colonIdx + 1).Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (rhs.Length >= 1)
                    {
                        LearnMapping(map, rhs[0], "Commander-in-chief");
                    }
                }
            }

            // Line 3: "Target : <Target>"
            if (lines.Length >= 3)
            {
                var colonIdx = lines[2].IndexOf(':');
                if (colonIdx > 0)
                {
                    LearnMapping(map, lines[2].Substring(0, colonIdx).Trim(), "Target");
                }
            }

            // Line 4: "Militaries : ..."
            if (lines.Length >= 4)
            {
                var colonIdx = lines[3].IndexOf(':');
                if (colonIdx > 0)
                {
                    LearnMapping(map, lines[3].Substring(0, colonIdx).Trim(), "Militaries");
                }
            }

            // Line 5: "Dispatch as soon as it possible" or "Dispatch as soon as possible"
            if (lines.Length >= 5)
            {
                var words = lines[4].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 6)
                {
                    LearnMapping(map, lines[4], "Dispatch as soon as it possible");
                }
                else if (words.Length == 5)
                {
                    LearnMapping(map, lines[4], "Dispatch as soon as possible");
                }
            }

            // Line 6: "Heil Wizard"
            if (lines.Length >= 6)
            {
                LearnMapping(map, lines[5], "Heil Wizard");
            }

            // Refine letter mapping using known target and unit names
            if (lines.Length >= 3)
            {
                var targetCipher = lines[2].Substring(lines[2].IndexOf(':') + 1).Trim();
                foreach (var candidate in KnownTargets)
                {
                    if (MatchesPattern(targetCipher, candidate, map))
                    {
                        LearnMapping(map, targetCipher, candidate);
                        break;
                    }
                }
            }

            if (lines.Length >= 4)
            {
                var milPart = lines[3].Substring(lines[3].IndexOf(':') + 1).Trim();
                foreach (var segment in milPart.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var tokens = segment.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length >= 2)
                    {
                        foreach (var unit in KnownUnits)
                        {
                            if (MatchesPattern(tokens[1], unit, map))
                            {
                                LearnMapping(map, tokens[1], unit);
                                break;
                            }
                        }
                    }
                }
            }

            // Determine digit shift using infantries (multiple of 10 -> last digit is 0)
            // and verify hour is in {6, 7, 8}
            int digitShift = 0;
            bool foundShift = false;
            if (lines.Length >= 4)
            {
                var milPart = lines[3].Substring(lines[3].IndexOf(':') + 1).Trim();
                foreach (var segment in milPart.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var tokens = segment.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length >= 2)
                    {
                        string unitDecoded = ApplyLetterMap(tokens[1], map).ToLowerInvariant();
                        if (unitDecoded.StartsWith("infantr") && tokens[0].Length > 0 && char.IsDigit(tokens[0][^1]))
                        {
                            int cipherZero = tokens[0][^1] - '0';
                            digitShift = (10 - cipherZero) % 10;
                            foundShift = true;
                            break;
                        }
                    }
                }
            }
            if (!foundShift && lines.Length >= 1 && lines[0].Length > 0 && char.IsDigit(lines[0][0]))
            {
                int cipherHour = lines[0][0] - '0';
                digitShift = (6 - cipherHour + 10) % 10;
            }

            // Decode entire text
            var sb = new StringBuilder(cipherText.Length);
            foreach (char ch in cipherText)
            {
                if (char.IsLetter(ch))
                {
                    char lower = char.ToLowerInvariant(ch);
                    char decoded = map.TryGetValue(lower, out char mapped) ? mapped : lower;
                    sb.Append(char.IsUpper(ch) ? char.ToUpperInvariant(decoded) : decoded);
                }
                else if (char.IsDigit(ch))
                {
                    int d = ((ch - '0') + digitShift) % 10;
                    sb.Append((char)('0' + d));
                }
                else
                {
                    sb.Append(ch);
                }
            }

            string plain = sb.ToString();
            var plainLines = plain
                .Replace("\r\n", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .ToArray();

            var result = new DecryptedMessage { PlainText = plain };
            if (plainLines.Length >= 1)
            {
                var m = Regex.Match(plainLines[0], @"^\d+");
                if (m.Success) result.Hour = int.Parse(m.Value);
            }
            if (plainLines.Length >= 2)
            {
                var rhs = plainLines[1].Substring(plainLines[1].IndexOf(':') + 1).Trim();
                result.Commander = rhs.Replace("Commander-in-chief", "", StringComparison.OrdinalIgnoreCase).Trim();
            }
            if (plainLines.Length >= 3)
            {
                result.Target = plainLines[2].Substring(plainLines[2].IndexOf(':') + 1).Trim();
            }
            if (plainLines.Length >= 4)
            {
                var milPart = plainLines[3].Substring(plainLines[3].IndexOf(':') + 1).Trim();
                foreach (var segment in milPart.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var m = Regex.Match(segment.Trim(), @"^(\d+)\s+(\w+)");
                    if (m.Success)
                    {
                        int count = int.Parse(m.Groups[1].Value);
                        string unit = m.Groups[2].Value.ToLowerInvariant();
                        if (unit.StartsWith("panzer")) result.Panzers += count;
                        else if (unit.StartsWith("bomber")) result.Bombers += count;
                        else if (unit.StartsWith("infantr")) result.Infantries += count;
                    }
                }
            }

            return result;
        }

        private static string ApplyLetterMap(string text, Dictionary<char, char> map)
        {
            var sb = new StringBuilder(text.Length);
            foreach (char ch in text)
            {
                char lower = char.ToLowerInvariant(ch);
                sb.Append(map.TryGetValue(lower, out char mapped) ? mapped : lower);
            }
            return sb.ToString();
        }

        public static string BuildDefenseReport(DecryptedMessage msg)
        {
            int requiredInfantries = (int)Math.Ceiling(msg.Infantries * 1.1);
            int requiredPanzers = msg.Panzers * 2;
            int requiredBombers = msg.Bombers * 3;

            var sb = new StringBuilder();
            sb.AppendLine("To: Commander-in-chief");
            sb.AppendLine($"Intercepted Time: {msg.Hour} A.M. February");
            sb.AppendLine($"Enemy Commander: {msg.Commander}");
            sb.AppendLine($"Target Location: {msg.Target}");
            sb.AppendLine($"Enemy Forces: {msg.Panzers} panzers, {msg.Bombers} bombers, {msg.Infantries} infantries");
            sb.AppendLine($"Recommended Defense Deployment: {requiredPanzers} panzers, {requiredBombers} bombers, {requiredInfantries} infantries");
            return sb.ToString();
        }

        public static int ProcessDirectory(string inputDir, string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            int processed = 0;
            for (int i = 1; i <= 30; i++)
            {
                string inFile = Path.Combine(inputDir, $"Text{i}.txt");
                if (!File.Exists(inFile)) continue;
                string cipher = File.ReadAllText(inFile);
                var decoded = Decrypt(cipher);
                string report = BuildDefenseReport(decoded);
                File.WriteAllText(Path.Combine(outputDir, $"Text{i}.txt"), report);
                processed++;
            }
            return processed;
        }
    }
}
