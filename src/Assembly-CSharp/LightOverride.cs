// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using UnityEngine;

[Token(Token = "0x2000D1D")]
public abstract class LightOverride : MonoBehaviour
{
    [Token(Token = "0x2000D1E")]
    public enum Type
    {
        [Token(Token = "0x4004D59")]
        None,

        [Token(Token = "0x4004D5A")]
        Point,

        [Token(Token = "0x4004D5B")]
        Tube,

        [Token(Token = "0x4004D5C")]
        Area,

        [Token(Token = "0x4004D5D")]
        Directional,
    }

    [Token(Token = "0x4004D51")]
    [FieldOffset(Offset = "0x20")]
    [Header("Overrides")]
    public float m_IntensityMult;

    [Token(Token = "0x4004D52")]
    [FieldOffset(Offset = "0x24")]
    [MinValue(0f)]
    public float m_RangeMult;

    [Token(Token = "0x4004D53")]
    [FieldOffset(Offset = "0x28")]
    private Type m_Type;

    [Token(Token = "0x4004D54")]
    [FieldOffset(Offset = "0x2C")]
    private bool m_Initialized;

    [Token(Token = "0x4004D55")]
    [FieldOffset(Offset = "0x30")]
    private Light m_Light;

    [Token(Token = "0x4004D56")]
    [FieldOffset(Offset = "0x38")]
    private RenderStackStructure.Features.CustomLights.TubeLight m_TubeLight;

    [Token(Token = "0x4004D57")]
    [FieldOffset(Offset = "0x40")]
    private RenderStackStructure.Features.CustomLights.AreaLight m_AreaLight;

    [Token(Token = "0x17000D88")]
    public bool isOn
    {
        [Token(Token = "0x60059C5")]
        [Address(RVA = "0x1F478C0", Offset = "0x1F462C0", VA = "0x181F478C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C5 token=0x60059C5 RVA=0x1F478C0"); }
        [Token(Token = "0x60059C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C6 token=0x60059C6 RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000D89")]
    public Light light
    {
        [Token(Token = "0x60059C7")]
        [Address(RVA = "0x1F479E0", Offset = "0x1F463E0", VA = "0x181F479E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C7 token=0x60059C7 RVA=0x1F479E0"); }
        [Token(Token = "0x60059C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C8 token=0x60059C8 RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000D8A")]
    public RenderStackStructure.Features.CustomLights.TubeLight tubeLight
    {
        [Token(Token = "0x60059C9")]
        [Address(RVA = "0x1F47A00", Offset = "0x1F46400", VA = "0x181F47A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059C9 token=0x60059C9 RVA=0x1F47A00"); }
        [Token(Token = "0x60059CA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CA token=0x60059CA RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000D8B")]
    public RenderStackStructure.Features.CustomLights.AreaLight areaLight
    {
        [Token(Token = "0x60059CB")]
        [Address(RVA = "0x1F47A20", Offset = "0x1F46420", VA = "0x181F47A20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CB token=0x60059CB RVA=0x1F47A20"); }
        [Token(Token = "0x60059CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CC token=0x60059CC RVA=0x6C2000"); }
    }

    [Token(Token = "0x17000D8C")]
    public Type type
    {
        [Token(Token = "0x60059CD")]
        [Address(RVA = "0x1F47A40", Offset = "0x1F46440", VA = "0x181F47A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CD token=0x60059CD RVA=0x1F47A40"); }
        [Token(Token = "0x60059CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CE token=0x60059CE RVA=0x6C2000"); }
    }

    [Token(Token = "0x60059CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059CF token=0x60059CF RVA=0x6C2000");
    }

    [Token(Token = "0x60059D0")]
    public abstract bool GetForceOn();

    [Token(Token = "0x60059D1")]
    [Address(RVA = "0x1F47A60", Offset = "0x1F46460", VA = "0x181F47A60")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D1 token=0x60059D1 RVA=0x1F47A60");
    }

    [Token(Token = "0x60059D2")]
    [Address(RVA = "0x1F47DC0", Offset = "0x1F467C0", VA = "0x181F47DC0")]
    protected LightOverride()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059D2 token=0x60059D2 RVA=0x1F47DC0");
    }
}
