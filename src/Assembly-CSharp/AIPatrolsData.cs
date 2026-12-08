// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

[Token(Token = "0x200026A")]
public class AIPatrolsData : MonoBehaviour
{
    [Token(Token = "0x4000C88")]
    [FieldOffset(Offset = "0x20")]
    public List<AILootPoint> ContainerLootPoints;

    [Token(Token = "0x4000C89")]
    [FieldOffset(Offset = "0x28")]
    public List<AILootPoint> SimpleLootPoints;

    [Token(Token = "0x4000C8A")]
    [FieldOffset(Offset = "0x30")]
    public List<AILootPointsCluster> LootPointClusters;

    [Token(Token = "0x4000C8B")]
    [FieldOffset(Offset = "0x38")]
    public float LootClusterRadius;

    [Token(Token = "0x4000C8C")]
    [FieldOffset(Offset = "0x3C")]
    public int MinLootPointsInCluster;

    [Token(Token = "0x4000C8D")]
    [FieldOffset(Offset = "0x40")]
    public int MinClusterLootScore;

    [Token(Token = "0x4000C8E")]
    [FieldOffset(Offset = "0x48")]
    public List<AIExfiltrationPoint> ExfiltrationPoints;

    [Token(Token = "0x4000C8F")]
    [FieldOffset(Offset = "0x50")]
    public bool DrawAlways;

    [Token(Token = "0x4000C90")]
    [FieldOffset(Offset = "0x51")]
    public bool UseDrawIndex;

    [Token(Token = "0x6000E0C")]
    [Address(RVA = "0x215C840", Offset = "0x215B240", VA = "0x18215C840")]
    public void Restore(AICorePointHolder coresHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0C token=0x6000E0C RVA=0x215C840");
    }

    [Token(Token = "0x6000E0D")]
    [Address(RVA = "0x215CEE0", Offset = "0x215B8E0", VA = "0x18215CEE0")]
    public void RestoreLoot(LootData lootData, IEnumerable<LootableContainer> containers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0D token=0x6000E0D RVA=0x215CEE0");
    }

    [Token(Token = "0x6000E0E")]
    [Address(RVA = "0x215D2F0", Offset = "0x215BCF0", VA = "0x18215D2F0")]
    private void DrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0E token=0x6000E0E RVA=0x215D2F0");
    }

    [Token(Token = "0x6000E0F")]
    [Address(RVA = "0x215D600", Offset = "0x215C000", VA = "0x18215D600")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0F token=0x6000E0F RVA=0x215D600");
    }

    [Token(Token = "0x6000E10")]
    [Address(RVA = "0x215D610", Offset = "0x215C010", VA = "0x18215D610")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E10 token=0x6000E10 RVA=0x215D610");
    }

    [Token(Token = "0x6000E11")]
    [Address(RVA = "0x215D810", Offset = "0x215C210", VA = "0x18215D810")]
    public AIPatrolsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E11 token=0x6000E11 RVA=0x215D810");
    }
}
