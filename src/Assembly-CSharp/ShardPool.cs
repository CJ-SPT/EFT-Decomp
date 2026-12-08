// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E7E")]
public class ShardPool : MonoBehaviour
{
    [Token(Token = "0x4005967")]
    [FieldOffset(Offset = "0x0")]
    private static ShardPool pool;

    [Token(Token = "0x4005968")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    [SerializeField]
    private Shard[] shards;

    [Token(Token = "0x4005969")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int maxPoolSize;

    [Token(Token = "0x400596A")]
    [FieldOffset(Offset = "0x2C")]
    private int nextFreeShard;

    [Token(Token = "0x17000F23")]
    public static int ShardsUsed
    {
        [Token(Token = "0x600627C")]
        [Address(RVA = "0x2056980", Offset = "0x2055380", VA = "0x182056980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600627C token=0x600627C RVA=0x2056980"); }
    }

    [Token(Token = "0x17000F24")]
    public bool IsPopulated
    {
        [Token(Token = "0x600627D")]
        [Address(RVA = "0x7B4480", Offset = "0x7B2E80", VA = "0x1807B4480")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600627D token=0x600627D RVA=0x7B4480"); }
    }

    [Token(Token = "0x17000F25")]
    public static Shard NextShard
    {
        [Token(Token = "0x600627E")]
        [Address(RVA = "0x20569D0", Offset = "0x20553D0", VA = "0x1820569D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600627E token=0x600627E RVA=0x20569D0"); }
    }

    [Token(Token = "0x17000F26")]
    private static bool CanGetNextShard
    {
        [Token(Token = "0x600627F")]
        [Address(RVA = "0x2056A90", Offset = "0x2055490", VA = "0x182056A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600627F token=0x600627F RVA=0x2056A90"); }
    }

    [Token(Token = "0x6006280")]
    [Address(RVA = "0x2056AF0", Offset = "0x20554F0", VA = "0x182056AF0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006280 token=0x6006280 RVA=0x2056AF0");
    }

    [Token(Token = "0x6006281")]
    [Address(RVA = "0x2056B90", Offset = "0x2055590", VA = "0x182056B90")]
    public static void CheckPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006281 token=0x6006281 RVA=0x2056B90");
    }

    [Token(Token = "0x6006282")]
    [Address(RVA = "0x2056CA0", Offset = "0x20556A0", VA = "0x182056CA0")]
    private static void FindPoolInScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006282 token=0x6006282 RVA=0x2056CA0");
    }

    [Token(Token = "0x6006283")]
    [Address(RVA = "0x2056FC0", Offset = "0x20559C0", VA = "0x182056FC0")]
    public void PopulatePool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006283 token=0x6006283 RVA=0x2056FC0");
    }

    [Token(Token = "0x6006284")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ShardPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006284 token=0x6006284 RVA=0x6C3700");
    }
}
