// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Visual;

[Token(Token = "0x20022ED")]
public class TorsoSkin : AbstractSkin
{
    [Token(Token = "0x20022EE")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400C85E")]
        [FieldOffset(Offset = "0x0")]
        public static Func<Item, Item, Item, Dress, Tuple<Item, Item, Item, Dress>> _003C0_003E__Create;
    }

    [Token(Token = "0x400C859")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Skin _skin;

    [Token(Token = "0x400C85A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Mesh _base;

    [Token(Token = "0x400C85B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Mesh _armor;

    [Token(Token = "0x400C85C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Mesh _vest;

    [Token(Token = "0x400C85D")]
    [FieldOffset(Offset = "0x48")]
    private PlayerBody _playerBody;

    [Token(Token = "0x17001FDF")]
    public override SkinnedMeshRenderer SkinnedMeshRenderer
    {
        [Token(Token = "0x600DF6E")]
        [Address(RVA = "0xC603D0", Offset = "0xC5EDD0", VA = "0x180C603D0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF6E token=0x600DF6E RVA=0xC603D0"); }
    }

    [Token(Token = "0x600DF6F")]
    [Address(RVA = "0xC60400", Offset = "0xC5EE00", VA = "0x180C60400")]
    public void Init(Skeleton skeleton, PlayerBody playerBody)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF6F token=0x600DF6F RVA=0xC60400");
    }

    [Token(Token = "0x600DF70")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    public Skin GetSkin()
    {
        // Reimplemented token=0x0600DF70 nativeRVA=0x7246A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._skin;
    }

    [Token(Token = "0x600DF71")]
    [Address(RVA = "0xC604E0", Offset = "0xC5EEE0", VA = "0x180C604E0", Slot = "4")]
    public override void ApplySkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF71 token=0x600DF71 RVA=0xC604E0");
    }

    [Token(Token = "0x600DF72")]
    [Address(RVA = "0xC60AF0", Offset = "0xC5F4F0", VA = "0x180C60AF0", Slot = "5")]
    public override void Unskin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF72 token=0x600DF72 RVA=0xC60AF0");
    }

    [Token(Token = "0x600DF73")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TorsoSkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF73 token=0x600DF73 RVA=0x6C3700");
    }

    [Token(Token = "0x600DF74")]
    [Address(RVA = "0xC60B30", Offset = "0xC5F530", VA = "0x180C60B30")]
    [CompilerGenerated]
    private void _003CApplySkin_003Eb__9_0(Tuple<Item, Item, Item, Dress> tuple)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF74 token=0x600DF74 RVA=0xC60B30");
    }
}
