// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SpeedTree;

[Token(Token = "0x2000011")]
public class TreeWind : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000012")]
    public struct BaseTreeData
    {
        [Token(Token = "0x4000073")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _ST_WindGlobal;

        [Token(Token = "0x4000074")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 _ST_WindBranch;

        [Token(Token = "0x4000075")]
        [FieldOffset(Offset = "0x20")]
        public Vector4 _ST_WindBranchTwitch;

        [Token(Token = "0x4000076")]
        [FieldOffset(Offset = "0x30")]
        public Vector4 _ST_WindBranchWhip;

        [Token(Token = "0x4000077")]
        [FieldOffset(Offset = "0x40")]
        public Vector4 _ST_WindBranchAnchor;

        [Token(Token = "0x4000078")]
        [FieldOffset(Offset = "0x50")]
        public Vector4 _ST_WindBranchAdherences;

        [Token(Token = "0x4000079")]
        [FieldOffset(Offset = "0x60")]
        public Vector4 _ST_WindTurbulences;

        [Token(Token = "0x400007A")]
        [FieldOffset(Offset = "0x70")]
        public Vector4 _ST_WindLeaf1Ripple;

        [Token(Token = "0x400007B")]
        [FieldOffset(Offset = "0x80")]
        public Vector4 _ST_WindLeaf1Tumble;

        [Token(Token = "0x400007C")]
        [FieldOffset(Offset = "0x90")]
        public Vector4 _ST_WindLeaf1Twitch;

        [Token(Token = "0x400007D")]
        [FieldOffset(Offset = "0xA0")]
        public Vector4 _ST_WindLeaf2Ripple;

        [Token(Token = "0x400007E")]
        [FieldOffset(Offset = "0xB0")]
        public Vector4 _ST_WindLeaf2Tumble;

        [Token(Token = "0x400007F")]
        [FieldOffset(Offset = "0xC0")]
        public Vector4 _ST_WindLeaf2Twitch;

        [Token(Token = "0x4000080")]
        [FieldOffset(Offset = "0xD0")]
        public Vector4 _ST_WindFrondRipple;

        [Token(Token = "0x6000045")]
        [Address(RVA = "0x49F47C0", Offset = "0x49F31C0", VA = "0x1849F47C0")]
        public bool Equals(BaseTreeData other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x49F47C0");
        }

        [Token(Token = "0x6000046")]
        [Address(RVA = "0x49F5350", Offset = "0x49F3D50", VA = "0x1849F5350", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x49F5350");
        }

        [Token(Token = "0x6000047")]
        [Address(RVA = "0x49F5480", Offset = "0x49F3E80", VA = "0x1849F5480", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=0x49F5480");
        }
    }

    [Serializable]
    [Token(Token = "0x2000013")]
    public struct FactorTreeData
    {
        [Token(Token = "0x4000081")]
        [FieldOffset(Offset = "0x0")]
        public Vector4 _ST_WindGlobal_B;

        [Token(Token = "0x4000082")]
        [FieldOffset(Offset = "0x10")]
        public Vector4 _ST_WindBranch_B;

        [Token(Token = "0x4000083")]
        [FieldOffset(Offset = "0x20")]
        public Vector4 _ST_WindLeaf1Ripple_B;

        [Token(Token = "0x4000084")]
        [FieldOffset(Offset = "0x30")]
        public Vector4 _ST_WindLeaf1Tumble_B;

        [Token(Token = "0x4000085")]
        [FieldOffset(Offset = "0x40")]
        public Vector4 _ST_WindLeaf1Twitch_B;

        [Token(Token = "0x4000086")]
        [FieldOffset(Offset = "0x50")]
        public Vector4 _ST_WindLeaf2Ripple_B;

        [Token(Token = "0x4000087")]
        [FieldOffset(Offset = "0x60")]
        public Vector4 _ST_WindLeaf2Tumble_B;

        [Token(Token = "0x4000088")]
        [FieldOffset(Offset = "0x70")]
        public Vector4 _ST_WindLeaf2Twitch_B;

        [Token(Token = "0x4000089")]
        [FieldOffset(Offset = "0x80")]
        public Vector4 _ST_WindFrondRipple_B;

        [Token(Token = "0x6000048")]
        [Address(RVA = "0x49F55A0", Offset = "0x49F3FA0", VA = "0x1849F55A0")]
        public bool Equals(FactorTreeData other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=0x49F55A0");
        }

        [Token(Token = "0x6000049")]
        [Address(RVA = "0x49F5940", Offset = "0x49F4340", VA = "0x1849F5940", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=0x49F5940");
        }

        [Token(Token = "0x600004A")]
        [Address(RVA = "0x49F5A50", Offset = "0x49F4450", VA = "0x1849F5A50", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x49F5A50");
        }
    }

    [Serializable]
    [Token(Token = "0x2000014")]
    public struct Settings
    {
        [Token(Token = "0x2000015")]
        private sealed class SettingsEqualityComparer : IEqualityComparer<Settings>
        {
            [Token(Token = "0x600004D")]
            [Address(RVA = "0x49F5C10", Offset = "0x49F4610", VA = "0x1849F5C10", Slot = "4")]
            public bool Equals(Settings x, Settings y)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x49F5C10");
            }

            [Token(Token = "0x600004E")]
            [Address(RVA = "0x49F6040", Offset = "0x49F4A40", VA = "0x1849F6040", Slot = "5")]
            public int GetHashCode(Settings obj)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x49F6040");
            }

            [Token(Token = "0x600004F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public SettingsEqualityComparer()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400008A")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private static readonly IEqualityComparer<Settings> SettingsComparer__BackingField;

        [Token(Token = "0x400008B")]
        [FieldOffset(Offset = "0x0")]
        public BaseTreeData BaseMinWindData;

        [Token(Token = "0x400008C")]
        [FieldOffset(Offset = "0xE0")]
        public BaseTreeData BaseMaxWindData;

        [Token(Token = "0x400008D")]
        [FieldOffset(Offset = "0x1C0")]
        public FactorTreeData MinWindData;

        [Token(Token = "0x400008E")]
        [FieldOffset(Offset = "0x250")]
        public FactorTreeData MaxWindData;

        [Token(Token = "0x17000018")]
        public static IEqualityComparer<Settings> SettingsComparer
        {
            [Token(Token = "0x600004B")]
            [Address(RVA = "0x49F5B00", Offset = "0x49F4500", VA = "0x1849F5B00")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x49F5B00"); }
        }

        [Token(Token = "0x600004C")]
        [Address(RVA = "0x49F5B60", Offset = "0x49F4560", VA = "0x1849F5B60")]
        static Settings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x49F5B60");
        }
    }

    [Token(Token = "0x400003D")]
    [FieldOffset(Offset = "0x20")]
    public BaseTreeData BaseMinWindData;

    [Token(Token = "0x400003E")]
    [FieldOffset(Offset = "0x100")]
    public BaseTreeData BaseMaxWindData;

    [Token(Token = "0x400003F")]
    [FieldOffset(Offset = "0x1E0")]
    public FactorTreeData MinWindData;

    [Token(Token = "0x4000040")]
    [FieldOffset(Offset = "0x270")]
    public FactorTreeData MaxWindData;

    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x300")]
    [HideInInspector]
    public Settings settings;

    [Token(Token = "0x4000042")]
    [FieldOffset(Offset = "0x5E0")]
    private MaterialPropertyBlock _mpb;

    [Token(Token = "0x4000043")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _propertyWindId;

    [Token(Token = "0x4000044")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _propertyWindEnabled;

    [Token(Token = "0x4000045")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _propertyWindGlobal;

    [Token(Token = "0x4000046")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _propertyWindBranch;

    [Token(Token = "0x4000047")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _propertyWindBranchTwitch;

    [Token(Token = "0x4000048")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _propertyWindBranchWhip;

    [Token(Token = "0x4000049")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _propertyWindBranchAnchor;

    [Token(Token = "0x400004A")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _propertyWindBranchAdherences;

    [Token(Token = "0x400004B")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _propertyWindTurbulences;

    [Token(Token = "0x400004C")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _propertyWindLeaf1Ripple;

    [Token(Token = "0x400004D")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _propertyWindLeaf1Tumble;

    [Token(Token = "0x400004E")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _propertyWindLeaf1Twitch;

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _propertyWindLeaf2Ripple;

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _propertyWindLeaf2Tumble;

    [Token(Token = "0x4000051")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _propertyWindLeaf2Twitch;

    [Token(Token = "0x4000052")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _propertyWindFrondRipple;

    [Token(Token = "0x4000053")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _propertyWindGlobalA;

    [Token(Token = "0x4000054")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _propertyWindBranchA;

    [Token(Token = "0x4000055")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _propertyWindBranchTwitchA;

    [Token(Token = "0x4000056")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _propertyWindBranchWhipA;

    [Token(Token = "0x4000057")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _propertyWindBranchAnchorA;

    [Token(Token = "0x4000058")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _propertyWindBranchAdherencesA;

    [Token(Token = "0x4000059")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _propertyWindTurbulencesA;

    [Token(Token = "0x400005A")]
    [FieldOffset(Offset = "0x5C")]
    private static readonly int _propertyWindLeaf1RippleA;

    [Token(Token = "0x400005B")]
    [FieldOffset(Offset = "0x60")]
    private static readonly int _propertyWindLeaf1TumbleA;

    [Token(Token = "0x400005C")]
    [FieldOffset(Offset = "0x64")]
    private static readonly int _propertyWindLeaf1TwitchA;

    [Token(Token = "0x400005D")]
    [FieldOffset(Offset = "0x68")]
    private static readonly int _propertyWindLeaf2RippleA;

    [Token(Token = "0x400005E")]
    [FieldOffset(Offset = "0x6C")]
    private static readonly int _propertyWindLeaf2TumbleA;

    [Token(Token = "0x400005F")]
    [FieldOffset(Offset = "0x70")]
    private static readonly int _propertyWindLeaf2TwitchA;

    [Token(Token = "0x4000060")]
    [FieldOffset(Offset = "0x74")]
    private static readonly int _propertyWindFrondRippleA;

    [Token(Token = "0x4000061")]
    [FieldOffset(Offset = "0x78")]
    private static readonly int _propertyWindGlobalB;

    [Token(Token = "0x4000062")]
    [FieldOffset(Offset = "0x7C")]
    private static readonly int _propertyWindBranchB;

    [Token(Token = "0x4000063")]
    [FieldOffset(Offset = "0x80")]
    private static readonly int _propertyWindLeaf1RippleB;

    [Token(Token = "0x4000064")]
    [FieldOffset(Offset = "0x84")]
    private static readonly int _propertyWindLeaf1TumbleB;

    [Token(Token = "0x4000065")]
    [FieldOffset(Offset = "0x88")]
    private static readonly int _propertyWindLeaf1TwitchB;

    [Token(Token = "0x4000066")]
    [FieldOffset(Offset = "0x8C")]
    private static readonly int _propertyWindLeaf2RippleB;

    [Token(Token = "0x4000067")]
    [FieldOffset(Offset = "0x90")]
    private static readonly int _propertyWindLeaf2TumbleB;

    [Token(Token = "0x4000068")]
    [FieldOffset(Offset = "0x94")]
    private static readonly int _propertyWindLeaf2TwitchB;

    [Token(Token = "0x4000069")]
    [FieldOffset(Offset = "0x98")]
    private static readonly int _propertyWindFrondRippleB;

    [Token(Token = "0x400006A")]
    [FieldOffset(Offset = "0x9C")]
    private static readonly int _propertyWindGlobalC;

    [Token(Token = "0x400006B")]
    [FieldOffset(Offset = "0xA0")]
    private static readonly int _propertyWindBranchC;

    [Token(Token = "0x400006C")]
    [FieldOffset(Offset = "0xA4")]
    private static readonly int _propertyWindLeaf1RippleC;

    [Token(Token = "0x400006D")]
    [FieldOffset(Offset = "0xA8")]
    private static readonly int _propertyWindLeaf1TumbleC;

    [Token(Token = "0x400006E")]
    [FieldOffset(Offset = "0xAC")]
    private static readonly int _propertyWindLeaf1TwitchC;

    [Token(Token = "0x400006F")]
    [FieldOffset(Offset = "0xB0")]
    private static readonly int _propertyWindLeaf2RippleC;

    [Token(Token = "0x4000070")]
    [FieldOffset(Offset = "0xB4")]
    private static readonly int _propertyWindLeaf2TumbleC;

    [Token(Token = "0x4000071")]
    [FieldOffset(Offset = "0xB8")]
    private static readonly int _propertyWindLeaf2TwitchC;

    [Token(Token = "0x4000072")]
    [FieldOffset(Offset = "0xBC")]
    private static readonly int _propertyWindFrondRippleC;

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x49F0850", Offset = "0x49EF250", VA = "0x1849F0850")]
    public void Init(MaterialPropertyBlock mpb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x49F0850");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x49F0AB0", Offset = "0x49EF4B0", VA = "0x1849F0AB0")]
    public void FillSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x49F0AB0");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x49F0E20", Offset = "0x49EF820", VA = "0x1849F0E20")]
    public void SetDrawMotionVectors(bool isEnable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x49F0E20");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x49F0E90", Offset = "0x49EF890", VA = "0x1849F0E90")]
    public void SetParamsForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x49F0E90");
    }

    [Token(Token = "0x600003F")]
    [Address(RVA = "0x49F1370", Offset = "0x49EFD70", VA = "0x1849F1370")]
    public void SetParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x49F1370");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x49F1400", Offset = "0x49EFE00", VA = "0x1849F1400")]
    public void SetParams(MaterialPropertyBlock mpb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x49F1400");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x49F1530", Offset = "0x49EFF30", VA = "0x1849F1530")]
    public static MaterialPropertyBlock CreateMaterialPropertyBlock(
        BaseTreeData baseMinWindData,
        BaseTreeData baseMaxWindData,
        FactorTreeData minWindData,
        FactorTreeData maxWindData,
        int windId = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x49F1530");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x49F3D60", Offset = "0x49F2760", VA = "0x1849F3D60")]
    public void SetClearWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x49F3D60");
    }

    [Token(Token = "0x6000043")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TreeWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x6C3700");
    }

    [Token(Token = "0x6000044")]
    [Address(RVA = "0x49F3E60", Offset = "0x49F2860", VA = "0x1849F3E60")]
    static TreeWind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x49F3E60");
    }
}
