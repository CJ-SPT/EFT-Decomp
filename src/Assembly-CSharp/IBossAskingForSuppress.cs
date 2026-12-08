// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003D8")]
public interface IBossAskingForSuppress
{
	[Token(Token = "0x6001A88")]
	bool WantSuppress();

	[Token(Token = "0x6001A89")]
	void SetWantSuppress();

	[Token(Token = "0x6001A8A")]
	void ReportEnemy(IPlayer enemy, Vector3 enemypos, EEnemyPartVisibleType visibleType);
}
