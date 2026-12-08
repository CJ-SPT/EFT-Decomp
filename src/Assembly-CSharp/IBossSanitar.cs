// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002EC")]
public interface IBossSanitar
{
    [Token(Token = "0x1700044C")]
    bool EnoughtHaveGoodCovers
    {
        [Token(Token = "0x60011F6")]
        get;
    }

    [Token(Token = "0x1700044D")]
    Vector3? PointForBoss
    {
        [Token(Token = "0x60011F7")]
        get;
    }

    [Token(Token = "0x60011F8")]
    bool CanStartUseStimulator();

    [Token(Token = "0x60011F9")]
    void SetFightPosition(bool b, BotOwner owner);

    [Token(Token = "0x60011FA")]
    void SomebodyUseStimulator();

    [Token(Token = "0x60011FB")]
    void WantAskHeal(BotOwner owner);
}
