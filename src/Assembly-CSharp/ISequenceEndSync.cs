// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000B0C")]
public interface ISequenceEndSync
{
	[Token(Token = "0x6004E1F")]
	void ReportSequenceEnd(double dspEndTime, AudioEventType eventType);

	[Token(Token = "0x6004E20")]
	void ReportSequenceBusyUntil(double dspEndTime, AudioEventType eventType);
}
