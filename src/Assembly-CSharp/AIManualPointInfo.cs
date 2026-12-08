// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200024E")]
public class AIManualPointInfo : MonoBehaviour
{
    [Token(Token = "0x4000BF0")]
    public const int MANUAL_ZONE_START_ID = 100000;

    [Token(Token = "0x4000BF1")]
    [FieldOffset(Offset = "0x20")]
    public bool _alwaysDraw;

    [Token(Token = "0x4000BF2")]
    [FieldOffset(Offset = "0x21")]
    public bool DrawWithEdges;

    [Token(Token = "0x4000BF3")]
    [FieldOffset(Offset = "0x22")]
    public bool DrawWithCore;

    [Token(Token = "0x4000BF4")]
    [FieldOffset(Offset = "0x24")]
    public float MinDefenceLevelToDraw;

    [Token(Token = "0x4000BF5")]
    [FieldOffset(Offset = "0x28")]
    public BoxCollider[] ExcludableColliders;

    [Token(Token = "0x4000BF6")]
    [FieldOffset(Offset = "0x30")]
    public List<GroupPoint> Points;

    [Token(Token = "0x6000D1E")]
    [Address(RVA = "0x214A210", Offset = "0x2148C10", VA = "0x18214A210")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1E token=0x6000D1E RVA=0x214A210");
    }

    [Token(Token = "0x6000D1F")]
    [Address(RVA = "0x214A310", Offset = "0x2148D10", VA = "0x18214A310")]
    public void Add(GroupPoint c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1F token=0x6000D1F RVA=0x214A310");
    }

    [Token(Token = "0x6000D20")]
    [Address(RVA = "0x214A210", Offset = "0x2148C10", VA = "0x18214A210")]
    public void SetCllidersToTrigers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D20 token=0x6000D20 RVA=0x214A210");
    }

    [Token(Token = "0x6000D21")]
    [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
    public void SetAlwaysDraw(bool alwaysDraw)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D21 token=0x6000D21 RVA=0x6C3760");
    }

    [Token(Token = "0x6000D22")]
    public void RemoveByExcutableColiders<T>(List<T> coreList, BoxCollider[] colliders)
        where T : IPositionPoint
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D22 token=0x6000D22 RVA=unavailable");
    }

    [Token(Token = "0x6000D23")]
    [Address(RVA = "0x214A390", Offset = "0x2148D90", VA = "0x18214A390")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D23 token=0x6000D23 RVA=0x214A390");
    }

    [Token(Token = "0x6000D24")]
    [Address(RVA = "0x214A3A0", Offset = "0x2148DA0", VA = "0x18214A3A0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D24 token=0x6000D24 RVA=0x214A3A0");
    }

    [Token(Token = "0x6000D25")]
    [Address(RVA = "0x214A3B0", Offset = "0x2148DB0", VA = "0x18214A3B0")]
    private void DrawPoitns()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D25 token=0x6000D25 RVA=0x214A3B0");
    }

    [Token(Token = "0x6000D26")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CheckAllPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D26 token=0x6000D26 RVA=0x6C2000");
    }

    [Token(Token = "0x6000D27")]
    [Address(RVA = "0x214A5C0", Offset = "0x2148FC0", VA = "0x18214A5C0")]
    private void MergedLists(List<GroupPoint> coreList, List<GroupPoint> mergedList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D27 token=0x6000D27 RVA=0x214A5C0");
    }

    [Token(Token = "0x6000D28")]
    [Address(RVA = "0x214AAE0", Offset = "0x21494E0", VA = "0x18214AAE0")]
    private void Optimize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D28 token=0x6000D28 RVA=0x214AAE0");
    }

    [Token(Token = "0x6000D29")]
    [Address(RVA = "0x214AE00", Offset = "0x2149800", VA = "0x18214AE00")]
    public AIManualPointInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D29 token=0x6000D29 RVA=0x214AE00");
    }
}
