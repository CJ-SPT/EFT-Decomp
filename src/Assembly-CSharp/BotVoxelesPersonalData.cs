// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200027D")]
public class BotVoxelesPersonalData : BotData
{
    [Token(Token = "0x4000CDA")]
    [FieldOffset(Offset = "0x18")]
    private List<CustomNavigationPoint> _allPoints;

    [Token(Token = "0x4000CDB")]
    [FieldOffset(Offset = "0x20")]
    private AICoversData _data;

    [Token(Token = "0x4000CDC")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private NavGraphVoxelSimple CurVoxel__BackingField;

    [Token(Token = "0x4000CDD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action<NavGraphVoxelSimple> m_OnVoxelChange;

    [Token(Token = "0x170003BF")]
    public int MaxX
    {
        [Token(Token = "0x6000E5D")]
        [Address(RVA = "0x2166860", Offset = "0x2165260", VA = "0x182166860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E5D token=0x6000E5D RVA=0x2166860"); }
    }

    [Token(Token = "0x170003C0")]
    public int MaxY
    {
        [Token(Token = "0x6000E5E")]
        [Address(RVA = "0x2166890", Offset = "0x2165290", VA = "0x182166890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E5E token=0x6000E5E RVA=0x2166890"); }
    }

    [Token(Token = "0x170003C1")]
    public int MaxZ
    {
        [Token(Token = "0x6000E5F")]
        [Address(RVA = "0x21668C0", Offset = "0x21652C0", VA = "0x1821668C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E5F token=0x6000E5F RVA=0x21668C0"); }
    }

    [Token(Token = "0x170003C2")]
    public Vector3 _min
    {
        [Token(Token = "0x6000E60")]
        [Address(RVA = "0x21668F0", Offset = "0x21652F0", VA = "0x1821668F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E60 token=0x6000E60 RVA=0x21668F0"); }
    }

    [Token(Token = "0x170003C3")]
    public NavGraphVoxelSimple CurVoxel
    {
        [Token(Token = "0x6000E61")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000E61 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurVoxel__BackingField;
        }
        [Token(Token = "0x6000E62")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E62 token=0x6000E62 RVA=0x7246B0"); }
    }

    [Token(Token = "0x1400000F")]
    public event Action<NavGraphVoxelSimple> OnVoxelChange
    {
        [Token(Token = "0x6000E63")]
        [Address(RVA = "0x2166930", Offset = "0x2165330", VA = "0x182166930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E63 token=0x6000E63 RVA=0x2166930"); }
        [Token(Token = "0x6000E64")]
        [Address(RVA = "0x2166A40", Offset = "0x2165440", VA = "0x182166A40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E64 token=0x6000E64 RVA=0x2166A40"); }
    }

    [Token(Token = "0x6000E65")]
    [Address(RVA = "0x2166B50", Offset = "0x2165550", VA = "0x182166B50")]
    public BotVoxelesPersonalData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E65 token=0x6000E65 RVA=0x2166B50");
    }

    [Token(Token = "0x6000E66")]
    [Address(RVA = "0x2166C70", Offset = "0x2165670", VA = "0x182166C70")]
    public List<CustomNavigationPoint> Points(Func<CustomNavigationPoint, bool> func)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E66 token=0x6000E66 RVA=0x2166C70");
    }

    [Token(Token = "0x6000E67")]
    [Address(RVA = "0x2166D40", Offset = "0x2165740", VA = "0x182166D40")]
    public void Activate(AICoversData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E67 token=0x6000E67 RVA=0x2166D40");
    }

    [Token(Token = "0x6000E68")]
    [Address(RVA = "0x2166FA0", Offset = "0x21659A0", VA = "0x182166FA0")]
    public int GetLastConnectionId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E68 token=0x6000E68 RVA=0x2166FA0");
    }

    [Token(Token = "0x6000E69")]
    [Address(RVA = "0x2167020", Offset = "0x2165A20", VA = "0x182167020")]
    public NavGraphVoxelSimple GetVoxelSafe(Vector3 pos, bool withLogs = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E69 token=0x6000E69 RVA=0x2167020");
    }

    [Token(Token = "0x6000E6A")]
    [Address(RVA = "0x2167FB0", Offset = "0x21669B0", VA = "0x182167FB0")]
    public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int rad, bool onlyWithPoints)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6A token=0x6000E6A RVA=0x2167FB0");
    }

    [Token(Token = "0x6000E6B")]
    [Address(RVA = "0x2168120", Offset = "0x2166B20", VA = "0x182168120")]
    public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6B token=0x6000E6B RVA=0x2168120");
    }

    [Token(Token = "0x6000E6C")]
    [Address(RVA = "0x2168320", Offset = "0x2166D20", VA = "0x182168320")]
    public void SetCurrectVoxel(NavGraphVoxelSimple prevVoxel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6C token=0x6000E6C RVA=0x2168320");
    }

    [Token(Token = "0x6000E6D")]
    [Address(RVA = "0x2168390", Offset = "0x2166D90", VA = "0x182168390")]
    public NavGraphVoxelSimple GetVoxelSafeByIndex(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E6D token=0x6000E6D RVA=0x2168390");
    }
}
