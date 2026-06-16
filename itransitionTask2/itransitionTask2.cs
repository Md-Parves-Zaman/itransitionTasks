using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using Org.BouncyCastle.Crypto.Digests;

class Program
{
    static void Main()
    {
        string folderPath = @"C:\Users\Victus\Downloads\task2";
        string email = "md.parves2002@gmail.com".ToLowerInvariant();

        List<string> hashes = new();

        // Process exactly the files in the archive
        foreach (string file in Directory.GetFiles(folderPath))
        {
            byte[] data = File.ReadAllBytes(file);
            hashes.Add(Sha3_256Hex(data));
        }

        var sortedHashes = hashes
            .OrderBy(h => GetSortingKey(h))
            .ToList();

        string concatenatedHashes = string.Concat(sortedHashes);

        string finalInput = concatenatedHashes + email;

        string finalHash = Sha3_256Hex(Encoding.ASCII.GetBytes(finalInput));

        Console.WriteLine(finalHash);
        Console.WriteLine($"!task2 {email} {finalHash}");
    }

    static string Sha3_256Hex(byte[] data)
    {
        Sha3Digest digest = new Sha3Digest(256);

        digest.BlockUpdate(data, 0, data.Length);

        byte[] result = new byte[digest.GetDigestSize()];
        digest.DoFinal(result, 0);

        return Convert.ToHexString(result).ToLowerInvariant();
    }

    static BigInteger GetSortingKey(string hash)
    {
        BigInteger product = BigInteger.One;

        foreach (char c in hash)
        {
            int hexValue = Convert.ToInt32(c.ToString(), 16);
            product *= (hexValue + 1);
        }

        return product;
    }
}