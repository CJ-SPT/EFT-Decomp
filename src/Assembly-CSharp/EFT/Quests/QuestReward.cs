// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT.Quests;

[Token(Token = "0x2004261")]
public class QuestReward
{
    [Token(Token = "0x2004262")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4015728")]
        [FieldOffset(Offset = "0x10")]
        public QuestReward _003C_003E4__this;

        [Token(Token = "0x4015729")]
        [FieldOffset(Offset = "0x18")]
        public ReferenceGrid grid;

        [Token(Token = "0x601938B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938B token=0x601938B RVA=0x6C2000");
        }

        [Token(Token = "0x601938C")]
        [Address(RVA = "0x1A08510", Offset = "0x1A06F10", VA = "0x181A08510")]
        internal FlatItem _003CGetItem_003Eg__CloneFlatItem_007C0(FlatItem flatItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938C token=0x601938C RVA=0x1A08510");
        }
    }

    [Token(Token = "0x2004263")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x401572A")]
        [FieldOffset(Offset = "0x10")]
        public QuestReward _003C_003E4__this;

        [Token(Token = "0x401572B")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<MongoID, MongoID> idCache;

        [Token(Token = "0x401572C")]
        [FieldOffset(Offset = "0x20")]
        public Grid grid;

        [Token(Token = "0x601938D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938D token=0x601938D RVA=0x6C2000");
        }

        [Token(Token = "0x601938E")]
        [Address(RVA = "0x1A08600", Offset = "0x1A07000", VA = "0x181A08600")]
        internal FlatItem _003CTryAppendClaimResults_003Eg__CloneFlatItem_007C0(FlatItem flatItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938E token=0x601938E RVA=0x1A08600");
        }
    }

    [Token(Token = "0x401571D")]
    [FieldOffset(Offset = "0x10")]
    public ERewardType type;

    [Token(Token = "0x401571E")]
    [FieldOffset(Offset = "0x18")]
    public string target;

    [Token(Token = "0x401571F")]
    [FieldOffset(Offset = "0x20")]
    public string traderId;

    [Token(Token = "0x4015720")]
    [FieldOffset(Offset = "0x28")]
    public int loyaltyLevel;

    [Token(Token = "0x4015721")]
    [FieldOffset(Offset = "0x2C")]
    public float value;

    [Token(Token = "0x4015722")]
    [FieldOffset(Offset = "0x30")]
    public bool findInRaid;

    [Token(Token = "0x4015723")]
    [FieldOffset(Offset = "0x38")]
    public FlatItem[] items;

    [Token(Token = "0x4015724")]
    [FieldOffset(Offset = "0x40")]
    public bool unknown;

    [Token(Token = "0x4015725")]
    [FieldOffset(Offset = "0x41")]
    public bool isImportant;

    [Token(Token = "0x4015726")]
    [FieldOffset(Offset = "0x42")]
    public bool isDeliverByMail;

    [Token(Token = "0x4015727")]
    [FieldOffset(Offset = "0x48")]
    private readonly MongoID _stashId;

    [Token(Token = "0x6019384")]
    [Address(RVA = "0x1A06E90", Offset = "0x1A05890", VA = "0x181A06E90")]
    [CanBeNull]
    public Item GetItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019384 token=0x6019384 RVA=0x1A06E90");
    }

    [Token(Token = "0x6019385")]
    [Address(RVA = "0x1A07550", Offset = "0x1A05F50", VA = "0x181A07550")]
    public void TryAddStandingToAccumulator(ref Dictionary<string, float> standingsAccumulator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019385 token=0x6019385 RVA=0x1A07550");
    }

    [Token(Token = "0x6019386")]
    [Address(RVA = "0x1A075D0", Offset = "0x1A05FD0", VA = "0x181A075D0")]
    public void TryAddXPToAccumulator(ref float xpAccumulator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019386 token=0x6019386 RVA=0x1A075D0");
    }

    [Token(Token = "0x6019387")]
    [Address(RVA = "0x1A075F0", Offset = "0x1A05FF0", VA = "0x181A075F0")]
    public static void ApplyStandingsFromAccumulator(Dictionary<string, float> standingsAccumulator, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019387 token=0x6019387 RVA=0x1A075F0");
    }

    [Token(Token = "0x6019388")]
    [Address(RVA = "0x1A078A0", Offset = "0x1A062A0", VA = "0x181A078A0")]
    public void TryAddVariableToAccumulator(ref Dictionary<MongoID, int> variablesAccumulator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019388 token=0x6019388 RVA=0x1A078A0");
    }

    [Token(Token = "0x6019389")]
    [Address(RVA = "0x1A079A0", Offset = "0x1A063A0", VA = "0x181A079A0")]
    public OperationResult TryAppendClaimResults(ItemController itemController, List<MoveResult> results, out int clonedCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019389 token=0x6019389 RVA=0x1A079A0");
    }

    [Token(Token = "0x601938A")]
    [Address(RVA = "0x1A08440", Offset = "0x1A06E40", VA = "0x181A08440")]
    public QuestReward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601938A token=0x601938A RVA=0x1A08440");
    }
}
