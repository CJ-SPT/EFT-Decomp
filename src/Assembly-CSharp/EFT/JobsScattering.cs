// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D58")]
public class JobsScattering
{
    [Token(Token = "0x400ABF5")]
    [FieldOffset(Offset = "0x10")]
    private int _countPerFrame;

    [Token(Token = "0x400ABF6")]
    [FieldOffset(Offset = "0x18")]
    private List<int> _queueOrder;

    [Token(Token = "0x400ABF7")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<int, int> _queueIndexes;

    [Token(Token = "0x400ABF8")]
    [FieldOffset(Offset = "0x28")]
    private int _currentStartIndex;

    [Token(Token = "0x400ABF9")]
    [FieldOffset(Offset = "0x2C")]
    private bool _autoUpdate;

    [Token(Token = "0x400ABFA")]
    [FieldOffset(Offset = "0x30")]
    private int _lastFrameNumber;

    [Token(Token = "0x17001CD0")]
    public int CountPerFrame
    {
        [Token(Token = "0x600C0F4")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600C0F4 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._countPerFrame;
        }
    }

    [Token(Token = "0x600C0F5")]
    [Address(RVA = "0x96A090", Offset = "0x968A90", VA = "0x18096A090")]
    public JobsScattering(int countPerFrame, int objectsCount = 0, bool autoUpdate = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0F5 token=0x600C0F5 RVA=0x96A090");
    }

    [Token(Token = "0x600C0F6")]
    [Address(RVA = "0x96A220", Offset = "0x968C20", VA = "0x18096A220")]
    private void Register(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0F6 token=0x600C0F6 RVA=0x96A220");
    }

    [Token(Token = "0x600C0F7")]
    [Address(RVA = "0x96A2C0", Offset = "0x968CC0", VA = "0x18096A2C0")]
    private void UpdateQueueIndexes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0F7 token=0x600C0F7 RVA=0x96A2C0");
    }

    [Token(Token = "0x600C0F8")]
    [Address(RVA = "0x96A3E0", Offset = "0x968DE0", VA = "0x18096A3E0")]
    private void Unregister(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0F8 token=0x600C0F8 RVA=0x96A3E0");
    }

    [Token(Token = "0x600C0F9")]
    [Address(RVA = "0x96A470", Offset = "0x968E70", VA = "0x18096A470")]
    public void Register(object someObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0F9 token=0x600C0F9 RVA=0x96A470");
    }

    [Token(Token = "0x600C0FA")]
    [Address(RVA = "0x96A540", Offset = "0x968F40", VA = "0x18096A540")]
    public void Unregister(object someObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FA token=0x600C0FA RVA=0x96A540");
    }

    [Token(Token = "0x600C0FB")]
    [Address(RVA = "0x96A600", Offset = "0x969000", VA = "0x18096A600")]
    public void FrameTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FB token=0x600C0FB RVA=0x96A600");
    }

    [Token(Token = "0x600C0FC")]
    [Address(RVA = "0x96A670", Offset = "0x969070", VA = "0x18096A670")]
    private void AutoFrameTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FC token=0x600C0FC RVA=0x96A670");
    }

    [Token(Token = "0x600C0FD")]
    [Address(RVA = "0x96A760", Offset = "0x969160", VA = "0x18096A760")]
    private bool IsMyTurn(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FD token=0x600C0FD RVA=0x96A760");
    }

    [Token(Token = "0x600C0FE")]
    [Address(RVA = "0x96A940", Offset = "0x969340", VA = "0x18096A940")]
    public bool IsMyTurn(object someObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FE token=0x600C0FE RVA=0x96A940");
    }

    [Token(Token = "0x600C0FF")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    public void SetCountPerFrame(int countPerFrame)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0FF token=0x600C0FF RVA=0x6C2010");
    }
}
