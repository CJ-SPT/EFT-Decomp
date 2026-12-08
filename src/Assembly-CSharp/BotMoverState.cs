// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000523")]
public class BotMoverState
{
    [Token(Token = "0x4001C6C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly BotPathController PathController__BackingField;

    [Token(Token = "0x4001C6D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly EBotMoverState State__BackingField;

    [Token(Token = "0x4001C6E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly BotPathFinderCorePoints PathFinder__BackingField;

    [Token(Token = "0x4001C6F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3? LastTargetPoint__BackingField;

    [Token(Token = "0x17000621")]
    public BotPathController PathController
    {
        [Token(Token = "0x6002664")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002664 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PathController__BackingField;
        }
    }

    [Token(Token = "0x17000622")]
    public EBotMoverState State
    {
        [Token(Token = "0x6002665")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002665 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.State__BackingField;
        }
    }

    [Token(Token = "0x17000623")]
    public BotPathFinderCorePoints PathFinder
    {
        [Token(Token = "0x6002666")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002666 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PathFinder__BackingField;
        }
    }

    [Token(Token = "0x17000624")]
    public Vector3? LastTargetPoint
    {
        [Token(Token = "0x6002667")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002667 token=0x6002667 RVA=0xCE8870"); }
        [Token(Token = "0x6002668")]
        [Address(RVA = "0xE83400", Offset = "0xE81E00", VA = "0x180E83400")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002668 token=0x6002668 RVA=0xE83400"); }
    }

    [Token(Token = "0x6002669")]
    [Address(RVA = "0x1AD27D0", Offset = "0x1AD11D0", VA = "0x181AD27D0")]
    public BotMoverState(BotOwner owner, EBotMoverState state, BotMover botMover, AICoversData covers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002669 token=0x6002669 RVA=0x1AD27D0");
    }
}
