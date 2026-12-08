// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Skinning;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace EFT.Visual;

[Token(Token = "0x20022DC")]
public class LoddedSkin : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20022DD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C832")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C833")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AbstractSkin, Renderer> _003C_003E9__6_0;

        [Token(Token = "0x600DF3A")]
        [Address(RVA = "0xC5DD80", Offset = "0xC5C780", VA = "0x180C5DD80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF3A token=0x600DF3A RVA=0xC5DD80");
        }

        [Token(Token = "0x600DF3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF3B token=0x600DF3B RVA=0x6C2000");
        }

        [Token(Token = "0x600DF3C")]
        [Address(RVA = "0xC5DE20", Offset = "0xC5C820", VA = "0x180C5DE20")]
        internal Renderer _003CGetRenderers_003Eb__6_0(AbstractSkin x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF3C token=0x600DF3C RVA=0xC5DE20");
        }
    }

    [Token(Token = "0x400C830")]
    [FieldOffset(Offset = "0x20")]
    [FormerlySerializedAs("Skins")]
    [SerializeField]
    private AbstractSkin[] _lods;

    [Token(Token = "0x400C831")]
    [FieldOffset(Offset = "0x28")]
    private List<HotObject> _hotObjects;

    [Token(Token = "0x600DF2D")]
    [Address(RVA = "0xC5CA90", Offset = "0xC5B490", VA = "0x180C5CA90")]
    public void Init(Skeleton skeleton, PlayerBody playerBody, bool preservePrefabHeadMesh = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF2D token=0x600DF2D RVA=0xC5CA90");
    }

    [Token(Token = "0x600DF2E")]
    [Address(RVA = "0xC5CCB0", Offset = "0xC5B6B0", VA = "0x180C5CCB0")]
    public void Skin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF2E token=0x600DF2E RVA=0xC5CCB0");
    }

    [Token(Token = "0x600DF2F")]
    [Address(RVA = "0xC5CD20", Offset = "0xC5B720", VA = "0x180C5CD20")]
    public void Unskin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF2F token=0x600DF2F RVA=0xC5CD20");
    }

    [Token(Token = "0x600DF30")]
    [Address(RVA = "0xC5CD90", Offset = "0xC5B790", VA = "0x180C5CD90")]
    public void EnableRenderers(bool on)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF30 token=0x600DF30 RVA=0xC5CD90");
    }

    [Token(Token = "0x600DF31")]
    [Address(RVA = "0xC5CEB0", Offset = "0xC5B8B0", VA = "0x180C5CEB0")]
    public IEnumerable<Renderer> GetRenderers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF31 token=0x600DF31 RVA=0xC5CEB0");
    }

    [Token(Token = "0x600DF32")]
    [Address(RVA = "0xC5D020", Offset = "0xC5BA20", VA = "0x180C5D020")]
    public void SetShadowCastingMode(ShadowCastingMode shadowCastingMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF32 token=0x600DF32 RVA=0xC5D020");
    }

    [Token(Token = "0x600DF33")]
    [Address(RVA = "0xC5D140", Offset = "0xC5BB40", VA = "0x180C5D140")]
    public bool IsVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF33 token=0x600DF33 RVA=0xC5D140");
    }

    [Token(Token = "0x600DF34")]
    [Address(RVA = "0xC5D270", Offset = "0xC5BC70", VA = "0x180C5D270")]
    public void SetLayer(int layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF34 token=0x600DF34 RVA=0xC5D270");
    }

    [Token(Token = "0x600DF35")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    public AbstractSkin[] GetSkins()
    {
        // Reimplemented token=0x0600DF35 nativeRVA=0x710A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._lods;
    }

    [Token(Token = "0x600DF36")]
    [Address(RVA = "0xC5D440", Offset = "0xC5BE40", VA = "0x180C5D440")]
    public void UseFirstLodAtEveryDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF36 token=0x600DF36 RVA=0xC5D440");
    }

    [Token(Token = "0x600DF37")]
    [Address(RVA = "0xC5D7F0", Offset = "0xC5C1F0", VA = "0x180C5D7F0")]
    public void SetTemperature(float tempCelsio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF37 token=0x600DF37 RVA=0xC5D7F0");
    }

    [Token(Token = "0x600DF38")]
    [Address(RVA = "0xC5D960", Offset = "0xC5C360", VA = "0x180C5D960")]
    private void InitHotObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF38 token=0x600DF38 RVA=0xC5D960");
    }

    [Token(Token = "0x600DF39")]
    [Address(RVA = "0xC5DC80", Offset = "0xC5C680", VA = "0x180C5DC80")]
    public LoddedSkin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DF39 token=0x600DF39 RVA=0xC5DC80");
    }
}
