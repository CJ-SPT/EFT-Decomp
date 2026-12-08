// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035FA")]
public class GasLamp : Turnable
{
    [Token(Token = "0x20035FB")]
    public enum FlickerSounds
    {
        [Token(Token = "0x401148C")]
        Flicker1,

        [Token(Token = "0x401148D")]
        Flicker2,

        [Token(Token = "0x401148E")]
        Flicker3,

        [Token(Token = "0x401148F")]
        Flicker4,
    }

    [Token(Token = "0x20035FC")]
    private struct LightDescriptor
    {
        [Token(Token = "0x4011490")]
        [FieldOffset(Offset = "0x0")]
        public Light Light;

        [Token(Token = "0x4011491")]
        [FieldOffset(Offset = "0x8")]
        public float OriginalIntensity;
    }

    [Token(Token = "0x20035FD")]
    private struct MultiFlareDescriptor
    {
        [Token(Token = "0x4011492")]
        [FieldOffset(Offset = "0x0")]
        public FlareLight Light;

        [Token(Token = "0x4011493")]
        [FieldOffset(Offset = "0x8")]
        public float OriginalAlpha;
    }

    [Serializable]
    [Token(Token = "0x20035FE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4011494")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4011495")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Light, LightDescriptor> _003C_003E9__10_0;

        [Token(Token = "0x4011496")]
        [FieldOffset(Offset = "0x10")]
        public static Func<FlareLight, MultiFlareDescriptor> _003C_003E9__10_1;

        [Token(Token = "0x6014B6C")]
        [Address(RVA = "0x13D15A0", Offset = "0x13CFFA0", VA = "0x1813D15A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6C token=0x6014B6C RVA=0x13D15A0");
        }

        [Token(Token = "0x6014B6D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6D token=0x6014B6D RVA=0x6C2000");
        }

        [Token(Token = "0x6014B6E")]
        [Address(RVA = "0x13D1640", Offset = "0x13D0040", VA = "0x1813D1640")]
        internal LightDescriptor _003CAwake_003Eb__10_0(Light x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6E token=0x6014B6E RVA=0x13D1640");
        }

        [Token(Token = "0x6014B6F")]
        [Address(RVA = "0x13D1740", Offset = "0x13D0140", VA = "0x1813D1740")]
        internal MultiFlareDescriptor _003CAwake_003Eb__10_1(FlareLight x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6F token=0x6014B6F RVA=0x13D1740");
        }
    }

    [Token(Token = "0x4011485")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _on;

    [Token(Token = "0x4011486")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x4011487")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _intensity;

    [Token(Token = "0x4011488")]
    [FieldOffset(Offset = "0x44")]
    private float _previousIntensity;

    [Token(Token = "0x4011489")]
    [FieldOffset(Offset = "0x48")]
    private LightDescriptor[] _lights;

    [Token(Token = "0x401148A")]
    [FieldOffset(Offset = "0x50")]
    private MultiFlareDescriptor[] _flares;

    [Token(Token = "0x6014B65")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B65 token=0x6014B65 RVA=0x6C2000");
    }

    [Token(Token = "0x6014B66")]
    [Address(RVA = "0x13D0CB0", Offset = "0x13CF6B0", VA = "0x1813D0CB0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B66 token=0x6014B66 RVA=0x13D0CB0");
    }

    [Token(Token = "0x6014B67")]
    [Address(RVA = "0x13D1190", Offset = "0x13CFB90", VA = "0x1813D1190")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B67 token=0x6014B67 RVA=0x13D1190");
    }

    [Token(Token = "0x6014B68")]
    [Address(RVA = "0x13D1380", Offset = "0x13CFD80", VA = "0x1813D1380")]
    public void PlaySound(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B68 token=0x6014B68 RVA=0x13D1380");
    }

    [Token(Token = "0x6014B69")]
    [Address(RVA = "0x13D1490", Offset = "0x13CFE90", VA = "0x1813D1490", Slot = "8")]
    public override void Switch(EState switchTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B69 token=0x6014B69 RVA=0x13D1490");
    }

    [Token(Token = "0x6014B6A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GasLamp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6A token=0x6014B6A RVA=0x6C3700");
    }

    [Token(Token = "0x6014B6B")]
    [Address(RVA = "0x13D1540", Offset = "0x13CFF40", VA = "0x1813D1540")]
    static GasLamp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B6B token=0x6014B6B RVA=0x13D1540");
    }
}
