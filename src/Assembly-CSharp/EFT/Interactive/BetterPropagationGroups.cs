// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035DC")]
public class BetterPropagationGroups : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20035DD")]
    public class Volumes
    {
        [Token(Token = "0x40113F0")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 Area;

        [Token(Token = "0x40113F1")]
        [FieldOffset(Offset = "0x20")]
        public BetterPropagationVolume[] PropagationVolumes;

        [Token(Token = "0x6014ADA")]
        [Address(RVA = "0x13C2F60", Offset = "0x13C1960", VA = "0x1813C2F60")]
        public bool Contains2dPoint(Vector3 position)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADA token=0x6014ADA RVA=0x13C2F60");
        }

        [Token(Token = "0x6014ADB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Volumes()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADB token=0x6014ADB RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20035DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113F2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113F3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BetterPropagationVolume, float> _003C_003E9__5_0;

        [Token(Token = "0x6014ADC")]
        [Address(RVA = "0x13C2F90", Offset = "0x13C1990", VA = "0x1813C2F90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADC token=0x6014ADC RVA=0x13C2F90");
        }

        [Token(Token = "0x6014ADD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADD token=0x6014ADD RVA=0x6C2000");
        }

        [Token(Token = "0x6014ADE")]
        [Address(RVA = "0x13C3030", Offset = "0x13C1A30", VA = "0x1813C3030")]
        internal float _003CCollectVolumes_003Eb__5_0(BetterPropagationVolume v)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ADE token=0x6014ADE RVA=0x13C3030");
        }
    }

    [Token(Token = "0x40113EE")]
    [FieldOffset(Offset = "0x20")]
    [Header("Keep Area size: X < Z and Y < W")]
    public Volumes[] Groups;

    [Token(Token = "0x40113EF")]
    [FieldOffset(Offset = "0x28")]
    private List<BetterPropagationVolume> _searchList;

    [Token(Token = "0x6014AD6")]
    [Address(RVA = "0x13C21C0", Offset = "0x13C0BC0", VA = "0x1813C21C0")]
    public void GetVolumes(Vector3 position, in List<BetterPropagationVolume> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD6 token=0x6014AD6 RVA=0x13C21C0");
    }

    [Token(Token = "0x6014AD7")]
    [Address(RVA = "0x13C2400", Offset = "0x13C0E00", VA = "0x1813C2400")]
    public List<BetterPropagationVolume> GetIsolatedVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD7 token=0x6014AD7 RVA=0x13C2400");
    }

    [Token(Token = "0x6014AD8")]
    [Address(RVA = "0x13C2610", Offset = "0x13C1010", VA = "0x1813C2610")]
    [ContextMenu("Collect volumes")]
    private void CollectVolumes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD8 token=0x6014AD8 RVA=0x13C2610");
    }

    [Token(Token = "0x6014AD9")]
    [Address(RVA = "0x13C2E00", Offset = "0x13C1800", VA = "0x1813C2E00")]
    public BetterPropagationGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD9 token=0x6014AD9 RVA=0x13C2E00");
    }
}
