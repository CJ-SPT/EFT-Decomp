// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003284")]
public sealed class BrowserVisibilityChangedEvent : BaseEvent
{
    [Token(Token = "0x401056F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsVisible__BackingField;

    [Token(Token = "0x1700313A")]
    public bool IsVisible
    {
        [Token(Token = "0x60132A6")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060132A6 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsVisible__BackingField;
        }
        [Token(Token = "0x60132A7")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060132A7 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsVisible__BackingField = value;
        }
    }

    [Token(Token = "0x60132A8")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(bool isVisible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A8 token=0x60132A8 RVA=0x121EF40");
    }

    [Token(Token = "0x60132A9")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A9 token=0x60132A9 RVA=0x8BC6C0");
    }

    [Token(Token = "0x60132AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BrowserVisibilityChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132AA token=0x60132AA RVA=0x6C2000");
    }
}
