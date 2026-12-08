// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200011F")]
public class CoverFindGraphFunc : CoverFindLibrary
{
    [Token(Token = "0x40006C6")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<int> _checked;

    [Token(Token = "0x40006C7")]
    [FieldOffset(Offset = "0x20")]
    private readonly NetCalcSortedList<GroupPointSearchData> _list;

    [Token(Token = "0x40006C8")]
    [FieldOffset(Offset = "0x28")]
    private bool _doFullLogs;

    [Token(Token = "0x40006C9")]
    [FieldOffset(Offset = "0x30")]
    private GroupPoint _safeCover;

    [Token(Token = "0x40006CA")]
    [FieldOffset(Offset = "0x38")]
    private float _lastPower;

    [Token(Token = "0x40006CB")]
    private const float BEST_SIDST = 49f;

    [Token(Token = "0x40006CC")]
    [FieldOffset(Offset = "0x40")]
    private StringBuilder _debugLogString;

    [Token(Token = "0x40006CD")]
    [FieldOffset(Offset = "0x48")]
    private int _iteration;

    [Token(Token = "0x6000761")]
    [Address(RVA = "0x1B4DEF0", Offset = "0x1B4C8F0", VA = "0x181B4DEF0")]
    public static GroupPoint GetStartPoint(ICoverSearchBot bot, Vector3 pos, out string replaceInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000761 token=0x6000761 RVA=0x1B4DEF0");
    }

    [Token(Token = "0x6000762")]
    [Address(RVA = "0x1B4E510", Offset = "0x1B4CF10", VA = "0x181B4E510")]
    public CustomNavigationPoint GetClosestPoint(
        BotOwner bot,
        Vector3 pos,
        bool noRestrictions,
        [CanBeNull] Func<GroupPoint, bool> goodFunc,
        bool printErrorLogsIfFail,
        int maxIterations = 1000
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000762 token=0x6000762 RVA=0x1B4E510");
    }

    [Token(Token = "0x6000763")]
    [Address(RVA = "0x1B4FAE0", Offset = "0x1B4E4E0", VA = "0x181B4FAE0")]
    public static GroupPoint FoundStartPointExtended(ICoverSearchBot bot, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000763 token=0x6000763 RVA=0x1B4FAE0");
    }

    [Token(Token = "0x6000764")]
    [Address(RVA = "0x1B4FF10", Offset = "0x1B4E910", VA = "0x181B4FF10")]
    private void SetLastDebug(Vector3 startPos, BotOwner bot, CustomNavigationPoint taken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000764 token=0x6000764 RVA=0x1B4FF10");
    }

    [Token(Token = "0x6000765")]
    [Address(RVA = "0x1B500E0", Offset = "0x1B4EAE0", VA = "0x181B500E0")]
    private GroupPointSearchData TryAdd(GroupPoint groupP, Vector3 targetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000765 token=0x6000765 RVA=0x1B500E0");
    }

    [Token(Token = "0x6000766")]
    [Address(RVA = "0x1B502F0", Offset = "0x1B4ECF0", VA = "0x181B502F0")]
    private void AddToLogs(string info, bool withLine = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000766 token=0x6000766 RVA=0x1B502F0");
    }

    [Token(Token = "0x6000767")]
    [Address(RVA = "0x1B50360", Offset = "0x1B4ED60", VA = "0x181B50360")]
    private bool CheckPointAndAddMore(
        BotOwner bot,
        Vector3 pos,
        bool noRestrictions,
        Func<GroupPoint, bool> goodFunc,
        GroupPoint curUsingPoint,
        int maxIterations,
        out CustomNavigationPoint customNavigationPoint,
        ref int deepCheck
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000767 token=0x6000767 RVA=0x1B50360");
    }

    [Token(Token = "0x6000768")]
    [Address(RVA = "0x1B50B40", Offset = "0x1B4F540", VA = "0x181B50B40")]
    public CoverFindGraphFunc()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000768 token=0x6000768 RVA=0x1B50B40");
    }
}
