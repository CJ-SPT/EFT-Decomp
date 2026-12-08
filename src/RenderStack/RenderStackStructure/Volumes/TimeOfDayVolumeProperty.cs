// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000238")]
[RenderStackVolumePropertyMenu("Environment/Time of Day")]
public sealed class TimeOfDayVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F93")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 24f)]
    [Tooltip("Hours. Set blends through midnight by the shortest path; Add shifts the time.")]
    private VolumeTime _hour;

    [Token(Token = "0x1700066A")]
    public VolumeTime Hour
    {
        [Token(Token = "0x6000FB4")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB4 token=0x6000FB4 RVA=0x765DD0"); }
    }

    [Token(Token = "0x6000FB5")]
    [Address(RVA = "0x4B4C080", Offset = "0x4B4AA80", VA = "0x184B4C080", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB5 token=0x6000FB5 RVA=0x4B4C080");
    }

    [Token(Token = "0x6000FB6")]
    [Address(RVA = "0x4B4C120", Offset = "0x4B4AB20", VA = "0x184B4C120", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB6 token=0x6000FB6 RVA=0x4B4C120");
    }

    [Token(Token = "0x6000FB7")]
    [Address(RVA = "0x4B4C200", Offset = "0x4B4AC00", VA = "0x184B4C200")]
    private void Resolve(VolumePropertyState state, ref SkySettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB7 token=0x6000FB7 RVA=0x4B4C200");
    }

    [Token(Token = "0x6000FB8")]
    [Address(RVA = "0x4B4C2B0", Offset = "0x4B4ACB0", VA = "0x184B4C2B0")]
    public TimeOfDayVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB8 token=0x6000FB8 RVA=0x4B4C2B0");
    }
}
