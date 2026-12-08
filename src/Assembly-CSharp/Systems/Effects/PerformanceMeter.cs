// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Systems.Effects;

[Token(Token = "0x2000FA5")]
public static class PerformanceMeter
{
    [Token(Token = "0x2000FA6")]
    public enum PerfRating
    {
        [Token(Token = "0x40061C5")]
        FPS4,

        [Token(Token = "0x40061C6")]
        FPS16,

        [Token(Token = "0x40061C7")]
        FPS24,

        [Token(Token = "0x40061C8")]
        FPS36,

        [Token(Token = "0x40061C9")]
        FPS60,

        [Token(Token = "0x40061CA")]
        FPS100,

        [Token(Token = "0x40061CB")]
        FPS200,
    }

    [Serializable]
    [Token(Token = "0x2000FA7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40061CC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x60069E1")]
        [Address(RVA = "0x212ABE0", Offset = "0x21295E0", VA = "0x18212ABE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E1 token=0x60069E1 RVA=0x212ABE0");
        }

        [Token(Token = "0x60069E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E2 token=0x60069E2 RVA=0x6C2000");
        }

        [Token(Token = "0x60069E3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ecctor_003Eb__6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E3 token=0x60069E3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40061BD")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static Action m_OnFPSChange;

    [Token(Token = "0x40061BE")]
    [FieldOffset(Offset = "0x8")]
    private static Dictionary<string, string> _lines;

    [Token(Token = "0x40061BF")]
    [FieldOffset(Offset = "0x10")]
    private static float _nextUpdateTime;

    [Token(Token = "0x40061C0")]
    [FieldOffset(Offset = "0x14")]
    private static float _fpsSum;

    [Token(Token = "0x40061C1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private static PerfRating PerformanceRating__BackingField;

    [Token(Token = "0x40061C2")]
    [FieldOffset(Offset = "0x20")]
    private static float[] _fpsMin;

    [Token(Token = "0x40061C3")]
    [FieldOffset(Offset = "0x28")]
    private static float[] _fpsMax;

    [Token(Token = "0x17001048")]
    public static PerfRating PerformanceRating
    {
        [Token(Token = "0x60069DE")]
        [Address(RVA = "0x212A7F0", Offset = "0x21291F0", VA = "0x18212A7F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DE token=0x60069DE RVA=0x212A7F0"); }
        [Token(Token = "0x60069DF")]
        [Address(RVA = "0x212A850", Offset = "0x2129250", VA = "0x18212A850")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DF token=0x60069DF RVA=0x212A850"); }
    }

    [Token(Token = "0x1400011F")]
    public static event Action OnFPSChange
    {
        [Token(Token = "0x60069D9")]
        [Address(RVA = "0x2129B40", Offset = "0x2128540", VA = "0x182129B40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D9 token=0x60069D9 RVA=0x2129B40"); }
        [Token(Token = "0x60069DA")]
        [Address(RVA = "0x2129C90", Offset = "0x2128690", VA = "0x182129C90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DA token=0x60069DA RVA=0x2129C90"); }
    }

    [Token(Token = "0x60069DB")]
    [Address(RVA = "0x2129DE0", Offset = "0x21287E0", VA = "0x182129DE0")]
    private static void AddLog(string n, object t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DB token=0x60069DB RVA=0x2129DE0");
    }

    [Token(Token = "0x60069DC")]
    [Address(RVA = "0x2129EC0", Offset = "0x21288C0", VA = "0x182129EC0")]
    public static Dictionary<string, string> GetSystemInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DC token=0x60069DC RVA=0x2129EC0");
    }

    [Token(Token = "0x60069DD")]
    [Address(RVA = "0x212A440", Offset = "0x2128E40", VA = "0x18212A440")]
    static PerformanceMeter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069DD token=0x60069DD RVA=0x212A440");
    }

    [Token(Token = "0x60069E0")]
    [Address(RVA = "0x212A8B0", Offset = "0x21292B0", VA = "0x18212A8B0")]
    private static void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069E0 token=0x60069E0 RVA=0x212A8B0");
    }
}
