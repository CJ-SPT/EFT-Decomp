// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT;

[Token(Token = "0x20012E0")]
public sealed class PerfectCullingDoorPreProcess : PerfectCullingCrossSceneGroupPreProcess
{
    [Serializable]
    [Token(Token = "0x20012E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400723F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007240")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<PerfectCullingCrossSceneContentDoors> _003C_003E9__17_0;

        [Token(Token = "0x6007ACD")]
        [Address(RVA = "0x226D4F0", Offset = "0x226BEF0", VA = "0x18226D4F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACD token=0x6007ACD RVA=0x226D4F0");
        }

        [Token(Token = "0x6007ACE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACE token=0x6007ACE RVA=0x6C2000");
        }

        [Token(Token = "0x6007ACF")]
        [Address(RVA = "0x226D590", Offset = "0x226BF90", VA = "0x18226D590")]
        internal int _003CGetDoorBakeGroups_003Eb__17_0(PerfectCullingCrossSceneContentDoors x, PerfectCullingCrossSceneContentDoors y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACF token=0x6007ACF RVA=0x226D590");
        }
    }

    [Token(Token = "0x400723E")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    [SerializeField]
    private GuidReference[] _doorContent;

    [Token(Token = "0x17001278")]
    public override bool ExcludeFromAutomaticLod
    {
        [Token(Token = "0x6007ABC")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x06007ABC nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17001279")]
    public IReadOnlyCollection<GuidReference> DoorContent
    {
        [Token(Token = "0x6007ABD")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ABD token=0x6007ABD RVA=0x710A10"); }
    }

    [Token(Token = "0x6007ABE")]
    [Address(RVA = "0x226BA60", Offset = "0x226A460", VA = "0x18226BA60", Slot = "8")]
    public override PerfectCullingBakeGroup[] CollectBakeGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ABE token=0x6007ABE RVA=0x226BA60");
    }

    [Token(Token = "0x6007ABF")]
    [Address(RVA = "0x226BAD0", Offset = "0x226A4D0", VA = "0x18226BAD0", Slot = "9")]
    public override BakeBatch[] CreateBakeBatches(PerfectCullingBakeGroup[] inputGroups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ABF token=0x6007ABF RVA=0x226BAD0");
    }

    [Token(Token = "0x6007AC0")]
    [Address(RVA = "0x226BB40", Offset = "0x226A540", VA = "0x18226BB40", Slot = "12")]
    public override BakeBatch[] GetBakeBatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC0 token=0x6007AC0 RVA=0x226BB40");
    }

    [Token(Token = "0x6007AC1")]
    [Address(RVA = "0x226BC90", Offset = "0x226A690", VA = "0x18226BC90", Slot = "10")]
    public override PerfectCullingBakeGroup[] PrebakeTransform(
        BakeBatch batch,
        ICollection<GameObject> tempObjects,
        out SamplingTask.Mode writeMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC1 token=0x6007AC1 RVA=0x226BC90");
    }

    [Token(Token = "0x6007AC2")]
    [Address(RVA = "0x226BF10", Offset = "0x226A910", VA = "0x18226BF10")]
    private static WorldInteractiveObject GetDoorInteractiveObject(PerfectCullingBakeGroup cullingGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC2 token=0x6007AC2 RVA=0x226BF10");
    }

    [Token(Token = "0x6007AC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    public override void OnEndContentCollect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC3 token=0x6007AC3 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AC4")]
    [Address(RVA = "0x226C100", Offset = "0x226AB00", VA = "0x18226C100", Slot = "15")]
    public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC4 token=0x6007AC4 RVA=0x226C100");
    }

    [Token(Token = "0x6007AC5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CollectDoorContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC5 token=0x6007AC5 RVA=0x6C2000");
    }

    [Token(Token = "0x6007AC6")]
    [Address(RVA = "0x226C110", Offset = "0x226AB10", VA = "0x18226C110")]
    private static Vector3 GetDoorSize(WorldInteractiveObject door)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC6 token=0x6007AC6 RVA=0x226C110");
    }

    [Token(Token = "0x6007AC7")]
    [Address(RVA = "0x226C410", Offset = "0x226AE10", VA = "0x18226C410")]
    private static Bounds GetHierarchyBounds(Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC7 token=0x6007AC7 RVA=0x226C410");
    }

    [Token(Token = "0x6007AC8")]
    [Address(RVA = "0x226C7B0", Offset = "0x226B1B0", VA = "0x18226C7B0")]
    private static MeshRenderer CreateDoorProxy(WorldInteractiveObject doorObj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007AC8 token=0x6007AC8 RVA=0x226C7B0");
    }

    [Token(Token = "0x6007AC9")]
    [Address(RVA = "0x226CE10", Offset = "0x226B810", VA = "0x18226CE10", Slot = "11")]
    public override int GetBakeHash()
    {
        // Reimplemented token=0x06007AC9 nativeRVA=0x226CE10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return 48879;
    }

    [Token(Token = "0x6007ACA")]
    [Address(RVA = "0x226CE20", Offset = "0x226B820", VA = "0x18226CE20")]
    private PerfectCullingBakeGroup[] GetDoorBakeGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACA token=0x6007ACA RVA=0x226CE20");
    }

    [Token(Token = "0x6007ACB")]
    [Address(RVA = "0x226D350", Offset = "0x226BD50", VA = "0x18226D350", Slot = "16")]
    public override SharedOccluder GenerateSharedOccluder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACB token=0x6007ACB RVA=0x226D350");
    }

    [Token(Token = "0x6007ACC")]
    [Address(RVA = "0x226D3F0", Offset = "0x226BDF0", VA = "0x18226D3F0")]
    public PerfectCullingDoorPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007ACC token=0x6007ACC RVA=0x226D3F0");
    }
}
