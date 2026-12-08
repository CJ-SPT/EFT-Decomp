// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002CD")]
[CreateAssetMenu(menuName = "RenderStack/Details/Collection")]
public sealed class DetailCollection : ScriptableObject
{
    [Token(Token = "0x4001292")]
    public const int MaxPrototypes = 255;

    [Token(Token = "0x4001293")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private DetailPrototypeAsset[] _prototypes;

    [Token(Token = "0x1700074B")]
    public int Count
    {
        [Token(Token = "0x60012CA")]
        [Address(RVA = "0x4B7AAC0", Offset = "0x4B794C0", VA = "0x184B7AAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CA token=0x60012CA RVA=0x4B7AAC0"); }
    }

    [Token(Token = "0x1700074C")]
    public IReadOnlyList<DetailPrototypeAsset> Prototypes
    {
        [Token(Token = "0x60012CB")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CB token=0x60012CB RVA=0x765DD0"); }
    }

    [Token(Token = "0x1700074D")]
    public DetailPrototypeAsset this[int index]
    {
        [Token(Token = "0x60012CC")]
        [Address(RVA = "0x1E935F0", Offset = "0x1E91FF0", VA = "0x181E935F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CC token=0x60012CC RVA=0x1E935F0"); }
    }

    [Token(Token = "0x1700074E")]
    public bool HasMotion
    {
        [Token(Token = "0x60012CD")]
        [Address(RVA = "0x4B7AAD0", Offset = "0x4B794D0", VA = "0x184B7AAD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CD token=0x60012CD RVA=0x4B7AAD0"); }
    }

    [Token(Token = "0x60012CE")]
    [Address(RVA = "0x4B7AB90", Offset = "0x4B79590", VA = "0x184B7AB90")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CE token=0x60012CE RVA=0x4B7AB90");
    }

    [Token(Token = "0x60012CF")]
    [Address(RVA = "0x4B7ACA0", Offset = "0x4B796A0", VA = "0x184B7ACA0")]
    public DetailCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012CF token=0x60012CF RVA=0x4B7ACA0");
    }
}
