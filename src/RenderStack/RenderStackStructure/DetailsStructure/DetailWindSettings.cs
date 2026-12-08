// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002DE")]
[CreateAssetMenu(menuName = "RenderStack/Details/Wind Settings")]
public sealed class DetailWindSettings : ScriptableObject
{
    [Token(Token = "0x40012F3")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private bool _enabled;

    [Token(Token = "0x40012F4")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    [Min(0f)]
    private float _waveSpeed;

    [Token(Token = "0x40012F5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _waveSize;

    [Token(Token = "0x40012F6")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Texture2D _waveNormalTexture;

    [Token(Token = "0x1700078B")]
    public bool Enabled
    {
        [Token(Token = "0x600134B")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134B token=0x600134B RVA=0x8BBC40"); }
    }

    [Token(Token = "0x1700078C")]
    public float WaveSpeed
    {
        [Token(Token = "0x600134C")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134C token=0x600134C RVA=0x8ADD10"); }
    }

    [Token(Token = "0x1700078D")]
    public float WaveSize
    {
        [Token(Token = "0x600134D")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134D token=0x600134D RVA=0x7D5CA0"); }
    }

    [Token(Token = "0x1700078E")]
    public Texture2D WaveNormalTexture
    {
        [Token(Token = "0x600134E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134E token=0x600134E RVA=0x7246A0"); }
    }

    [Token(Token = "0x600134F")]
    [Address(RVA = "0x4B7F8E0", Offset = "0x4B7E2E0", VA = "0x184B7F8E0")]
    public DetailWindSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600134F token=0x600134F RVA=0x4B7F8E0");
    }
}
