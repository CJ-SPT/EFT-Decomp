// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000780")]
public class TerrainBallistic : BaseBallistic
{
    [Token(Token = "0x2000781")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4002C6F")]
        [FieldOffset(Offset = "0x10")]
        public ESurfaceSound terrainMaterial;

        [Token(Token = "0x6003623")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003623 token=0x6003623 RVA=0x6C2000");
        }

        [Token(Token = "0x6003624")]
        [Address(RVA = "0xD16740", Offset = "0xD15140", VA = "0x180D16740")]
        internal bool _003CAwake_003Eb__0(BallisticCollider c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003624 token=0x6003624 RVA=0xD16740");
        }
    }

    [Token(Token = "0x2000782")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x4002C70")]
        [FieldOffset(Offset = "0x10")]
        public TerrainBallistic _003C_003E4__this;

        [Token(Token = "0x4002C71")]
        [FieldOffset(Offset = "0x18")]
        public int i;

        [Token(Token = "0x4002C72")]
        [FieldOffset(Offset = "0x20")]
        public Func<BallisticCollider, bool> _003C_003E9__0;

        [Token(Token = "0x6003625")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003625 token=0x6003625 RVA=0x6C2000");
        }

        [Token(Token = "0x6003626")]
        [Address(RVA = "0x1C453C0", Offset = "0x1C43DC0", VA = "0x181C453C0")]
        internal bool _003COnValidate_003Eb__0(BallisticCollider c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003626 token=0x6003626 RVA=0x1C453C0");
        }
    }

    [Token(Token = "0x4002C66")]
    [FieldOffset(Offset = "0x28")]
    public TerrainData TerrainData;

    [Token(Token = "0x4002C67")]
    [FieldOffset(Offset = "0x30")]
    public TextAsset TextureMixDataAsset;

    [Token(Token = "0x4002C68")]
    [FieldOffset(Offset = "0x0")]
    private static GameObject _staticColliders;

    [Token(Token = "0x4002C69")]
    [FieldOffset(Offset = "0x38")]
    private int _terrains;

    [Token(Token = "0x4002C6A")]
    [FieldOffset(Offset = "0x3C")]
    private Vector3 _worldPosition;

    [Token(Token = "0x4002C6B")]
    [FieldOffset(Offset = "0x48")]
    private BallisticCollider[] _colliders;

    [Token(Token = "0x4002C6C")]
    [FieldOffset(Offset = "0x50")]
    private TerrainTextureMixData _mixData;

    [Token(Token = "0x4002C6D")]
    [FieldOffset(Offset = "0x58")]
    public ESurfaceSound[] TerrainMaterials;

    [Token(Token = "0x4002C6E")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private static readonly MaterialType[] MaterialTypes__BackingField;

    [Token(Token = "0x17000905")]
    private static MaterialType[] MaterialTypes
    {
        [Token(Token = "0x6003617")]
        [Address(RVA = "0x1C43430", Offset = "0x1C41E30", VA = "0x181C43430")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003617 token=0x6003617 RVA=0x1C43430"); }
    }

    [Token(Token = "0x6003618")]
    [Address(RVA = "0x1C43490", Offset = "0x1C41E90", VA = "0x181C43490")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003618 token=0x6003618 RVA=0x1C43490");
    }

    [Token(Token = "0x6003619")]
    [Address(RVA = "0x1C443E0", Offset = "0x1C42DE0", VA = "0x181C443E0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003619 token=0x6003619 RVA=0x1C443E0");
    }

    [Token(Token = "0x600361A")]
    [Address(RVA = "0x1C44870", Offset = "0x1C43270", VA = "0x181C44870")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361A token=0x600361A RVA=0x1C44870");
    }

    [Token(Token = "0x600361B")]
    [Address(RVA = "0x1C44950", Offset = "0x1C43350", VA = "0x181C44950", Slot = "4")]
    public override ESurfaceSound GetSurfaceSound(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361B token=0x600361B RVA=0x1C44950");
    }

    [Token(Token = "0x600361C")]
    [Address(RVA = "0x1C44990", Offset = "0x1C43390", VA = "0x181C44990", Slot = "5")]
    public override BallisticCollider Get(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361C token=0x600361C RVA=0x1C44990");
    }

    [Token(Token = "0x600361D")]
    [Address(RVA = "0x1C44D80", Offset = "0x1C43780", VA = "0x181C44D80")]
    private int GetMainTexture(Vector3 worldPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361D token=0x600361D RVA=0x1C44D80");
    }

    [Token(Token = "0x600361E")]
    [Address(RVA = "0x1C44F90", Offset = "0x1C43990", VA = "0x181C44F90")]
    public static void ApplyPresetValues(BallisticCollider bCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361E token=0x600361E RVA=0x1C44F90");
    }

    [Token(Token = "0x600361F")]
    [Address(RVA = "0x1C450F0", Offset = "0x1C43AF0", VA = "0x181C450F0")]
    public static bool IsNoneDefault(BallisticCollider bCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600361F token=0x600361F RVA=0x1C450F0");
    }

    [Token(Token = "0x6003620")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TerrainBallistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003620 token=0x6003620 RVA=0x6C3700");
    }

    [Token(Token = "0x6003621")]
    [Address(RVA = "0x1C452C0", Offset = "0x1C43CC0", VA = "0x181C452C0")]
    static TerrainBallistic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003621 token=0x6003621 RVA=0x1C452C0");
    }

    [Token(Token = "0x6003622")]
    [Address(RVA = "0x1C453A0", Offset = "0x1C43DA0", VA = "0x181C453A0")]
    [CompilerGenerated]
    private bool _003CGet_003Eb__15_0(BallisticCollider b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003622 token=0x6003622 RVA=0x1C453A0");
    }
}
