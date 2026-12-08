// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Settings.Graphics;

[Token(Token = "0x2002276")]
internal static class EFTAspectHelper
{
    [Serializable]
    [Token(Token = "0x2002277")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400C64E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400C64F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AspectRatio, int> _003C_003E9__6_0;

        [Token(Token = "0x600DD8A")]
        [Address(RVA = "0xC35A90", Offset = "0xC34490", VA = "0x180C35A90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8A token=0x600DD8A RVA=0xC35A90");
        }

        [Token(Token = "0x600DD8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8B token=0x600DD8B RVA=0x6C2000");
        }

        [Token(Token = "0x600DD8C")]
        [Address(RVA = "0x947D40", Offset = "0x946740", VA = "0x180947D40")]
        internal int _003Cget_SortedAspectRatios_003Eb__6_0(AspectRatio ratio)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD8C token=0x600DD8C RVA=0x947D40");
        }
    }

    [Token(Token = "0x400C64B")]
    private const float ASPECT_RATIO_THRESHOLD = 0.04f;

    [Token(Token = "0x400C64C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly AspectRatio[] _landscapeAspectRatios;

    [Token(Token = "0x400C64D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly AspectRatio[] _portraitAspectRatios;

    [Token(Token = "0x17001FC0")]
    internal static AspectRatio[] AvailableAspectRatios
    {
        [Token(Token = "0x600DD80")]
        [Address(RVA = "0xC34960", Offset = "0xC33360", VA = "0x180C34960")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD80 token=0x600DD80 RVA=0xC34960"); }
    }

    [Token(Token = "0x17001FC1")]
    internal static ReadOnlyCollection<AspectRatio> SortedAspectRatios
    {
        [Token(Token = "0x600DD81")]
        [Address(RVA = "0xC34A70", Offset = "0xC33470", VA = "0x180C34A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD81 token=0x600DD81 RVA=0xC34A70"); }
    }

    [Token(Token = "0x600DD82")]
    [Address(RVA = "0xC34D60", Offset = "0xC33760", VA = "0x180C34D60")]
    internal static AspectRatio SuitableAspectRatio(this in EftResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD82 token=0x600DD82 RVA=0xC34D60");
    }

    [Token(Token = "0x600DD83")]
    [Address(RVA = "0xC34E40", Offset = "0xC33840", VA = "0x180C34E40")]
    private static HashSet<AspectRatio> GetAspectRatios(EftResolution[] resolutions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD83 token=0x600DD83 RVA=0xC34E40");
    }

    [Token(Token = "0x600DD84")]
    [Address(RVA = "0xC34FF0", Offset = "0xC339F0", VA = "0x180C34FF0")]
    private static bool CorrectAspectRatio(ref AspectRatio aspectRatio)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD84 token=0x600DD84 RVA=0xC34FF0");
    }

    [Token(Token = "0x600DD85")]
    [Address(RVA = "0xC353A0", Offset = "0xC33DA0", VA = "0x180C353A0")]
    private static bool CorrectNonStandardAspectRatio(ref AspectRatio aspectRatio, bool isLandscape)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD85 token=0x600DD85 RVA=0xC353A0");
    }

    [Token(Token = "0x600DD86")]
    [Address(RVA = "0xC354B0", Offset = "0xC33EB0", VA = "0x180C354B0")]
    private static bool IsClose(in AspectRatio first, in AspectRatio second)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD86 token=0x600DD86 RVA=0xC354B0");
    }

    [Token(Token = "0x600DD87")]
    [Address(RVA = "0xC35560", Offset = "0xC33F60", VA = "0x180C35560")]
    private static AspectRatio CalculateAspectRatio(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD87 token=0x600DD87 RVA=0xC35560");
    }

    [Token(Token = "0x600DD88")]
    [Address(RVA = "0xC355F0", Offset = "0xC33FF0", VA = "0x180C355F0")]
    private static int Gcd(int a, int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD88 token=0x600DD88 RVA=0xC355F0");
    }

    [Token(Token = "0x600DD89")]
    [Address(RVA = "0xC35620", Offset = "0xC34020", VA = "0x180C35620")]
    static EFTAspectHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DD89 token=0x600DD89 RVA=0xC35620");
    }
}
