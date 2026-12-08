// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.SpeedTree;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Token(Token = "0x2002767")]
public class WindController : MonoBehaviour, IWindController
{
    [Serializable]
    [Token(Token = "0x2002768")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400DD21")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400DD22")]
        [FieldOffset(Offset = "0x8")]
        public static Func<TreeWind.Settings, WindParamsSet> _003C_003E9__14_0;

        [Token(Token = "0x600F66A")]
        [Address(RVA = "0xE2BCA0", Offset = "0xE2A6A0", VA = "0x180E2BCA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66A token=0x600F66A RVA=0xE2BCA0");
        }

        [Token(Token = "0x600F66B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66B token=0x600F66B RVA=0x6C2000");
        }

        [Token(Token = "0x600F66C")]
        [Address(RVA = "0xE2BD40", Offset = "0xE2A740", VA = "0x180E2BD40")]
        internal WindParamsSet _003CSetWind_003Eb__14_0(TreeWind.Settings settings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66C token=0x600F66C RVA=0xE2BD40");
        }
    }

    [Token(Token = "0x400DD15")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _bilboardTreesWindPower;

    [Token(Token = "0x400DD16")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _windVector;

    [Token(Token = "0x400DD17")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _prevWindVector;

    [Token(Token = "0x400DD18")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _stWindVector;

    [Token(Token = "0x400DD19")]
    [FieldOffset(Offset = "0x20")]
    public ComputeShader _windShader;

    [Token(Token = "0x400DD1A")]
    [FieldOffset(Offset = "0x28")]
    public WiresController Wires;

    [Token(Token = "0x400DD1B")]
    [FieldOffset(Offset = "0x30")]
    public float RainWindMultiplier;

    [Token(Token = "0x400DD1C")]
    [FieldOffset(Offset = "0x34")]
    public float CloudWindMultiplier;

    [Token(Token = "0x400DD1D")]
    [FieldOffset(Offset = "0x38")]
    public float BilboardTreesWindMultiplier;

    [Token(Token = "0x400DD1E")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Vector2 defaultWindVector;

    [Token(Token = "0x400DD1F")]
    [FieldOffset(Offset = "0x44")]
    private Vector2 prevWindVector;

    [Token(Token = "0x400DD20")]
    [FieldOffset(Offset = "0x50")]
    private WindCalculator _windCalculator;

    [Token(Token = "0x600F662")]
    [Address(RVA = "0xE2AEB0", Offset = "0xE298B0", VA = "0x180E2AEB0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F662 token=0x600F662 RVA=0xE2AEB0");
    }

    [Token(Token = "0x600F663")]
    [Address(RVA = "0xE2AF70", Offset = "0xE29970", VA = "0x180E2AF70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F663 token=0x600F663 RVA=0xE2AF70");
    }

    [Token(Token = "0x600F664")]
    [Address(RVA = "0xE2B040", Offset = "0xE29A40", VA = "0x180E2B040", Slot = "4")]
    public void SetWind(TreeWind.Settings[] windSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F664 token=0x600F664 RVA=0xE2B040");
    }

    [Token(Token = "0x600F665")]
    [Address(RVA = "0xE2B4F0", Offset = "0xE29EF0", VA = "0x180E2B4F0")]
    public void SetWind(Vector2 wind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F665 token=0x600F665 RVA=0xE2B4F0");
    }

    [Token(Token = "0x600F666")]
    [Address(RVA = "0xE2B6B0", Offset = "0xE2A0B0", VA = "0x180E2B6B0")]
    private void ApplyWindToPlants(Vector2 wind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F666 token=0x600F666 RVA=0xE2B6B0");
    }

    [Token(Token = "0x600F667")]
    [Address(RVA = "0xE2BA60", Offset = "0xE2A460", VA = "0x180E2BA60")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F667 token=0x600F667 RVA=0xE2BA60");
    }

    [Token(Token = "0x600F668")]
    [Address(RVA = "0xE2BB00", Offset = "0xE2A500", VA = "0x180E2BB00")]
    public WindController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F668 token=0x600F668 RVA=0xE2BB00");
    }

    [Token(Token = "0x600F669")]
    [Address(RVA = "0xE2BBB0", Offset = "0xE2A5B0", VA = "0x180E2BBB0")]
    static WindController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F669 token=0x600F669 RVA=0xE2BBB0");
    }
}
