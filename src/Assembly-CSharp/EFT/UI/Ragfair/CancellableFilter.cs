// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200402E")]
public sealed class CancellableFilter
{
    [Token(Token = "0x200402F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4014D4F")]
        [FieldOffset(Offset = "0x10")]
        public Action<CancellableFilter, bool> onCancel;

        [Token(Token = "0x4014D50")]
        [FieldOffset(Offset = "0x18")]
        public CancellableFilter _003C_003E4__this;

        [Token(Token = "0x60187A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187A1 token=0x60187A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60187A2")]
        [Address(RVA = "0x1934C20", Offset = "0x1933620", VA = "0x181934C20")]
        internal void _003C_002Ector_003Eb__0(bool arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187A2 token=0x60187A2 RVA=0x1934C20");
        }
    }

    [Token(Token = "0x4014D4B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x4014D4C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EFilterType Type__BackingField;

    [Token(Token = "0x4014D4D")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private readonly bool CanCancel__BackingField;

    [Token(Token = "0x4014D4E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly Action<bool> OnCancel__BackingField;

    [Token(Token = "0x17003D26")]
    public string Name
    {
        [Token(Token = "0x601879C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601879C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name__BackingField;
        }
    }

    [Token(Token = "0x17003D27")]
    public EFilterType Type
    {
        [Token(Token = "0x601879D")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601879D nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type__BackingField;
        }
    }

    [Token(Token = "0x17003D28")]
    public bool CanCancel
    {
        [Token(Token = "0x601879E")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601879E nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanCancel__BackingField;
        }
    }

    [Token(Token = "0x17003D29")]
    public Action<bool> OnCancel
    {
        [Token(Token = "0x601879F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601879F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OnCancel__BackingField;
        }
    }

    [Token(Token = "0x60187A0")]
    [Address(RVA = "0x1934A00", Offset = "0x1933400", VA = "0x181934A00")]
    public CancellableFilter(string name, EFilterType type, Action<CancellableFilter, bool> onCancel, bool canCancel = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060187A0 token=0x60187A0 RVA=0x1934A00");
    }
}
