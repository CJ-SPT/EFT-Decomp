// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x2001081")]
public class ChatMessagesList
{
    [Token(Token = "0x2001082")]
    public class ChatMessageParamsSerializer : ISerializer<DialogueChatMessage.ChatMessageParams>
    {
        [Serializable]
        [Token(Token = "0x2001083")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4006610")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4006611")]
            [FieldOffset(Offset = "0x8")]
            public static Func<string, UpdatableChatMember> _003C_003E9__6_0;

            [Token(Token = "0x6006DBA")]
            [Address(RVA = "0x219AAD0", Offset = "0x21994D0", VA = "0x18219AAD0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DBA token=0x6006DBA RVA=0x219AAD0");
            }

            [Token(Token = "0x6006DBB")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DBB token=0x6006DBB RVA=0x6C2000");
            }

            [Token(Token = "0x6006DBC")]
            [Address(RVA = "0x219AB70", Offset = "0x2199570", VA = "0x18219AB70")]
            internal UpdatableChatMember _003CGetChatMember_003Eb__6_0(string id)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DBC token=0x6006DBC RVA=0x219AB70");
            }
        }

        [Token(Token = "0x400660B")]
        [FieldOffset(Offset = "0x10")]
        public string Action;

        [Token(Token = "0x400660C")]
        [FieldOffset(Offset = "0x18")]
        public string uid;

        [Token(Token = "0x400660D")]
        [FieldOffset(Offset = "0x20")]
        public string uid2;

        [Token(Token = "0x400660E")]
        [FieldOffset(Offset = "0x28")]
        public string[] users;

        [Token(Token = "0x400660F")]
        [FieldOffset(Offset = "0x30")]
        public UpdatableChatMember profile;

        [Token(Token = "0x6006DB6")]
        [Address(RVA = "0x219A490", Offset = "0x2198E90", VA = "0x18219A490", Slot = "4")]
        public DialogueChatMessage.ChatMessageParams Deserialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB6 token=0x6006DB6 RVA=0x219A490");
        }

        [Token(Token = "0x6006DB7")]
        [Address(RVA = "0x219A930", Offset = "0x2199330", VA = "0x18219A930")]
        private UpdatableChatMember GetChatMember(string memberId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB7 token=0x6006DB7 RVA=0x219A930");
        }

        [Token(Token = "0x6006DB8")]
        [Address(RVA = "0x219AA90", Offset = "0x2199490", VA = "0x18219AA90", Slot = "5")]
        public object Serialize(DialogueChatMessage.ChatMessageParams t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB8 token=0x6006DB8 RVA=0x219AA90");
        }

        [Token(Token = "0x6006DB9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChatMessageParamsSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB9 token=0x6006DB9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001084")]
    public class ChatMessageAttachmentSerializer : ISerializer<ChatMessageItems>
    {
        [Serializable]
        [Token(Token = "0x2001085")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4006614")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4006615")]
            [FieldOffset(Offset = "0x8")]
            public static Func<FlatItem, bool> _003C_003E9__8_0;

            [Token(Token = "0x6006DC4")]
            [Address(RVA = "0x219B1D0", Offset = "0x2199BD0", VA = "0x18219B1D0")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC4 token=0x6006DC4 RVA=0x219B1D0");
            }

            [Token(Token = "0x6006DC5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC5 token=0x6006DC5 RVA=0x6C2000");
            }

            [Token(Token = "0x6006DC6")]
            [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
            internal bool _003CDeserialize_003Eb__8_0(FlatItem x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC6 token=0x6006DC6 RVA=0x76A2A0");
            }
        }

        [Token(Token = "0x4006612")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private MongoID StashId__BackingField;

        [Token(Token = "0x4006613")]
        [FieldOffset(Offset = "0x28")]
        [CompilerGenerated]
        private FlatItem[] Items__BackingField;

        [Token(Token = "0x170010AF")]
        [JsonProperty("stash")]
        public MongoID StashId
        {
            [Token(Token = "0x6006DBD")]
            [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DBD token=0x6006DBD RVA=0x7FA000"); }
            [Token(Token = "0x6006DBE")]
            [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DBE token=0x6006DBE RVA=0x7FA020"); }
        }

        [Token(Token = "0x170010B0")]
        [JsonProperty("data")]
        public FlatItem[] Items
        {
            [Token(Token = "0x6006DBF")]
            [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06006DBF nativeRVA=0x7246A0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Items__BackingField;
            }
            [Token(Token = "0x6006DC0")]
            [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC0 token=0x6006DC0 RVA=0x7246B0"); }
        }

        [Token(Token = "0x6006DC1")]
        [Address(RVA = "0x219ABD0", Offset = "0x21995D0", VA = "0x18219ABD0", Slot = "4")]
        public ChatMessageItems Deserialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC1 token=0x6006DC1 RVA=0x219ABD0");
        }

        [Token(Token = "0x6006DC2")]
        [Address(RVA = "0x219B190", Offset = "0x2199B90", VA = "0x18219B190", Slot = "5")]
        public object Serialize(ChatMessageItems t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC2 token=0x6006DC2 RVA=0x219B190");
        }

        [Token(Token = "0x6006DC3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChatMessageAttachmentSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC3 token=0x6006DC3 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001086")]
    public class DialogueChatMessageSerializer : ISerializer<DialogueChatMessage>
    {
        [Serializable]
        [Token(Token = "0x2001087")]
        [CompilerGenerated]
        private sealed class _003C_003Ec
        {
            [Token(Token = "0x4006623")]
            [FieldOffset(Offset = "0x0")]
            public static readonly _003C_003Ec _003C_003E9;

            [Token(Token = "0x4006624")]
            [FieldOffset(Offset = "0x8")]
            public static Func<string, UpdatableChatMember> _003C_003E9__13_1;

            [Token(Token = "0x6006DCC")]
            [Address(RVA = "0x219BC40", Offset = "0x219A640", VA = "0x18219BC40")]
            static _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DCC token=0x6006DCC RVA=0x219BC40");
            }

            [Token(Token = "0x6006DCD")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DCD token=0x6006DCD RVA=0x6C2000");
            }

            [Token(Token = "0x6006DCE")]
            [Address(RVA = "0x219BCE0", Offset = "0x219A6E0", VA = "0x18219BCE0")]
            internal UpdatableChatMember _003CDeserialize_003Eb__13_1(string id)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DCE token=0x6006DCE RVA=0x219BCE0");
            }
        }

        [Token(Token = "0x4006616")]
        [FieldOffset(Offset = "0x10")]
        public string _id;

        [Token(Token = "0x4006617")]
        [FieldOffset(Offset = "0x18")]
        public string templateId;

        [Token(Token = "0x4006618")]
        [FieldOffset(Offset = "0x20")]
        public ChatMessageSystemData systemData;

        [Token(Token = "0x4006619")]
        [FieldOffset(Offset = "0x28")]
        public int type;

        [Token(Token = "0x400661A")]
        [FieldOffset(Offset = "0x30")]
        public string text;

        [Token(Token = "0x400661B")]
        [FieldOffset(Offset = "0x38")]
        public double dt;

        [Token(Token = "0x400661C")]
        [FieldOffset(Offset = "0x40")]
        public string uid;

        [Token(Token = "0x400661D")]
        [FieldOffset(Offset = "0x48")]
        public bool hasRewards;

        [Token(Token = "0x400661E")]
        [FieldOffset(Offset = "0x50")]
        public long maxStorageTime;

        [Token(Token = "0x400661F")]
        [FieldOffset(Offset = "0x58")]
        public DialogueChatMessage replyTo;

        [Token(Token = "0x4006620")]
        [FieldOffset(Offset = "0x60")]
        public DialogueChatMessage.ChatMessageParams @params;

        [Token(Token = "0x4006621")]
        [FieldOffset(Offset = "0x68")]
        public ChatMessageItems items;

        [Token(Token = "0x4006622")]
        [FieldOffset(Offset = "0x70")]
        public ProfileChangeEvent[] ProfileChangeEvents;

        [Token(Token = "0x6006DC7")]
        [Address(RVA = "0x219B270", Offset = "0x2199C70", VA = "0x18219B270", Slot = "4")]
        public DialogueChatMessage Deserialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC7 token=0x6006DC7 RVA=0x219B270");
        }

        [Token(Token = "0x6006DC8")]
        [Address(RVA = "0x219B460", Offset = "0x2199E60", VA = "0x18219B460", Slot = "5")]
        public object Serialize(DialogueChatMessage t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC8 token=0x6006DC8 RVA=0x219B460");
        }

        [Token(Token = "0x6006DC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public DialogueChatMessageSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DC9 token=0x6006DC9 RVA=0x6C2000");
        }

        [Token(Token = "0x6006DCA")]
        [Address(RVA = "0x219B4A0", Offset = "0x2199EA0", VA = "0x18219B4A0")]
        [CompilerGenerated]
        private DialogueChatMessage _003CDeserialize_003Eb__13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DCA token=0x6006DCA RVA=0x219B4A0");
        }

        [Token(Token = "0x6006DCB")]
        [Address(RVA = "0x219BBD0", Offset = "0x219A5D0", VA = "0x18219BBD0")]
        [CompilerGenerated]
        private void _003CDeserialize_003Eb__13_2(ProfileChangeEvent @event)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DCB token=0x6006DCB RVA=0x219BBD0");
        }
    }

    [Token(Token = "0x4006608")]
    [FieldOffset(Offset = "0x10")]
    public DialogueChatMessage[] messages;

    [Token(Token = "0x4006609")]
    [FieldOffset(Offset = "0x18")]
    public UpdatableChatMember[] profiles;

    [Token(Token = "0x400660A")]
    [FieldOffset(Offset = "0x20")]
    public bool hasMessagesWithRewards;

    [Token(Token = "0x6006DB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChatMessagesList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB5 token=0x6006DB5 RVA=0x6C2000");
    }
}
