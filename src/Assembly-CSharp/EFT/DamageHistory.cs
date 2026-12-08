// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT;

[Token(Token = "0x2001C41")]
public sealed class DamageHistory
{
    [Serializable]
    [Token(Token = "0x2001C42")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A51F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A520")]
        [FieldOffset(Offset = "0x8")]
        public static Func<DamageStatsDescriptor, DamageStats> _003C_003E9__3_0;

        [Token(Token = "0x600BB44")]
        [Address(RVA = "0x8E9100", Offset = "0x8E7B00", VA = "0x1808E9100")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB44 token=0x600BB44 RVA=0x8E9100");
        }

        [Token(Token = "0x600BB45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB45 token=0x600BB45 RVA=0x6C2000");
        }

        [Token(Token = "0x600BB46")]
        [Address(RVA = "0x8E91A0", Offset = "0x8E7BA0", VA = "0x1808E91A0")]
        internal DamageStats _003C_002Ector_003Eb__3_0(DamageStatsDescriptor damage)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB46 token=0x600BB46 RVA=0x8E91A0");
        }
    }

    [Token(Token = "0x400A51C")]
    [FieldOffset(Offset = "0x10")]
    public EBodyPart LethalDamagePart;

    [Token(Token = "0x400A51D")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public DamageStats LethalDamage;

    [Token(Token = "0x400A51E")]
    [FieldOffset(Offset = "0x20")]
    public readonly Dictionary<EBodyPart, List<DamageStats>> BodyParts;

    [Token(Token = "0x600BB42")]
    [Address(RVA = "0x8E8B00", Offset = "0x8E7500", VA = "0x1808E8B00")]
    public DamageHistory(DamageHistoryDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB42 token=0x600BB42 RVA=0x8E8B00");
    }

    [Token(Token = "0x600BB43")]
    [Address(RVA = "0x8E9050", Offset = "0x8E7A50", VA = "0x1808E9050")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB43 token=0x600BB43 RVA=0x8E9050");
    }
}
