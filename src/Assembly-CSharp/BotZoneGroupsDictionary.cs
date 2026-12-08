// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005BB")]
public class BotZoneGroupsDictionary : Dictionary<BotZone, BotZoneGroups>
{
    [Serializable]
    [Token(Token = "0x20005BC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001F30")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001F31")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BotsGroup, int> _003C_003E9__3_0;

        [Token(Token = "0x6002AAA")]
        [Address(RVA = "0x1B398F0", Offset = "0x1B382F0", VA = "0x181B398F0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AAA token=0x6002AAA RVA=0x1B398F0");
        }

        [Token(Token = "0x6002AAB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AAB token=0x6002AAB RVA=0x6C2000");
        }

        [Token(Token = "0x6002AAC")]
        [Address(RVA = "0x1B39990", Offset = "0x1B38390", VA = "0x181B39990")]
        internal int _003CTryGetValue_003Eb__3_0(BotsGroup x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AAC token=0x6002AAC RVA=0x1B39990");
        }
    }

    [Token(Token = "0x4001F2F")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<BotsGroup> m_OnAddGroup;

    [Token(Token = "0x14000053")]
    public event Action<BotsGroup> OnAddGroup
    {
        [Token(Token = "0x6002AA4")]
        [Address(RVA = "0x1B39000", Offset = "0x1B37A00", VA = "0x181B39000")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA4 token=0x6002AA4 RVA=0x1B39000"); }
        [Token(Token = "0x6002AA5")]
        [Address(RVA = "0x1B39110", Offset = "0x1B37B10", VA = "0x181B39110")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA5 token=0x6002AA5 RVA=0x1B39110"); }
    }

    [Token(Token = "0x6002AA6")]
    [Address(RVA = "0x1B39220", Offset = "0x1B37C20", VA = "0x181B39220")]
    public bool TryGetValue(BotZone zone, EPlayerSide side, WildSpawnType spawnType, out BotsGroup group, bool isBossOrFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA6 token=0x6002AA6 RVA=0x1B39220");
    }

    [Token(Token = "0x6002AA7")]
    [Address(RVA = "0x1B395C0", Offset = "0x1B37FC0", VA = "0x181B395C0")]
    public void Add(BotZone zone, EPlayerSide side, BotsGroup gr, bool isBossOrFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA7 token=0x6002AA7 RVA=0x1B395C0");
    }

    [Token(Token = "0x6002AA8")]
    [Address(RVA = "0x1B39720", Offset = "0x1B38120", VA = "0x181B39720")]
    public void AddNoKey(BotsGroup gr, BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA8 token=0x6002AA8 RVA=0x1B39720");
    }

    [Token(Token = "0x6002AA9")]
    [Address(RVA = "0x1B398B0", Offset = "0x1B382B0", VA = "0x181B398B0")]
    public BotZoneGroupsDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA9 token=0x6002AA9 RVA=0x1B398B0");
    }
}
