// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20005FA")]
public class ThrowGrenadePlayerRequest : ThrowGrenadeRequest
{
    [Serializable]
    [Token(Token = "0x20005FB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400209B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400209C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ThrowGrenadePlace, bool> _003C_003E9__0_0;

        [Token(Token = "0x6002D79")]
        [Address(RVA = "0x1B835F0", Offset = "0x1B81FF0", VA = "0x181B835F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D79 token=0x6002D79 RVA=0x1B835F0");
        }

        [Token(Token = "0x6002D7A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7A token=0x6002D7A RVA=0x6C2000");
        }

        [Token(Token = "0x6002D7B")]
        [Address(RVA = "0x1B83690", Offset = "0x1B82090", VA = "0x181B83690")]
        internal bool _003CFindPlace_003Eb__0_0(ThrowGrenadePlace x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D7B token=0x6002D7B RVA=0x1B83690");
        }
    }

    [Token(Token = "0x4002097")]
    [FieldOffset(Offset = "0x88")]
    private readonly bool _onlyCached;

    [Token(Token = "0x4002098")]
    [FieldOffset(Offset = "0x8C")]
    private Vector3 posToThrow;

    [Token(Token = "0x4002099")]
    [FieldOffset(Offset = "0x98")]
    private readonly Action _callbackFinish;

    [Token(Token = "0x400209A")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly Player PlayerToThrow__BackingField;

    [Token(Token = "0x17000778")]
    private Player PlayerToThrow
    {
        [Token(Token = "0x6002D74")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D74 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerToThrow__BackingField;
        }
    }

    [Token(Token = "0x17000779")]
    public override Vector3 PlaceToThrow
    {
        [Token(Token = "0x6002D75")]
        [Address(RVA = "0x1B82C60", Offset = "0x1B81660", VA = "0x181B82C60", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D75 token=0x6002D75 RVA=0x1B82C60"); }
    }

    [Token(Token = "0x6002D73")]
    [Address(RVA = "0x1B82950", Offset = "0x1B81350", VA = "0x181B82950")]
    [CanBeNull]
    public static ThrowGrenadePlace FindPlace(Player playerToThrow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D73 token=0x6002D73 RVA=0x1B82950");
    }

    [Token(Token = "0x6002D76")]
    [Address(RVA = "0x1B82C80", Offset = "0x1B81680", VA = "0x181B82C80")]
    public ThrowGrenadePlayerRequest(Player requester, Player targetToThrow, bool onlyCached, Action callbackFinish)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D76 token=0x6002D76 RVA=0x1B82C80");
    }

    [Token(Token = "0x6002D77")]
    [Address(RVA = "0x1B82D80", Offset = "0x1B81780", VA = "0x181B82D80", Slot = "10")]
    public override void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D77 token=0x6002D77 RVA=0x1B82D80");
    }

    [Token(Token = "0x6002D78")]
    [Address(RVA = "0x1B835B0", Offset = "0x1B81FB0", VA = "0x181B835B0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D78 token=0x6002D78 RVA=0x1B835B0");
    }
}
