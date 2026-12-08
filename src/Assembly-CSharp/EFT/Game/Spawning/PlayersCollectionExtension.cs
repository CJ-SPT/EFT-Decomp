// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003237")]
public static class PlayersCollectionExtension
{
    [Serializable]
    [Token(Token = "0x2003238")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010473")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010474")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<IPlayer, bool> _003C_003E9__2_0;

        [Token(Token = "0x4010475")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<IPlayer, bool> _003C_003E9__3_0;

        [Token(Token = "0x60130E5")]
        [Address(RVA = "0x11F5CB0", Offset = "0x11F46B0", VA = "0x1811F5CB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E5 token=0x60130E5 RVA=0x11F5CB0");
        }

        [Token(Token = "0x60130E6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E6 token=0x60130E6 RVA=0x6C2000");
        }

        [Token(Token = "0x60130E7")]
        [Address(RVA = "0x11F5D50", Offset = "0x11F4750", VA = "0x1811F5D50")]
        internal bool _003CExceptAI_003Eb__2_0(IPlayer person)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E7 token=0x60130E7 RVA=0x11F5D50");
        }

        [Token(Token = "0x60130E8")]
        [Address(RVA = "0x11F5DB0", Offset = "0x11F47B0", VA = "0x1811F5DB0")]
        internal bool _003CCarePlayers_003Eb__3_0(IPlayer player)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E8 token=0x60130E8 RVA=0x11F5DB0");
        }
    }

    [Token(Token = "0x2003239")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass1_0
    {
        [Token(Token = "0x4010476")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IPlayer exceptPerson;

        [Token(Token = "0x60130E9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass1_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E9 token=0x60130E9 RVA=0x6C2000");
        }

        [Token(Token = "0x60130EA")]
        [Address(RVA = "0x11F5F30", Offset = "0x11F4930", VA = "0x1811F5F30")]
        internal bool _003CExcept_003Eb__0(IPlayer person)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130EA token=0x60130EA RVA=0x11F5F30");
        }
    }

    [Token(Token = "0x60130E1")]
    [Address(RVA = "0x11F5440", Offset = "0x11F3E40", VA = "0x1811F5440")]
    public static IEnumerable<IPlayer> GroupPlayers(
        this IEnumerable<IPlayer> persons,
        [Optional] [CanBeNull] string groupId,
        [Optional] [CanBeNull] string teamId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E1 token=0x60130E1 RVA=0x11F5440");
    }

    [Token(Token = "0x60130E2")]
    [Address(RVA = "0x11F5870", Offset = "0x11F4270", VA = "0x1811F5870")]
    public static IEnumerable<IPlayer> Except(this IEnumerable<IPlayer> persons, [Optional] [CanBeNull] IPlayer exceptPerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E2 token=0x60130E2 RVA=0x11F5870");
    }

    [Token(Token = "0x60130E3")]
    [Address(RVA = "0x11F59B0", Offset = "0x11F43B0", VA = "0x1811F59B0")]
    public static IEnumerable<IPlayer> ExceptAI(this IEnumerable<IPlayer> persons)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E3 token=0x60130E3 RVA=0x11F59B0");
    }

    [Token(Token = "0x60130E4")]
    [Address(RVA = "0x11F5B30", Offset = "0x11F4530", VA = "0x1811F5B30")]
    public static IEnumerable<IPlayer> CarePlayers(this IEnumerable<IPlayer> persons)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060130E4 token=0x60130E4 RVA=0x11F5B30");
    }
}
