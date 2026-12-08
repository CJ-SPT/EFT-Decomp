// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C74")]
[GenerateBinarySerialization]
public sealed class SkillsDescriptor
{
    [Token(Token = "0x2001C75")]
    [GenerateBinarySerialization]
    public sealed class SkillInfoDescriptor
    {
        [Token(Token = "0x400A66E")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Id")]
        public ESkillId Id;

        [Token(Token = "0x400A66F")]
        [FieldOffset(Offset = "0x14")]
        [JsonProperty("Progress")]
        public float Progress;

        [Token(Token = "0x400A670")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("PointsEarnedDuringSession")]
        public float PointsEarnedDuringSession;

        [Token(Token = "0x400A671")]
        [FieldOffset(Offset = "0x1C")]
        [JsonProperty("LastAccess")]
        public int LastAccess;

        [Token(Token = "0x600BC63")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SkillInfoDescriptor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC63 token=0x600BC63 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001C76")]
    [GenerateBinarySerialization]
    public sealed class MasteringInfoDescriptor
    {
        [Token(Token = "0x400A672")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Id")]
        public string Id;

        [Token(Token = "0x400A673")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Progress")]
        public float Progress;

        [Token(Token = "0x400A674")]
        [FieldOffset(Offset = "0x1C")]
        [JsonProperty("KillCount")]
        public int KillCount;

        [Token(Token = "0x600BC64")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MasteringInfoDescriptor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC64 token=0x600BC64 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2001C77")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A675")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A676")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Skill, SkillInfoDescriptor> _003C_003E9__5_0;

        [Token(Token = "0x400A677")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<string, Mastering>, MasteringInfoDescriptor> _003C_003E9__5_1;

        [Token(Token = "0x600BC65")]
        [Address(RVA = "0x8FC3D0", Offset = "0x8FADD0", VA = "0x1808FC3D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC65 token=0x600BC65 RVA=0x8FC3D0");
        }

        [Token(Token = "0x600BC66")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC66 token=0x600BC66 RVA=0x6C2000");
        }

        [Token(Token = "0x600BC67")]
        [Address(RVA = "0x8FC470", Offset = "0x8FAE70", VA = "0x1808FC470")]
        internal SkillInfoDescriptor _003C_002Ector_003Eb__5_0(Skill skill)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC67 token=0x600BC67 RVA=0x8FC470");
        }

        [Token(Token = "0x600BC68")]
        [Address(RVA = "0x8FC560", Offset = "0x8FAF60", VA = "0x1808FC560")]
        internal MasteringInfoDescriptor _003C_002Ector_003Eb__5_1(KeyValuePair<string, Mastering> m)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC68 token=0x600BC68 RVA=0x8FC560");
        }
    }

    [Token(Token = "0x400A66C")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Common")]
    public SkillInfoDescriptor[] Common;

    [Token(Token = "0x400A66D")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("Mastering")]
    public MasteringInfoDescriptor[] Mastering;

    [Token(Token = "0x600BC61")]
    [Address(RVA = "0x8FBC70", Offset = "0x8FA670", VA = "0x1808FBC70")]
    public SkillsDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC61 token=0x600BC61 RVA=0x8FBC70");
    }

    [Token(Token = "0x600BC62")]
    [Address(RVA = "0x8FBDF0", Offset = "0x8FA7F0", VA = "0x1808FBDF0")]
    public SkillsDescriptor(SkillManager skillManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC62 token=0x600BC62 RVA=0x8FBDF0");
    }
}
