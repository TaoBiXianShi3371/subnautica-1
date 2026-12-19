#define DEBUG
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace FModBankParser.Extensions;

internal static class FModBankMerger
{
	private const string BankSuffix = ".bank";

	private const string StreamsSuffix = ".streams.bank";

	private const string AssetsSuffix = ".assets.bank";

	internal static List<FModReader> MergeBanks(string folderPath, byte[]? encryptionKey = null)
	{
		string[] files = Directory.GetFiles(folderPath, "*.bank", SearchOption.AllDirectories);
		if (files.Length == 0)
		{
			return new List<FModReader>();
		}
		IEnumerable<IGrouping<string, string>> enumerable = from f in files
			group f by Path.GetDirectoryName(f) ?? "";
		List<FModReader> list = new List<FModReader>();
		foreach (IGrouping<string, string> item in enumerable)
		{
			Dictionary<string, string[]> dictionary = (from f in item
				group f by Path.GetFileName(f).Replace(".streams.bank", "").Replace(".assets.bank", "")
					.Replace(".bank", "")).ToDictionary((IGrouping<string, string> g) => g.Key, (IGrouping<string, string> g) => g.ToArray());
			foreach (KeyValuePair<string, string[]> item2 in dictionary)
			{
				item2.Deconstruct(out var key, out var value);
				string bankName = key;
				string[] array = value;
				FModReader fModReader = null;
				string[] array2 = array;
				foreach (string text in array2)
				{
					using BinaryReader ar = new BinaryReader(File.OpenRead(text));
					Debug.WriteLine(text);
					FModReader fModReader2 = new FModReader(ar, bankName, encryptionKey);
					if (fModReader == null)
					{
						fModReader = fModReader2;
					}
					if (fModReader != fModReader2)
					{
						fModReader.Merge(fModReader2);
					}
				}
				if (fModReader != null)
				{
					list.Add(fModReader);
				}
			}
		}
		return list;
	}
}
