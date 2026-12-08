// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016C1")]
public sealed class BotsSmokesVisionSystem
{
    [Token(Token = "0x20016C2")]
    private sealed class GrenadeData : IEquatable<GrenadeData>
    {
        [Token(Token = "0x40087EB")]
        [FieldOffset(Offset = "0x10")]
        public readonly int Id;

        [Token(Token = "0x40087EC")]
        [FieldOffset(Offset = "0x14")]
        public float WorldRadius;

        [Token(Token = "0x40087ED")]
        [FieldOffset(Offset = "0x18")]
        public float WorldRadiusSqr;

        [Token(Token = "0x40087EE")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 WorldPosition;

        [Token(Token = "0x60093C7")]
        [Address(RVA = "0x24E39D0", Offset = "0x24E23D0", VA = "0x1824E39D0")]
        public GrenadeData(int id, Vector3 worldPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C7 token=0x60093C7 RVA=0x24E39D0");
        }

        [Token(Token = "0x60093C8")]
        [Address(RVA = "0x24E39F0", Offset = "0x24E23F0", VA = "0x1824E39F0", Slot = "4")]
        public bool Equals(GrenadeData other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C8 token=0x60093C8 RVA=0x24E39F0");
        }

        [Token(Token = "0x60093C9")]
        [Address(RVA = "0x24E3A10", Offset = "0x24E2410", VA = "0x1824E3A10", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C9 token=0x60093C9 RVA=0x24E3A10");
        }

        [Token(Token = "0x60093CA")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "2")]
        public override int GetHashCode()
        {
            // Reimplemented token=0x060093CA nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id;
        }
    }

