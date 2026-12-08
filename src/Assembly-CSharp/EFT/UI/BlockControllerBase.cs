// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003CA2")]
public abstract class BlockControllerBase : IDisposable
{
    [Token(Token = "0x401393C")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _blockKey;

    [Token(Token = "0x401393D")]
    [FieldOffset(Offset = "0x18")]
    private readonly string _blockReason;

    [Token(Token = "0x401393E")]
    [FieldOffset(Offset = "0x20")]
    protected readonly List<UiElementBlocker> Blockers;

    [Token(Token = "0x401393F")]
    [FieldOffset(Offset = "0x28")]
    protected readonly CompositeDisposable CompositeDisposable;

    [Token(Token = "0x60170D0")]
    [Address(RVA = "0x175AD20", Offset = "0x1759720", VA = "0x18175AD20")]
    public BlockControllerBase(string blockKey, string blockReason, CompositeDisposable dispose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D0 token=0x60170D0 RVA=0x175AD20");
    }

    [Token(Token = "0x60170D1")]
    [Address(RVA = "0x175AF20", Offset = "0x1759920", VA = "0x18175AF20")]
    public void AddBlocker(UiElementBlocker blocker, bool validate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D1 token=0x60170D1 RVA=0x175AF20");
    }

    [Token(Token = "0x60170D2")]
    [Address(RVA = "0x175B030", Offset = "0x1759A30", VA = "0x18175B030")]
    public void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D2 token=0x60170D2 RVA=0x175B030");
    }

    [Token(Token = "0x60170D3")]
    [Address(RVA = "0x175B1D0", Offset = "0x1759BD0", VA = "0x18175B1D0")]
    protected void Block(UiElementBlocker blocker, bool block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D3 token=0x60170D3 RVA=0x175B1D0");
    }

    [Token(Token = "0x60170D4")]
    protected abstract bool IsBlocking();

    [Token(Token = "0x60170D5")]
    [Address(RVA = "0x175B220", Offset = "0x1759C20", VA = "0x18175B220", Slot = "6")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060170D5 token=0x60170D5 RVA=0x175B220");
    }
}
