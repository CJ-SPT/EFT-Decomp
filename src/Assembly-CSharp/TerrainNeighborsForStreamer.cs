// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EF1")]
[RequireComponent(typeof(Terrain))]
public class TerrainNeighborsForStreamer : MonoBehaviour
{
    [Token(Token = "0x4005CB4")]
    [FieldOffset(Offset = "0x20")]
    public int X;

    [Token(Token = "0x4005CB5")]
    [FieldOffset(Offset = "0x24")]
    public int Y;

    [Token(Token = "0x4005CB6")]
    [FieldOffset(Offset = "0x28")]
    public int ArrayWidth;

    [Token(Token = "0x4005CB7")]
    [FieldOffset(Offset = "0x2C")]
    public int ArrayHeight;

    [Token(Token = "0x4005CB8")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Terrain Left__BackingField;

    [Token(Token = "0x4005CB9")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Terrain Right__BackingField;

    [Token(Token = "0x4005CBA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Terrain Top__BackingField;

    [Token(Token = "0x4005CBB")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Terrain Bottom__BackingField;

    [Token(Token = "0x4005CBC")]
    [FieldOffset(Offset = "0x50")]
    private Terrain _terrain;

    [Token(Token = "0x4005CBD")]
    [FieldOffset(Offset = "0x0")]
    private static TerrainNeighborsForStreamer[,] _array;

    [Token(Token = "0x17000FB7")]
    public Terrain Left
    {
        [Token(Token = "0x600659A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x0600659A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Left__BackingField;
        }
        [Token(Token = "0x6006599")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006599 token=0x6006599 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17000FB8")]
    public Terrain Right
    {
        [Token(Token = "0x600659C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x0600659C nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Right__BackingField;
        }
        [Token(Token = "0x600659B")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600659B token=0x600659B RVA=0x72C160"); }
    }

    [Token(Token = "0x17000FB9")]
    public Terrain Top
    {
        [Token(Token = "0x600659E")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x0600659E nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Top__BackingField;
        }
        [Token(Token = "0x600659D")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600659D token=0x600659D RVA=0x7397B0"); }
    }

    [Token(Token = "0x17000FBA")]
    public Terrain Bottom
    {
        [Token(Token = "0x60065A0")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        private get
        {
            // Reimplemented token=0x060065A0 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Bottom__BackingField;
        }
        [Token(Token = "0x600659F")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600659F token=0x600659F RVA=0x718790"); }
    }

    [Token(Token = "0x60065A1")]
    [Address(RVA = "0x2093A10", Offset = "0x2092410", VA = "0x182093A10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A1 token=0x60065A1 RVA=0x2093A10");
    }

    [Token(Token = "0x60065A2")]
    [Address(RVA = "0x2093B80", Offset = "0x2092580", VA = "0x182093B80")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A2 token=0x60065A2 RVA=0x2093B80");
    }

    [Token(Token = "0x60065A3")]
    [Address(RVA = "0x2093B90", Offset = "0x2092590", VA = "0x182093B90")]
    private void ProcessNeighbors(bool remove)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A3 token=0x60065A3 RVA=0x2093B90");
    }

    [Token(Token = "0x60065A4")]
    [Address(RVA = "0x2094280", Offset = "0x2092C80", VA = "0x182094280")]
    private TerrainNeighborsForStreamer GetNeighbor(int x, int y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A4 token=0x60065A4 RVA=0x2094280");
    }

    [Token(Token = "0x60065A5")]
    [Address(RVA = "0x2094330", Offset = "0x2092D30", VA = "0x182094330")]
    public void UpdateNeighbors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A5 token=0x60065A5 RVA=0x2094330");
    }

    [Token(Token = "0x60065A6")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TerrainNeighborsForStreamer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060065A6 token=0x60065A6 RVA=0x6C3700");
    }
}
