using System.IO;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal class ContentReplacerFromAssets : IContentReplacer
{
	public AssetsFile file;

	public ContentReplacerFromAssets(AssetsFile file)
	{
		this.file = file;
	}

	public ContentReplacerFromAssets(AssetsFileInstance inst)
	{
		file = inst.file;
	}

	public void Write(AssetsFileWriter writer, bool finalWrite)
	{
		AssetsFileWriter writer2 = new AssetsFileWriter(new SegmentStream(writer.BaseStream, writer.Position));
		file.Write(writer2, -1L);
		writer.Position = writer.BaseStream.Length;
	}

	public bool HasPreview()
	{
		return false;
	}

	public Stream GetPreviewStream()
	{
		return null;
	}

	public ContentReplacerType GetReplacerType()
	{
		return ContentReplacerType.AddOrModify;
	}

	public long GetSize()
	{
		long num = 0L;
		num += file.Header.GetSize();
		num += file.Metadata.GetSize(file.Header.Version);
		num = ((num >= 4096) ? (num + 16) : 4096);
		foreach (AssetFileInfo assetInfo in file.Metadata.AssetInfos)
		{
			if (assetInfo.Replacer != null)
			{
				if (assetInfo.Replacer.HasPreview())
				{
					num += assetInfo.Replacer.GetPreviewStream().Length;
				}
				else
				{
					using AssetsFileWriter assetsFileWriter = new AssetsFileWriter(new MemoryStream());
					assetInfo.Replacer.Write(assetsFileWriter, finalWrite: false);
					num += assetsFileWriter.BaseStream.Length;
				}
			}
			else
			{
				num += assetInfo.ByteSize;
			}
			num = (num + 7) & -8;
		}
		return 0L;
	}
}
