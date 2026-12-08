// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001885")]
public sealed class BossSpawnDelayModel : SpawnDelayModel<BossSpawnDelayModel>
{
    [Serializable]
    [Token(Token = "0x2001886")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4009203")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4009204")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Profile, WildSpawnType> _003C_003E9__4_0;

        [Token(Token = "0x6009C70")]
        [Address(RVA = "0x2560B20", Offset = "0x255F520", VA = "0x182560B20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C70 token=0x6009C70 RVA=0x2560B20");
        }

        [Token(Token = "0x6009C71")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C71 token=0x6009C71 RVA=0x6C2000");
        }

        [Token(Token = "0x6009C72")]
        [Address(RVA = "0x2560BC0", Offset = "0x255F5C0", VA = "0x182560BC0")]
        internal WildSpawnType _003CToString_003Eb__4_0(Profile profile)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C72 token=0x6009C72 RVA=0x2560BC0");
        }
    }

    [Token(Token = "0x4009201")]
    [FieldOffset(Offset = "0x40")]
    public readonly BossLocationSpawn Wave;

    [Token(Token = "0x4009202")]
    [FieldOffset(Offset = "0x48")]
    public readonly BotSpawnParams SpawnParams;

    [Token(Token = "0x6009C6D")]
    [Address(RVA = "0x25605C0", Offset = "0x255EFC0", VA = "0x1825605C0")]
    public BossSpawnDelayModel(
        BossLocationSpawn wave,
        BotSpawnParams spawnParams,
        int count,
        BotCreationData creationData,
        Action<BossSpawnDelayModel> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C6D token=0x6009C6D RVA=0x25605C0");
    }

    [Token(Token = "0x6009C6E")]
    [Address(RVA = "0x25606E0", Offset = "0x255F0E0", VA = "0x1825606E0", Slot = "14")]
    public override string ZoneName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C6E token=0x6009C6E RVA=0x25606E0");
    }

    [Token(Token = "0x6009C6F")]
    [Address(RVA = "0x2560700", Offset = "0x255F100", VA = "0x182560700", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009C6F token=0x6009C6F RVA=0x2560700");
    }
}
