// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x20033EB")]
public interface ISaveStateStorage
{
	[Token(Token = "0x6013B15")]
	void SetVariableValue(DialogSetVariableAction.SaveStateData saveData);

	[Token(Token = "0x6013B16")]
	int GetVariableValue(MongoID variableId);
}
