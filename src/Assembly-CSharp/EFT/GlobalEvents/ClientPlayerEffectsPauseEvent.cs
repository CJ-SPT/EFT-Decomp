// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328F")]
public class ClientPlayerEffectsPauseEvent : BaseEvent
{
    [Token(Token = "0x4010586")]
    [FieldOffset(Offset = "0x18")]
    private bool _isPaused;

    [Token(Token = "0x4010587")]
    [FieldOffset(Offset = "0x20")]
    private string _playerProfileID;

    [Token(Token = "0x17003145")]
    public bool IsPaused
    {
        [Token(Token = "0x60132E6")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x060132E6 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._isPaused;
        }
    }

    [Token(Token = "0x17003146")]
    public string PlayerProfileID
    {
        [Token(Token = "0x60132E7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060132E7 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playerProfileID;
        }
    }

    [Token(Token = "0x60132E8")]
    [Address(RVA = "0x121FC80", Offset = "0x121E680", VA = "0x18121FC80")]
    public void Invoke(string playerProfileID, bool isPaused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E8 token=0x60132E8 RVA=0x121FC80");
    }

    [Token(Token = "0x60132E9")]
    [Address(RVA = "0x121FCE0", Offset = "0x121E6E0", VA = "0x18121FCE0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E9 token=0x60132E9 RVA=0x121FCE0");
    }

    [Token(Token = "0x60132EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClientPlayerEffectsPauseEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132EA token=0x60132EA RVA=0x6C2000");
    }
}
