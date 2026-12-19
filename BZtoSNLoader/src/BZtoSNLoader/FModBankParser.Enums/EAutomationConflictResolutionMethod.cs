namespace FModBankParser.Enums;

internal enum EAutomationConflictResolutionMethod : uint
{
	Resolution_LeastValue,
	Resolution_GreatestValue,
	Resolution_Additive,
	Resolution_Average,
	Resolution_Multiply,
	Resolution_Override,
	Resolution_Undefined,
	Resolution_Max
}
