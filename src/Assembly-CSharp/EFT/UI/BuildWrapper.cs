// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using EFT.Builds;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003831")]
public abstract class BuildWrapper<TBuild> : BuildWrapper
    where TBuild : IBuild
{
    [Token(Token = "0x4012109")]
    [FieldOffset(Offset = "0x0")]
    public readonly TBuild Build;

    [Token(Token = "0x6015821")]
    protected BuildWrapper(TBuild build)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015821 token=0x6015821 RVA=unavailable");
    }
}

[Token(Token = "0x2003832")]
public abstract class BuildWrapper
{
    [Token(Token = "0x401210A")]
    [FieldOffset(Offset = "0x10")]
    private readonly BindableEvent<bool> _onSelect;

    [Token(Token = "0x401210B")]
    [FieldOffset(Offset = "0x18")]
    private readonly BindableEvent _onRemove;

    [Token(Token = "0x401210C")]
    [FieldOffset(Offset = "0x20")]
    private readonly BindableEvent _onEdit;

    [Token(Token = "0x401210D")]
    [FieldOffset(Offset = "0x28")]
    private readonly BindableEvent _onUpdateVisuals;

    [Token(Token = "0x401210E")]
    [FieldOffset(Offset = "0x30")]
    private bool _selected;

    [Token(Token = "0x170037FD")]
    public IBindableEvent<bool> OnSelect
    {
        [Token(Token = "0x6015822")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015822 token=0x6015822 RVA=0x747140"); }
    }

    [Token(Token = "0x170037FE")]
    public IBindableEvent OnRemove
    {
        [Token(Token = "0x6015823")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015823 token=0x6015823 RVA=0x765DD0"); }
    }

    [Token(Token = "0x170037FF")]
    public IBindableEvent OnEdit
    {
        [Token(Token = "0x6015824")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015824 token=0x6015824 RVA=0x710A10"); }
    }

    [Token(Token = "0x17003800")]
    public IBindableEvent OnUpdateVisuals
    {
        [Token(Token = "0x6015825")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015825 token=0x6015825 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17003801")]
    public bool Selected
    {
        [Token(Token = "0x6015826")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x06015826 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selected;
        }
        [Token(Token = "0x6015827")]
        [Address(RVA = "0x14F3A80", Offset = "0x14F2480", VA = "0x1814F3A80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015827 token=0x6015827 RVA=0x14F3A80"); }
    }

    [Token(Token = "0x6015828")]
    [Address(RVA = "0x14F3AF0", Offset = "0x14F24F0", VA = "0x1814F3AF0")]
    public void SetSelectSilently(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015828 token=0x6015828 RVA=0x14F3AF0");
    }

    [Token(Token = "0x6015829")]
    [Address(RVA = "0x14F3B30", Offset = "0x14F2530", VA = "0x1814F3B30")]
    public void Edit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015829 token=0x6015829 RVA=0x14F3B30");
    }

    [Token(Token = "0x601582A")]
    [Address(RVA = "0x14F3B70", Offset = "0x14F2570", VA = "0x1814F3B70")]
    public void Delete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582A token=0x601582A RVA=0x14F3B70");
    }

    [Token(Token = "0x601582B")]
    [Address(RVA = "0x14F3BB0", Offset = "0x14F25B0", VA = "0x1814F3BB0")]
    protected BuildWrapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601582B token=0x601582B RVA=0x14F3BB0");
    }
}
