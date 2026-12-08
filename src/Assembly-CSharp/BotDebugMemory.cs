// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200020E")]
public class BotDebugMemory
{
    [Token(Token = "0x40009E1")]
    [FieldOffset(Offset = "0x10")]
    public DebugCoversChecker DebugCoversChecker;

    [Token(Token = "0x40009E2")]
    [FieldOffset(Offset = "0x18")]
    public EditorsCoverPointDebugData EditorsCoverPointDebugData;

    [Token(Token = "0x40009E3")]
    [FieldOffset(Offset = "0x20")]
    private LastCoversSearchData _lastCoversSearchData;

    [Token(Token = "0x40009E4")]
    [FieldOffset(Offset = "0x28")]
    private readonly BotOwner _owner;

    [Token(Token = "0x40009E5")]
    [FieldOffset(Offset = "0x30")]
    private readonly HashSet<CoverPointSaveData> _searchBeforeHide;

    [Token(Token = "0x6000B6A")]
    [Address(RVA = "0x1FDE710", Offset = "0x1FDD110", VA = "0x181FDE710")]
    public BotDebugMemory(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6A token=0x6000B6A RVA=0x1FDE710");
    }

    [Token(Token = "0x6000B6B")]
    [Address(RVA = "0x1FDE830", Offset = "0x1FDD230", VA = "0x181FDE830")]
    public string GetLastNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6B token=0x6000B6B RVA=0x1FDE830");
    }

    [Token(Token = "0x6000B6C")]
    [Address(RVA = "0x1FDE870", Offset = "0x1FDD270", VA = "0x181FDE870")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6C token=0x6000B6C RVA=0x1FDE870");
    }

    [Token(Token = "0x6000B6D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Stuck(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6D token=0x6000B6D RVA=0x6C2000");
    }

    [Token(Token = "0x6000B6E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetLastSearch(HashSet<CustomNavigationPoint> nearGroups, Vector3 CenterPos, CustomNavigationPoint betterPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6E token=0x6000B6E RVA=0x6C2000");
    }

    [Token(Token = "0x6000B6F")]
    [Address(RVA = "0x1FDE970", Offset = "0x1FDD370", VA = "0x181FDE970")]
    public void TryDrawLastSearchData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6F token=0x6000B6F RVA=0x1FDE970");
    }

    [Token(Token = "0x6000B70")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetLastSearchBeforeHide(HashSet<CustomNavigationPoint> nearGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B70 token=0x6000B70 RVA=0x6C2000");
    }

    [Token(Token = "0x6000B71")]
    [Address(RVA = "0x1FDE9D0", Offset = "0x1FDD3D0", VA = "0x181FDE9D0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B71 token=0x6000B71 RVA=0x1FDE9D0");
    }
}
