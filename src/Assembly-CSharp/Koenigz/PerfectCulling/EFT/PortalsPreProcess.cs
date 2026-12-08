// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT;

[Token(Token = "0x20012E3")]
public sealed class PortalsPreProcess : PerfectCullingCrossSceneGroupPreProcess
{
    [Serializable]
    [Token(Token = "0x20012E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4007245")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007246")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<CrossSceneContentPortals> _003C_003E9__11_0;

        [Token(Token = "0x6007ADA")]
        [Address(RVA = "0x226DF50", Offset = "0x226C950", VA = "0x18226DF50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADA token=0x6007ADA RVA=0x226DF50");
        }

        [Token(Token = "0x6007ADB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADB token=0x6007ADB RVA=0x6C2000");
        }

        [Token(Token = "0x6007ADC")]
        [Address(RVA = "0x226D590", Offset = "0x226BF90", VA = "0x18226D590")]
        internal int _003CGetBakeGroups_003Eb__11_0(CrossSceneContentPortals x, CrossSceneContentPortals y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ADC token=0x6007ADC RVA=0x226D590");
        }
    }

    [Token(Token = "0x4007241")]
    [FieldOffset(Offset = "0x0")]
    public static readonly LODGroup[] EMPTY_LOD_GROUPS;

    [Token(Token = "0x4007242")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private int _numBakeGroups;

    [Token(Token = "0x4007243")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private GuidReference[] _cullingGroups;

    [Token(Token = "0x4007244")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _bakeHash;

    [Token(Token = "0x1700127A")]
    public override bool UseWireframeBake
    {
        [Token(Token = "0x6007AD2")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06007AD2 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700127B")]
    public GuidReference[] CullingGroups
    {
        [Token(Token = "0x6007AD3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06007AD3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullingGroups;
        }
    }

    [Token(Token = "0x6007AD4")]
    [Address(RVA = "0x226D8E0", Offset = "0x226C2E0", VA = "0x18226D8E0", Slot = "17")]
    public override LODGroup[] GetLODGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AD4 token=0x6007AD4 RVA=0x226D8E0");
    }

    [Token(Token = "0x6007AD5")]
    [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "11")]
    public override int GetBakeHash()
    {
        // Reimplemented token=0x06007AD5 nativeRVA=0x7C63F0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._bakeHash;
    }

    [Token(Token = "0x6007AD6")]
    [Address(RVA = "0x226D940", Offset = "0x226C340", VA = "0x18226D940", Slot = "15")]
    public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AD6 token=0x6007AD6 RVA=0x226D940");
    }

    [Token(Token = "0x6007AD7")]
    [Address(RVA = "0x226D950", Offset = "0x226C350", VA = "0x18226D950")]
    public PerfectCullingBakeGroup[] GetBakeGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AD7 token=0x6007AD7 RVA=0x226D950");
    }

    [Token(Token = "0x6007AD8")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PortalsPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AD8 token=0x6007AD8 RVA=0x6C3700");
    }

    [Token(Token = "0x6007AD9")]
    [Address(RVA = "0x226DEA0", Offset = "0x226C8A0", VA = "0x18226DEA0")]
    static PortalsPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AD9 token=0x6007AD9 RVA=0x226DEA0");
    }
}
