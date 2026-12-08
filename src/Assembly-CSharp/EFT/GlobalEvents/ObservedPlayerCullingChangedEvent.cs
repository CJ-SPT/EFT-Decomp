// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032B0")]
public class ObservedPlayerCullingChangedEvent : BaseEvent
{
    [Token(Token = "0x40105BC")]
    [FieldOffset(Offset = "0x18")]
    private string _profileID;

    [Token(Token = "0x40105BD")]
    [FieldOffset(Offset = "0x20")]
    private bool _isVisible;

    [Token(Token = "0x1700315C")]
    public string ProfileId
    {
        [Token(Token = "0x6013364")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06013364 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profileID;
        }
    }

    [Token(Token = "0x1700315D")]
    public bool IsVisible
    {
        [Token(Token = "0x6013365")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06013365 nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isVisible;
        }
    }

    [Token(Token = "0x6013366")]
    [Address(RVA = "0x12221C0", Offset = "0x1220BC0", VA = "0x1812221C0")]
    public void Invoke(string victimProfileId, bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013366 token=0x6013366 RVA=0x12221C0");
    }

    [Token(Token = "0x6013367")]
    [Address(RVA = "0x1222150", Offset = "0x1220B50", VA = "0x181222150", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013367 token=0x6013367 RVA=0x1222150");
    }

    [Token(Token = "0x6013368")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObservedPlayerCullingChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013368 token=0x6013368 RVA=0x6C2000");
    }
}
