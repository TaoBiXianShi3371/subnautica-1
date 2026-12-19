namespace OggVorbisEncoder.Setup;

internal interface IMappingTemplate
{
	Mapping[] Mapping { get; }

	IResidueTemplate[] ResidueTemplate { get; }
}