    [Serializable]
    [Token(Token = "0x20016C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40087EF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40087F0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GrenadeData, int> _003C_003E9__11_1;

        [Token(Token = "0x40087F1")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GrenadeData, int> _003C_003E9__12_0;

        [Token(Token = "0x60093CB")]
        [Address(RVA = "0x24E3A80", Offset = "0x24E2480", VA = "0x1824E3A80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093CB token=0x60093CB RVA=0x24E3A80");
        }

        [Token(Token = "0x60093CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093CC token=0x60093CC RVA=0x6C2000");
        }

        [Token(Token = "0x60093CD")]
        [Address(RVA = "0xAD7380", Offset = "0xAD5D80", VA = "0x180AD7380")]
        internal int _003CTryAddGrenade_003Eb__11_1(GrenadeData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093CD token=0x60093CD RVA=0xAD7380");
        }

        [Token(Token = "0x60093CE")]
        [Address(RVA = "0xAD7380", Offset = "0xAD5D80", VA = "0x180AD7380")]
        internal int _003COnGrenadeEmissionEnd_003Eb__12_0(GrenadeData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093CE token=0x60093CE RVA=0xAD7380");
        }
    }

    [Token(Token = "0x20016C4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x40087F2")]
        [FieldOffset(Offset = "0x10")]
        public int id;

        [Token(Token = "0x60093CF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093CF token=0x60093CF RVA=0x6C2000");
        }

        [Token(Token = "0x60093D0")]
        [Address(RVA = "0xCFC900", Offset = "0xCFB300", VA = "0x180CFC900")]
        internal bool _003CTryAddGrenade_003Eb__0(GrenadeData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093D0 token=0x60093D0 RVA=0xCFC900");
        }
    }

    [Token(Token = "0x40087E2")]
    private const float UPDATE_INTERVAL = 1f;

    [Token(Token = "0x40087E3")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotsList _botsList;

    [Token(Token = "0x40087E4")]
    [FieldOffset(Offset = "0x18")]
    private readonly AICoversData _coversData;

    [Token(Token = "0x40087E5")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<GrenadeData> _activeSmokes;

    [Token(Token = "0x40087E6")]
    [FieldOffset(Offset = "0x28")]
    private readonly Dictionary<Vector3Int, HashSet<GrenadeData>> _affectedVoxelsMap;

    [Token(Token = "0x40087E7")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<int, HashSet<int>> _botsInSmokes;

    [Token(Token = "0x40087E8")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<GrenadeData> _smokeGrenadesAlongRayBuffer;

    [Token(Token = "0x40087E9")]
    [FieldOffset(Offset = "0x40")]
    private readonly Vector3[] _boundsExtendsBuffer;

    [Token(Token = "0x40087EA")]
    [FieldOffset(Offset = "0x48")]
    private float _nextUpdateTime;

    [Token(Token = "0x60093BC")]
    [Address(RVA = "0x24DFF40", Offset = "0x24DE940", VA = "0x1824DFF40")]
    public BotsSmokesVisionSystem(BotsList botsList, AICoversData coversData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093BC token=0x60093BC RVA=0x24DFF40");
    }

    [Token(Token = "0x60093BD")]
    [Address(RVA = "0x24E0340", Offset = "0x24DED40", VA = "0x1824E0340")]
    public void TryAddGrenade(int id, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093BD token=0x60093BD RVA=0x24E0340");
    }

    [Token(Token = "0x60093BE")]
    [Address(RVA = "0x24E0990", Offset = "0x24DF390", VA = "0x1824E0990")]
    private void OnGrenadeEmissionEnd(Grenade obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093BE token=0x60093BE RVA=0x24E0990");
    }

    [Token(Token = "0x60093BF")]
    [Address(RVA = "0x24E1030", Offset = "0x24DFA30", VA = "0x1824E1030")]
    public bool IsRayIntersectAnySmoke(
        Vector3 from,
        Vector3 to,
        [CanBeNull] out SphereCollider hitCollider,
        out Vector3 intersectionPoint,
        out int grenadesAlongWayCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093BF token=0x60093BF RVA=0x24E1030");
    }

    [Token(Token = "0x60093C0")]
    [Address(RVA = "0x24E14C0", Offset = "0x24DFEC0", VA = "0x1824E14C0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C0 token=0x60093C0 RVA=0x24E14C0");
    }

    [Token(Token = "0x60093C1")]
    [Address(RVA = "0x24E1EC0", Offset = "0x24E08C0", VA = "0x1824E1EC0")]
    private void UpdateBotsInsideSmokes(GrenadeData grenadeData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C1 token=0x60093C1 RVA=0x24E1EC0");
    }

    [Token(Token = "0x60093C2")]
    [Address(RVA = "0x24E2410", Offset = "0x24E0E10", VA = "0x1824E2410")]
    private static bool DoesSegmentIntersectSphere(
        Vector3 segmentStart,
        Vector3 segmentEnd,
        Vector3 sphereCenter,
        float sphereRadiusSqr,
        out Vector3 hitPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C2 token=0x60093C2 RVA=0x24E2410");
    }

    [Token(Token = "0x60093C3")]
    [Address(RVA = "0x24E2620", Offset = "0x24E1020", VA = "0x1824E2620")]
    private List<GrenadeData> GetSmokeGrenadesAlongRayNonAlloc(Vector3 from, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C3 token=0x60093C3 RVA=0x24E2620");
    }

    [Token(Token = "0x60093C4")]
    [Address(RVA = "0x24E30F0", Offset = "0x24E1AF0", VA = "0x1824E30F0")]
    private void UpdateAffectedVoxels(GrenadeData grenadeData, Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C4 token=0x60093C4 RVA=0x24E30F0");
    }

    [Token(Token = "0x60093C5")]
    [Address(RVA = "0x24E3600", Offset = "0x24E2000", VA = "0x1824E3600")]
    private void AddGrenadeToVoxel(GrenadeData grenadeData, Vector3Int affectedVoxelIdx)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C5 token=0x60093C5 RVA=0x24E3600");
    }

    [Token(Token = "0x60093C6")]
    [Address(RVA = "0x24E3800", Offset = "0x24E2200", VA = "0x1824E3800")]
    private Vector3[] GetSixFaceCentersNonAlloc(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060093C6 token=0x60093C6 RVA=0x24E3800");
    }
}
