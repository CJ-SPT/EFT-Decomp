// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035CF")]
public sealed class LootPoint_LEGACY : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20035D0")]
    public sealed class WeightedSpawnPosition
    {
        [Token(Token = "0x40113D4")]
        [FieldOffset(Offset = "0x10")]
        public Transform Transform;

        [Token(Token = "0x40113D5")]
        [FieldOffset(Offset = "0x18")]
        public float Weight;

        [Token(Token = "0x6014A9C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public WeightedSpawnPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9C token=0x6014A9C RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20035D1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40113D6")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40113D7")]
        [FieldOffset(Offset = "0x8")]
        public static Func<WeightedSpawnPosition, WeightedLootPointSpawnPosition> _003C_003E9__7_0;

        [Token(Token = "0x6014A9D")]
        [Address(RVA = "0x13BEE60", Offset = "0x13BD860", VA = "0x1813BEE60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9D token=0x6014A9D RVA=0x13BEE60");
        }

        [Token(Token = "0x6014A9E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9E token=0x6014A9E RVA=0x6C2000");
        }

        [Token(Token = "0x6014A9F")]
        [Address(RVA = "0x13BEF00", Offset = "0x13BD900", VA = "0x1813BEF00")]
        internal WeightedLootPointSpawnPosition _003CAsLootPointParameters_003Eb__7_0(WeightedSpawnPosition x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9F token=0x6014A9F RVA=0x13BEF00");
        }
    }

    [Token(Token = "0x40113D2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private List<WeightedSpawnPosition> _groupPositions;

    [Token(Token = "0x40113D3")]
    [FieldOffset(Offset = "0x28")]
    public LootPointParameters Settings;

    [Token(Token = "0x17003627")]
    public List<WeightedSpawnPosition> GroupPositions
    {
        [Token(Token = "0x6014A97")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06014A97 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._groupPositions;
        }
    }

    [Token(Token = "0x6014A98")]
    [Address(RVA = "0x13BE220", Offset = "0x13BCC20", VA = "0x1813BE220")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A98 token=0x6014A98 RVA=0x13BE220");
    }

    [Token(Token = "0x6014A99")]
    [Address(RVA = "0x13BE280", Offset = "0x13BCC80", VA = "0x1813BE280")]
    public void Convert()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A99 token=0x6014A99 RVA=0x13BE280");
    }

    [Token(Token = "0x6014A9A")]
    [Address(RVA = "0x13BE690", Offset = "0x13BD090", VA = "0x1813BE690")]
    public LootPointParameters AsLootPointParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9A token=0x6014A9A RVA=0x13BE690");
    }

    [Token(Token = "0x6014A9B")]
    [Address(RVA = "0x13BED60", Offset = "0x13BD760", VA = "0x1813BED60")]
    public LootPoint_LEGACY()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014A9B token=0x6014A9B RVA=0x13BED60");
    }
}
