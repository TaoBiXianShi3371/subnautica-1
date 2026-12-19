using System.IO;

namespace AssetsTools.NET;

internal interface IContentReplacer
{
	void Write(AssetsFileWriter writer, bool finalWrite);

	bool HasPreview();

	Stream GetPreviewStream();

	ContentReplacerType GetReplacerType();

	long GetSize();
}
