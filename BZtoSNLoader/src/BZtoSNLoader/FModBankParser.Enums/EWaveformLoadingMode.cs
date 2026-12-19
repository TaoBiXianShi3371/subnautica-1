namespace FModBankParser.Enums;

internal enum EWaveformLoadingMode : uint
{
	WaveformLoadingMode_LoadInMemory,
	WaveformLoadingMode_DecompressInMemory,
	WaveformLoadingMode_StreamFromDisk,
	WaveformLoadingMode_Undefined,
	WaveformLoadingMode_Max
}
