// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200031E")]
public class BotCullingState : BotData
{
    [Token(Token = "0x4001009")]
    [FieldOffset(Offset = "0x18")]
    private bool _shouldBeInvisible;

    [Token(Token = "0x400100A")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnShouldBeInvisibleChanged;

    [Token(Token = "0x170004A7")]
    public bool ShouldBeInvisible
    {
        [Token(Token = "0x6001409")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x06001409 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shouldBeInvisible;
        }
        [Token(Token = "0x600140A")]
        [Address(RVA = "0x8C1EE0", Offset = "0x8C08E0", VA = "0x1808C1EE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140A token=0x600140A RVA=0x8C1EE0"); }
    }

    [Token(Token = "0x1400002D")]
    public event Action OnShouldBeInvisibleChanged
    {
        [Token(Token = "0x600140B")]
        [Address(RVA = "0x8C1F10", Offset = "0x8C0910", VA = "0x1808C1F10")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140B token=0x600140B RVA=0x8C1F10"); }
        [Token(Token = "0x600140C")]
        [Address(RVA = "0x8C2000", Offset = "0x8C0A00", VA = "0x1808C2000")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140C token=0x600140C RVA=0x8C2000"); }
    }

    [Token(Token = "0x600140D")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotCullingState(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600140D token=0x600140D RVA=0x700780");
    }
}
