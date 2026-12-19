#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using FModBankParser.Extensions;
using FModBankParser.Metadata;
using FModBankParser.Objects;
using Fmod5Sharp.FmodTypes;

namespace FModBankParser;

internal class FModBankParser
{
	public class AudioExportResult
	{
		public int FilesExported { get; init; }

		public bool Success => FilesExported > 0;
	}

	public static FModReader LoadSoundBank(FileInfo bankPath, byte[]? encryptionKey = null)
	{
		if (!bankPath.Exists)
		{
			throw new ArgumentException("Soundbank path cannot be null or empty.", "bankPath");
		}
		using BinaryReader ar = new BinaryReader(File.OpenRead(bankPath.FullName));
		return new FModReader(ar, bankPath.Name, encryptionKey);
	}

	public static IEnumerable<FModReader> LoadSoundBanks(DirectoryInfo directoryPath, byte[]? encryptionKey = null)
	{
		if (!directoryPath.Exists)
		{
			throw new ArgumentException("Directory path cannot be null or empty.", "directoryPath");
		}
		return FModBankMerger.MergeBanks(directoryPath.FullName, encryptionKey);
	}

	public static Dictionary<FModGuid, List<FmodSample>> ResolveAudioEvents(FModReader fmodReader)
	{
		Dictionary<FModGuid, List<FmodSample>> dictionary = EventNodesResolver.ResolveAudioEvents(fmodReader);
		EventNodesResolver.PrintMissingSamples(fmodReader, dictionary);
		return dictionary;
	}

	public static AudioExportResult ExportAudio(FModReader reader, DirectoryInfo outputDirectory, bool overwrite = true)
	{
		BackportFixes.ThrowIfNull(reader);
		if (reader.SoundBankData == null || reader.SoundBankData.Count == 0)
		{
			return new AudioExportResult
			{
				FilesExported = 0
			};
		}
		int num = 0;
		outputDirectory.Create();
		foreach (FmodSoundBank soundBankDatum in reader.SoundBankData)
		{
			if (soundBankDatum.Samples == null || soundBankDatum.Samples.Count == 0)
			{
				continue;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(outputDirectory.FullName, reader.BankName));
			directoryInfo.Create();
			for (int i = 0; i < soundBankDatum.Samples.Count; i++)
			{
				FmodSample fmodSample = soundBankDatum.Samples[i];
				string text = fmodSample.Name;
				if (string.IsNullOrWhiteSpace(text))
				{
					SoundTable? soundTable = reader.SoundTable;
					text = ((soundTable != null && soundTable.TryGetKeyByIndex(i, out var key)) ? $"Sample_{i}_hash_{key:X16}" : $"Sample_{i}");
				}
				if (!fmodSample.RebuildAsStandardFileFormat(out byte[] data, out string fileExtension) || data == null || data.Length <= 0)
				{
					Debug.WriteLine("Failed to rebuild sample '" + text + "' in " + reader.BankName);
					continue;
				}
				FileInfo fileInfo = new FileInfo(Path.Combine(directoryInfo.FullName, text + "." + fileExtension));
				if (overwrite || !fileInfo.Exists)
				{
					File.WriteAllBytes(fileInfo.FullName, data);
					num++;
				}
			}
		}
		return new AudioExportResult
		{
			FilesExported = num
		};
	}
}
