// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000011")]
internal interface IConditionExecutor
{
	[Token(Token = "0x600002E")]
	bool CanExecute(JobContinuation continuation);

	[Token(Token = "0x600002F")]
	void Execute(ref JobContinuation continuation);
}
