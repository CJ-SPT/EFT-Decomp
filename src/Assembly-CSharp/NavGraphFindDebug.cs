// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000148")]
public class NavGraphFindDebug
{
    [Token(Token = "0x400079C")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 CenterPosition;

    [Token(Token = "0x400079D")]
    [FieldOffset(Offset = "0x1C")]
    public int StartPoint;

    [Token(Token = "0x400079E")]
    [FieldOffset(Offset = "0x20")]
    public CoverShootType ShootType;

    [Token(Token = "0x400079F")]
    [FieldOffset(Offset = "0x24")]
    public int BotId;

    [Token(Token = "0x40007A0")]
    [FieldOffset(Offset = "0x28")]
    public List<NavGraphFindDebugStepInfo> StepsInfo;

    [Token(Token = "0x40007A1")]
    [FieldOffset(Offset = "0x30")]
    public string EndInfo;

    [Token(Token = "0x40007A2")]
    [FieldOffset(Offset = "0x38")]
    public string ZoneName;

    [Token(Token = "0x40007A3")]
    [FieldOffset(Offset = "0x40")]
    public NavGraphEditorPoint[] ResultWay;

    [Token(Token = "0x40007A4")]
    [FieldOffset(Offset = "0x48")]
    public int[] ResultWayIds;

    [Token(Token = "0x40007A5")]
    [FieldOffset(Offset = "0x50")]
    private int _step;

    [Token(Token = "0x40007A6")]
    [FieldOffset(Offset = "0x58")]
    private readonly HashSet<int> _collectedSteps;

    [Token(Token = "0x40007A7")]
    [FieldOffset(Offset = "0x60")]
    private NavGraphFindDebugStepInfo _cur;

    [Token(Token = "0x6000846")]
    [Address(RVA = "0x1B621D0", Offset = "0x1B60BD0", VA = "0x181B621D0")]
    public NavGraphFindDebug(int botId, string zoneName, CoverShootType shootType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000846 token=0x6000846 RVA=0x1B621D0");
    }

    [Token(Token = "0x6000847")]
    [Address(RVA = "0x1B62460", Offset = "0x1B60E60", VA = "0x181B62460")]
    public void Step(float rad, int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000847 token=0x6000847 RVA=0x1B62460");
    }

    [Token(Token = "0x6000848")]
    [Address(RVA = "0x1B625C0", Offset = "0x1B60FC0", VA = "0x181B625C0")]
    public void AddInfo(int id, ENavGraphFindRemoveCause cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000848 token=0x6000848 RVA=0x1B625C0");
    }

    [Token(Token = "0x6000849")]
    [Address(RVA = "0x1B62670", Offset = "0x1B61070", VA = "0x181B62670")]
    public void PrintLogs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000849 token=0x6000849 RVA=0x1B62670");
    }

    [Token(Token = "0x600084A")]
    [Address(RVA = "0x1B62CB0", Offset = "0x1B616B0", VA = "0x181B62CB0")]
    public void DrawGizmos(int stepConstrain, float radiusConstrain, NavGraphContainer container, int coverSelectId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084A token=0x600084A RVA=0x1B62CB0");
    }

    [Token(Token = "0x600084B")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public void BadSearch(string whileEnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084B token=0x600084B RVA=0x7D5EE0");
    }

    [Token(Token = "0x600084C")]
    [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
    public void AddResult(NavGraphEditorPoint[] way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084C token=0x600084C RVA=0x7397B0");
    }

    [Token(Token = "0x600084D")]
    [Address(RVA = "0x1B62E90", Offset = "0x1B61890", VA = "0x181B62E90")]
    public bool TryRefreshIdsToPoints(out NavGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084D token=0x600084D RVA=0x1B62E90");
    }

    [Token(Token = "0x600084E")]
    [Address(RVA = "0x1B63120", Offset = "0x1B61B20", VA = "0x181B63120")]
    public void AddPath(int nextWayPathId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084E token=0x600084E RVA=0x1B63120");
    }
}
