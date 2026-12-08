// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.BinarySerialization;
using EFT.Notes;
using EFT.Prestige;
using EFT.Quests;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C81")]
[GenerateBinarySerialization]
public class ProfileDescriptor
{
    [Token(Token = "0x2001C82")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400A6BB")]
        [FieldOffset(Offset = "0x0")]
        public static Func<InsuredProfileItems, InsuredProfileItems> _003C0_003E__ClonePolymorph;
    }

    [Serializable]
    [Token(Token = "0x2001C83")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A6BC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A6BD")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart> _003C_003E9__41_0;

        [Token(Token = "0x400A6BE")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> _003C_003E9__41_1;

        [Token(Token = "0x400A6BF")]
        [FieldOffset(Offset = "0x18")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounter>, MongoID> _003C_003E9__41_2;

        [Token(Token = "0x400A6C0")]
        [FieldOffset(Offset = "0x20")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounter>, TaskConditionCounterDescriptor> _003C_003E9__41_3;

        [Token(Token = "0x400A6C1")]
        [FieldOffset(Offset = "0x28")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID> _003C_003E9__41_4;

        [Token(Token = "0x400A6C2")]
        [FieldOffset(Offset = "0x30")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, byte> _003C_003E9__41_5;

        [Token(Token = "0x400A6C3")]
        [FieldOffset(Offset = "0x38")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__41_6;

        [Token(Token = "0x400A6C4")]
        [FieldOffset(Offset = "0x40")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__41_7;

        [Token(Token = "0x400A6C5")]
        [FieldOffset(Offset = "0x48")]
        public static Func<PrestigeStatusData, MongoID> _003C_003E9__41_8;

        [Token(Token = "0x400A6C6")]
        [FieldOffset(Offset = "0x50")]
        public static Func<PrestigeStatusData, int> _003C_003E9__41_9;

        [Token(Token = "0x400A6C7")]
        [FieldOffset(Offset = "0x58")]
        public static Func<KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData>, MongoID> _003C_003E9__41_10;

        [Token(Token = "0x400A6C8")]
        [FieldOffset(Offset = "0x60")]
        public static Func<
            KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData>,
            Profile.BattlePassDocumentLimitData
        > _003C_003E9__41_11;

        [Token(Token = "0x400A6C9")]
        [FieldOffset(Offset = "0x68")]
        public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, MongoID> _003C_003E9__41_12;

        [Token(Token = "0x400A6CA")]
        [FieldOffset(Offset = "0x70")]
        public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, TraderInfoDescriptor> _003C_003E9__41_13;

        [Token(Token = "0x400A6CB")]
        [FieldOffset(Offset = "0x78")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__41_14;

        [Token(Token = "0x400A6CC")]
        [FieldOffset(Offset = "0x80")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__41_15;

        [Token(Token = "0x400A6CD")]
        [FieldOffset(Offset = "0x88")]
        public static Func<KeyValuePair<MongoID, bool>, MongoID> _003C_003E9__41_16;

        [Token(Token = "0x400A6CE")]
        [FieldOffset(Offset = "0x90")]
        public static Func<KeyValuePair<MongoID, bool>, bool> _003C_003E9__41_17;

        [Token(Token = "0x400A6CF")]
        [FieldOffset(Offset = "0x98")]
        public static Func<KeyValuePair<ECustomizationType, MongoID>, ECustomizationType> _003C_003E9__41_18;

        [Token(Token = "0x400A6D0")]
        [FieldOffset(Offset = "0xA0")]
        public static Func<KeyValuePair<ECustomizationType, MongoID>, MongoID?> _003C_003E9__41_19;

        [Token(Token = "0x400A6D1")]
        [FieldOffset(Offset = "0xA8")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart> _003C_003E9__42_0;

        [Token(Token = "0x400A6D2")]
        [FieldOffset(Offset = "0xB0")]
        public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> _003C_003E9__42_1;

        [Token(Token = "0x400A6D3")]
        [FieldOffset(Offset = "0xB8")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounter>, MongoID> _003C_003E9__42_2;

        [Token(Token = "0x400A6D4")]
        [FieldOffset(Offset = "0xC0")]
        public static Func<KeyValuePair<MongoID, TaskConditionCounter>, TaskConditionCounterDescriptor> _003C_003E9__42_3;

        [Token(Token = "0x400A6D5")]
        [FieldOffset(Offset = "0xC8")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID> _003C_003E9__42_4;

        [Token(Token = "0x400A6D6")]
        [FieldOffset(Offset = "0xD0")]
        public static Func<KeyValuePair<MongoID, EWishlistGroup>, byte> _003C_003E9__42_5;

        [Token(Token = "0x400A6D7")]
        [FieldOffset(Offset = "0xD8")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__42_6;

        [Token(Token = "0x400A6D8")]
        [FieldOffset(Offset = "0xE0")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__42_7;

        [Token(Token = "0x400A6D9")]
        [FieldOffset(Offset = "0xE8")]
        public static Func<PrestigeStatusData, MongoID> _003C_003E9__42_8;

        [Token(Token = "0x400A6DA")]
        [FieldOffset(Offset = "0xF0")]
        public static Func<PrestigeStatusData, int> _003C_003E9__42_9;

        [Token(Token = "0x400A6DB")]
        [FieldOffset(Offset = "0xF8")]
        public static Func<KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData>, MongoID> _003C_003E9__42_10;

        [Token(Token = "0x400A6DC")]
        [FieldOffset(Offset = "0x100")]
        public static Func<
            KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData>,
            Profile.BattlePassDocumentLimitData
        > _003C_003E9__42_11;

        [Token(Token = "0x400A6DD")]
        [FieldOffset(Offset = "0x108")]
        public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, MongoID> _003C_003E9__42_12;

        [Token(Token = "0x400A6DE")]
        [FieldOffset(Offset = "0x110")]
        public static Func<KeyValuePair<MongoID, Profile.TraderInfo>, TraderInfoDescriptor> _003C_003E9__42_13;

        [Token(Token = "0x400A6DF")]
        [FieldOffset(Offset = "0x118")]
        public static Func<KeyValuePair<MongoID, int>, MongoID> _003C_003E9__42_14;

        [Token(Token = "0x400A6E0")]
        [FieldOffset(Offset = "0x120")]
        public static Func<KeyValuePair<MongoID, int>, int> _003C_003E9__42_15;

        [Token(Token = "0x400A6E1")]
        [FieldOffset(Offset = "0x128")]
        public static Func<KeyValuePair<MongoID, bool>, MongoID> _003C_003E9__42_16;

        [Token(Token = "0x400A6E2")]
        [FieldOffset(Offset = "0x130")]
        public static Func<KeyValuePair<MongoID, bool>, bool> _003C_003E9__42_17;

        [Token(Token = "0x400A6E3")]
        [FieldOffset(Offset = "0x138")]
        public static Func<KeyValuePair<ECustomizationType, MongoID>, ECustomizationType> _003C_003E9__42_18;

        [Token(Token = "0x400A6E4")]
        [FieldOffset(Offset = "0x140")]
        public static Func<KeyValuePair<ECustomizationType, MongoID>, MongoID?> _003C_003E9__42_19;

        [Token(Token = "0x400A6E5")]
        [FieldOffset(Offset = "0x148")]
        public static Func<KeyValuePair<ECustomizationType, MongoID?>, bool> _003C_003E9__45_0;

        [Token(Token = "0x400A6E6")]
        [FieldOffset(Offset = "0x150")]
        public static Func<KeyValuePair<ECustomizationType, MongoID?>, ECustomizationType> _003C_003E9__45_1;

        [Token(Token = "0x400A6E7")]
        [FieldOffset(Offset = "0x158")]
        public static Func<KeyValuePair<ECustomizationType, MongoID?>, MongoID?> _003C_003E9__45_2;

        [Token(Token = "0x600BC85")]
        [Address(RVA = "0x905440", Offset = "0x903E40", VA = "0x180905440")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC85 token=0x600BC85 RVA=0x905440");
        }

        [Token(Token = "0x600BC86")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC86 token=0x600BC86 RVA=0x6C2000");
        }

        [Token(Token = "0x600BC87")]
        [Address(RVA = "0x9054E0", Offset = "0x903EE0", VA = "0x1809054E0")]
        internal EBodyModelPart _003C_002Ector_003Eb__41_0(KeyValuePair<EBodyModelPart, MongoID> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC87 token=0x600BC87 RVA=0x9054E0");
        }

        [Token(Token = "0x600BC88")]
        [Address(RVA = "0x905520", Offset = "0x903F20", VA = "0x180905520")]
        internal MongoID _003C_002Ector_003Eb__41_1(KeyValuePair<EBodyModelPart, MongoID> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC88 token=0x600BC88 RVA=0x905520");
        }

        [Token(Token = "0x600BC89")]
        [Address(RVA = "0x905570", Offset = "0x903F70", VA = "0x180905570")]
        internal MongoID _003C_002Ector_003Eb__41_2(KeyValuePair<MongoID, TaskConditionCounter> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC89 token=0x600BC89 RVA=0x905570");
        }

        [Token(Token = "0x600BC8A")]
        [Address(RVA = "0x9055C0", Offset = "0x903FC0", VA = "0x1809055C0")]
        internal TaskConditionCounterDescriptor _003C_002Ector_003Eb__41_3(KeyValuePair<MongoID, TaskConditionCounter> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8A token=0x600BC8A RVA=0x9055C0");
        }

        [Token(Token = "0x600BC8B")]
        [Address(RVA = "0x905630", Offset = "0x904030", VA = "0x180905630")]
        internal MongoID _003C_002Ector_003Eb__41_4(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8B token=0x600BC8B RVA=0x905630");
        }

        [Token(Token = "0x600BC8C")]
        [Address(RVA = "0x905680", Offset = "0x904080", VA = "0x180905680")]
        internal byte _003C_002Ector_003Eb__41_5(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8C token=0x600BC8C RVA=0x905680");
        }

        [Token(Token = "0x600BC8D")]
        [Address(RVA = "0x9056C0", Offset = "0x9040C0", VA = "0x1809056C0")]
        internal MongoID _003C_002Ector_003Eb__41_6(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8D token=0x600BC8D RVA=0x9056C0");
        }

        [Token(Token = "0x600BC8E")]
        [Address(RVA = "0x905710", Offset = "0x904110", VA = "0x180905710")]
        internal int _003C_002Ector_003Eb__41_7(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8E token=0x600BC8E RVA=0x905710");
        }

        [Token(Token = "0x600BC8F")]
        [Address(RVA = "0x905750", Offset = "0x904150", VA = "0x180905750")]
        internal MongoID _003C_002Ector_003Eb__41_8(PrestigeStatusData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC8F token=0x600BC8F RVA=0x905750");
        }

        [Token(Token = "0x600BC90")]
        [Address(RVA = "0x905780", Offset = "0x904180", VA = "0x180905780")]
        internal int _003C_002Ector_003Eb__41_9(PrestigeStatusData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC90 token=0x600BC90 RVA=0x905780");
        }

        [Token(Token = "0x600BC91")]
        [Address(RVA = "0x9057A0", Offset = "0x9041A0", VA = "0x1809057A0")]
        internal MongoID _003C_002Ector_003Eb__41_10(KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC91 token=0x600BC91 RVA=0x9057A0");
        }

        [Token(Token = "0x600BC92")]
        [Address(RVA = "0x9057F0", Offset = "0x9041F0", VA = "0x1809057F0")]
        internal Profile.BattlePassDocumentLimitData _003C_002Ector_003Eb__41_11(
            KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData> pair
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC92 token=0x600BC92 RVA=0x9057F0");
        }

        [Token(Token = "0x600BC93")]
        [Address(RVA = "0x905830", Offset = "0x904230", VA = "0x180905830")]
        internal MongoID _003C_002Ector_003Eb__41_12(KeyValuePair<MongoID, Profile.TraderInfo> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC93 token=0x600BC93 RVA=0x905830");
        }

        [Token(Token = "0x600BC94")]
        [Address(RVA = "0x905880", Offset = "0x904280", VA = "0x180905880")]
        internal TraderInfoDescriptor _003C_002Ector_003Eb__41_13(KeyValuePair<MongoID, Profile.TraderInfo> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC94 token=0x600BC94 RVA=0x905880");
        }

        [Token(Token = "0x600BC95")]
        [Address(RVA = "0x905920", Offset = "0x904320", VA = "0x180905920")]
        internal MongoID _003C_002Ector_003Eb__41_14(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC95 token=0x600BC95 RVA=0x905920");
        }

        [Token(Token = "0x600BC96")]
        [Address(RVA = "0x905970", Offset = "0x904370", VA = "0x180905970")]
        internal int _003C_002Ector_003Eb__41_15(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC96 token=0x600BC96 RVA=0x905970");
        }

        [Token(Token = "0x600BC97")]
        [Address(RVA = "0x9059B0", Offset = "0x9043B0", VA = "0x1809059B0")]
        internal MongoID _003C_002Ector_003Eb__41_16(KeyValuePair<MongoID, bool> key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC97 token=0x600BC97 RVA=0x9059B0");
        }

        [Token(Token = "0x600BC98")]
        [Address(RVA = "0x905A00", Offset = "0x904400", VA = "0x180905A00")]
        internal bool _003C_002Ector_003Eb__41_17(KeyValuePair<MongoID, bool> value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC98 token=0x600BC98 RVA=0x905A00");
        }

        [Token(Token = "0x600BC99")]
        [Address(RVA = "0x905A40", Offset = "0x904440", VA = "0x180905A40")]
        internal ECustomizationType _003C_002Ector_003Eb__41_18(KeyValuePair<ECustomizationType, MongoID> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC99 token=0x600BC99 RVA=0x905A40");
        }

        [Token(Token = "0x600BC9A")]
        [Address(RVA = "0x905A80", Offset = "0x904480", VA = "0x180905A80")]
        internal MongoID? _003C_002Ector_003Eb__41_19(KeyValuePair<ECustomizationType, MongoID> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9A token=0x600BC9A RVA=0x905A80");
        }

        [Token(Token = "0x600BC9B")]
        [Address(RVA = "0x905B40", Offset = "0x904540", VA = "0x180905B40")]
        internal EBodyModelPart _003C_002Ector_003Eb__42_0(KeyValuePair<EBodyModelPart, MongoID> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9B token=0x600BC9B RVA=0x905B40");
        }

        [Token(Token = "0x600BC9C")]
        [Address(RVA = "0x905B80", Offset = "0x904580", VA = "0x180905B80")]
        internal MongoID _003C_002Ector_003Eb__42_1(KeyValuePair<EBodyModelPart, MongoID> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9C token=0x600BC9C RVA=0x905B80");
        }

        [Token(Token = "0x600BC9D")]
        [Address(RVA = "0x905BD0", Offset = "0x9045D0", VA = "0x180905BD0")]
        internal MongoID _003C_002Ector_003Eb__42_2(KeyValuePair<MongoID, TaskConditionCounter> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9D token=0x600BC9D RVA=0x905BD0");
        }

        [Token(Token = "0x600BC9E")]
        [Address(RVA = "0x905C20", Offset = "0x904620", VA = "0x180905C20")]
        internal TaskConditionCounterDescriptor _003C_002Ector_003Eb__42_3(KeyValuePair<MongoID, TaskConditionCounter> item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9E token=0x600BC9E RVA=0x905C20");
        }

        [Token(Token = "0x600BC9F")]
        [Address(RVA = "0x905C90", Offset = "0x904690", VA = "0x180905C90")]
        internal MongoID _003C_002Ector_003Eb__42_4(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC9F token=0x600BC9F RVA=0x905C90");
        }

        [Token(Token = "0x600BCA0")]
        [Address(RVA = "0x905CE0", Offset = "0x9046E0", VA = "0x180905CE0")]
        internal byte _003C_002Ector_003Eb__42_5(KeyValuePair<MongoID, EWishlistGroup> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA0 token=0x600BCA0 RVA=0x905CE0");
        }

        [Token(Token = "0x600BCA1")]
        [Address(RVA = "0x905D20", Offset = "0x904720", VA = "0x180905D20")]
        internal MongoID _003C_002Ector_003Eb__42_6(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA1 token=0x600BCA1 RVA=0x905D20");
        }

        [Token(Token = "0x600BCA2")]
        [Address(RVA = "0x905D70", Offset = "0x904770", VA = "0x180905D70")]
        internal int _003C_002Ector_003Eb__42_7(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA2 token=0x600BCA2 RVA=0x905D70");
        }

        [Token(Token = "0x600BCA3")]
        [Address(RVA = "0x905750", Offset = "0x904150", VA = "0x180905750")]
        internal MongoID _003C_002Ector_003Eb__42_8(PrestigeStatusData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA3 token=0x600BCA3 RVA=0x905750");
        }

        [Token(Token = "0x600BCA4")]
        [Address(RVA = "0x905780", Offset = "0x904180", VA = "0x180905780")]
        internal int _003C_002Ector_003Eb__42_9(PrestigeStatusData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA4 token=0x600BCA4 RVA=0x905780");
        }

        [Token(Token = "0x600BCA5")]
        [Address(RVA = "0x905DB0", Offset = "0x9047B0", VA = "0x180905DB0")]
        internal MongoID _003C_002Ector_003Eb__42_10(KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA5 token=0x600BCA5 RVA=0x905DB0");
        }

        [Token(Token = "0x600BCA6")]
        [Address(RVA = "0x905E00", Offset = "0x904800", VA = "0x180905E00")]
        internal Profile.BattlePassDocumentLimitData _003C_002Ector_003Eb__42_11(
            KeyValuePair<MongoID, Profile.BattlePassDocumentLimitData> pair
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA6 token=0x600BCA6 RVA=0x905E00");
        }

        [Token(Token = "0x600BCA7")]
        [Address(RVA = "0x905E40", Offset = "0x904840", VA = "0x180905E40")]
        internal MongoID _003C_002Ector_003Eb__42_12(KeyValuePair<MongoID, Profile.TraderInfo> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA7 token=0x600BCA7 RVA=0x905E40");
        }

        [Token(Token = "0x600BCA8")]
        [Address(RVA = "0x905E90", Offset = "0x904890", VA = "0x180905E90")]
        internal TraderInfoDescriptor _003C_002Ector_003Eb__42_13(KeyValuePair<MongoID, Profile.TraderInfo> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA8 token=0x600BCA8 RVA=0x905E90");
        }

        [Token(Token = "0x600BCA9")]
        [Address(RVA = "0x905F30", Offset = "0x904930", VA = "0x180905F30")]
        internal MongoID _003C_002Ector_003Eb__42_14(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCA9 token=0x600BCA9 RVA=0x905F30");
        }

        [Token(Token = "0x600BCAA")]
        [Address(RVA = "0x905F80", Offset = "0x904980", VA = "0x180905F80")]
        internal int _003C_002Ector_003Eb__42_15(KeyValuePair<MongoID, int> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAA token=0x600BCAA RVA=0x905F80");
        }

        [Token(Token = "0x600BCAB")]
        [Address(RVA = "0x905FC0", Offset = "0x9049C0", VA = "0x180905FC0")]
        internal MongoID _003C_002Ector_003Eb__42_16(KeyValuePair<MongoID, bool> key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAB token=0x600BCAB RVA=0x905FC0");
        }

        [Token(Token = "0x600BCAC")]
        [Address(RVA = "0x906010", Offset = "0x904A10", VA = "0x180906010")]
        internal bool _003C_002Ector_003Eb__42_17(KeyValuePair<MongoID, bool> value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAC token=0x600BCAC RVA=0x906010");
        }

        [Token(Token = "0x600BCAD")]
        [Address(RVA = "0x906050", Offset = "0x904A50", VA = "0x180906050")]
        internal ECustomizationType _003C_002Ector_003Eb__42_18(KeyValuePair<ECustomizationType, MongoID> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAD token=0x600BCAD RVA=0x906050");
        }

        [Token(Token = "0x600BCAE")]
        [Address(RVA = "0x906090", Offset = "0x904A90", VA = "0x180906090")]
        internal MongoID? _003C_002Ector_003Eb__42_19(KeyValuePair<ECustomizationType, MongoID> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAE token=0x600BCAE RVA=0x906090");
        }

        [Token(Token = "0x600BCAF")]
        [Address(RVA = "0x906150", Offset = "0x904B50", VA = "0x180906150")]
        internal bool _003COnJSONDeserialized_003Eb__45_0(KeyValuePair<ECustomizationType, MongoID?> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCAF token=0x600BCAF RVA=0x906150");
        }

        [Token(Token = "0x600BCB0")]
        [Address(RVA = "0x9061A0", Offset = "0x904BA0", VA = "0x1809061A0")]
        internal ECustomizationType _003COnJSONDeserialized_003Eb__45_1(KeyValuePair<ECustomizationType, MongoID?> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB0 token=0x600BCB0 RVA=0x9061A0");
        }

        [Token(Token = "0x600BCB1")]
        [Address(RVA = "0x9061E0", Offset = "0x904BE0", VA = "0x1809061E0")]
        internal MongoID? _003COnJSONDeserialized_003Eb__45_2(KeyValuePair<ECustomizationType, MongoID?> pair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BCB1 token=0x600BCB1 RVA=0x9061E0");
        }
    }

    [Token(Token = "0x400A693")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public MongoID Id;

    [Token(Token = "0x400A694")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("aid")]
    public string AccountId;

    [Token(Token = "0x400A695")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("savage")]
    public MongoID? PetId;

    [Token(Token = "0x400A696")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("karmaValue")]
    public float KarmaValue;

    [Token(Token = "0x400A697")]
    [FieldOffset(Offset = "0x58")]
    [JsonProperty("Info")]
    public ProfileInfoDescriptor Info;

    [Token(Token = "0x400A698")]
    [FieldOffset(Offset = "0x60")]
    [JsonProperty("Customization")]
    public Dictionary<EBodyModelPart, MongoID> Customization;

    [Token(Token = "0x400A699")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("MetaCustomization")]
    public Dictionary<ECustomizationType, MongoID?> MetaCustomization;

    [Token(Token = "0x400A69A")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("Encyclopedia")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public Dictionary<MongoID, bool> Encyclopedia;

    [Token(Token = "0x400A69B")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("Health")]
    [EFT.BinarySerialization.Nullable]
    [CanBeNull]
    public Profile.HealthInfo Health;

    [Token(Token = "0x400A69C")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("Inventory")]
    public InventoryDescriptor Inventory;

    [Token(Token = "0x400A69D")]
    [FieldOffset(Offset = "0x88")]
    [JsonProperty("InsuredItems")]
    public InsuredProfileItems[] InsuredItems;

    [Token(Token = "0x400A69E")]
    [FieldOffset(Offset = "0x90")]
    [JsonProperty("Skills")]
    public SkillsDescriptor Skills;

    [Token(Token = "0x400A69F")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("Notes")]
    public NotesManager.NotesDescriptor Notes;

    [Token(Token = "0x400A6A0")]
    [FieldOffset(Offset = "0xA0")]
    [JsonProperty("TaskConditionCounters")]
    public Dictionary<MongoID, TaskConditionCounterDescriptor> TaskConditionCounters;

    [Token(Token = "0x400A6A1")]
    [FieldOffset(Offset = "0xA8")]
    [JsonProperty("Quests")]
    public List<QuestStatusData> QuestsData;

    [Token(Token = "0x400A6A2")]
    [FieldOffset(Offset = "0xB0")]
    [JsonProperty("Achievements")]
    public Dictionary<MongoID, int> AchievementsData;

    [Token(Token = "0x400A6A3")]
    [FieldOffset(Offset = "0xB8")]
    [JsonProperty("Prestige")]
    public Dictionary<MongoID, int> PrestigeData;

    [Token(Token = "0x400A6A4")]
    [FieldOffset(Offset = "0xC0")]
    [JsonProperty("Variables")]
    public Dictionary<MongoID, int> VariableData;

    [Token(Token = "0x400A6A5")]
    [FieldOffset(Offset = "0xC8")]
    [JsonProperty("SeasonalPerks")]
    public HashSet<MongoID> PerkIds;

    [Token(Token = "0x400A6A6")]
    [FieldOffset(Offset = "0xD0")]
    [JsonProperty("SeasonalPerkEffectParameters")]
    public SeasonalPerkEffectParametersData PerkEffectParameters;

    [Token(Token = "0x400A6A7")]
    [FieldOffset(Offset = "0xD8")]
    [JsonProperty("SeasonalRewards")]
    public Dictionary<MongoID, SeasonalRewardData> SeasonalRewards;

    [Token(Token = "0x400A6A8")]
    [FieldOffset(Offset = "0xE0")]
    [JsonProperty("moneyTransferLimitData")]
    public Profile.MoneyTransferLimitData TransferLimitData;

    [Token(Token = "0x400A6A9")]
    [FieldOffset(Offset = "0xE8")]
    [JsonProperty("battlePassDocumentLimitData")]
    public Dictionary<MongoID, Profile.BattlePassDocumentLimitData> BattlePassDocumentLimitData;

    [Token(Token = "0x400A6AA")]
    [FieldOffset(Offset = "0xF0")]
    [JsonProperty("Bonuses")]
    public BonusDescriptor[] Bonuses;

    [Token(Token = "0x400A6AB")]
    [FieldOffset(Offset = "0xF8")]
    [JsonProperty("Hideout")]
    [IgnoreBinarySerialization]
    public HideoutInfo Hideout;

    [Token(Token = "0x400A6AC")]
    [FieldOffset(Offset = "0x100")]
    [JsonProperty("RagfairInfo")]
    [IgnoreBinarySerialization]
    public ProfileRagfairInfo RagfairInfo;

    [Token(Token = "0x400A6AD")]
    [FieldOffset(Offset = "0x108")]
    [JsonProperty("UnlockedInfo")]
    [IgnoreBinarySerialization]
    public Profile.UnlockedInfo UnlockedRecipeInfo;

    [Token(Token = "0x400A6AE")]
    [FieldOffset(Offset = "0x110")]
    [JsonProperty("WishList")]
    public Dictionary<MongoID, byte> WishList;

    [Token(Token = "0x400A6AF")]
    [FieldOffset(Offset = "0x118")]
    [JsonProperty("Stats")]
    public ProfileStatsSeparatorDescriptor Stats;

    [Token(Token = "0x400A6B0")]
    [FieldOffset(Offset = "0x120")]
    [JsonProperty("CheckedMagazines")]
    public Dictionary<MongoID, int> CheckedMagazines;

    [Token(Token = "0x400A6B1")]
    [FieldOffset(Offset = "0x128")]
    [JsonProperty("CheckedChambers")]
    public List<MongoID> CheckedChambers;

    [Token(Token = "0x400A6B2")]
    [FieldOffset(Offset = "0x130")]
    [JsonProperty("TradersInfo")]
    public Dictionary<MongoID, TraderInfoDescriptor> TradersInfo;

    [Token(Token = "0x400A6B3")]
    [FieldOffset(Offset = "0x138")]
    [JsonProperty("CompletableItems")]
    public Dictionary<MongoID, bool> CompletableItems;

    [Token(Token = "0x400A6B4")]
    [FieldOffset(Offset = "0x140")]
    [JsonProperty("QuestNotes")]
    public Dictionary<MongoID, bool> QuestNotes;

    [Token(Token = "0x400A6B5")]
    [FieldOffset(Offset = "0x148")]
    [JsonProperty("ReadQuestData")]
    public HashSet<MongoID> ReadQuestData;

    [Token(Token = "0x400A6B6")]
    [FieldOffset(Offset = "0x150")]
    [JsonProperty("Ending")]
    public EndingInfo Ending;

    [Token(Token = "0x400A6B7")]
    [FieldOffset(Offset = "0x158")]
    [JsonProperty("UnlockedLocations")]
    public HashSet<string> UnlockedLocations;

    [Token(Token = "0x400A6B8")]
    [FieldOffset(Offset = "0x160")]
    [JsonProperty("BattlePassUniversalDocumentBalance")]
    public int UniversalDocuments;

    [Token(Token = "0x400A6B9")]
    [FieldOffset(Offset = "0x168")]
    [JsonProperty("BattlePassProgress", NullValueHandling = NullValueHandling.Ignore)]
    public List<BattlePassProgressData> BattlePassProgress;

    [Token(Token = "0x400A6BA")]
    [FieldOffset(Offset = "0x170")]
    [JsonProperty("PDT")]
    [IgnoreBinarySerialization]
    [CanBeNull]
    public PdtProfileRelationsDescriptor Pdt;

    [Token(Token = "0x600BC7F")]
    [Address(RVA = "0x8FE720", Offset = "0x8FD120", VA = "0x1808FE720")]
    public ProfileDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC7F token=0x600BC7F RVA=0x8FE720");
    }

    [Token(Token = "0x600BC80")]
    [Address(RVA = "0x8FF820", Offset = "0x8FE220", VA = "0x1808FF820")]
    public ProfileDescriptor(Profile profile, ISearchController searchController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC80 token=0x600BC80 RVA=0x8FF820");
    }

    [Token(Token = "0x600BC81")]
    [Address(RVA = "0x9021E0", Offset = "0x900BE0", VA = "0x1809021E0")]
    public ProfileDescriptor(Profile profile, Profile donorProfileForSavage, ISearchController searchController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC81 token=0x600BC81 RVA=0x9021E0");
    }

    [Token(Token = "0x600BC82")]
    [Address(RVA = "0x904C20", Offset = "0x903620", VA = "0x180904C20")]
    public void ApplyPdtToInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC82 token=0x600BC82 RVA=0x904C20");
    }

    [Token(Token = "0x600BC83")]
    [Address(RVA = "0x904CE0", Offset = "0x9036E0", VA = "0x180904CE0")]
    private static PdtProfileRelationsDescriptor CreatePdt(ProfileInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC83 token=0x600BC83 RVA=0x904CE0");
    }

    [Token(Token = "0x600BC84")]
    [Address(RVA = "0x904E40", Offset = "0x903840", VA = "0x180904E40")]
    [OnDeserialized]
    private void OnJSONDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC84 token=0x600BC84 RVA=0x904E40");
    }
}
