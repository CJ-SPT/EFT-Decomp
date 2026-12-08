// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B0C")]
public interface IKnifeController : IWeaponController, IHandsController, ICompassController
{
    [Token(Token = "0x17001AB5")]
    KnifeComponent Knife
    {
        [Token(Token = "0x600B1BC")]
        get;
    }

    [Token(Token = "0x17001AB6")]
    Action ComboPlanning
    {
        [Token(Token = "0x600B1BD")]
        get;
        [Token(Token = "0x600B1BE")]
        set;
    }

    [Token(Token = "0x17001AB7")]
    Action OnAttackEnd
    {
        [Token(Token = "0x600B1BF")]
        get;
        [Token(Token = "0x600B1C0")]
        set;
    }

    [Token(Token = "0x600B1C1")]
    void ExamineWeapon();

    [Token(Token = "0x600B1C2")]
    bool MakeKnifeKick();

    [Token(Token = "0x600B1C3")]
    bool MakeAlternativeKick();

    [Token(Token = "0x600B1C4")]
    void BrakeCombo();

    [Token(Token = "0x600B1C5")]
    void ContinueCombo();

    [Token(Token = "0x600B1C6")]
    void SetBotParameters();
}
