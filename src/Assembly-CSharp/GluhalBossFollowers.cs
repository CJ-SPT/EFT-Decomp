// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200030C")]
public class GluhalBossFollowers : BotBossFollowers
{
    [Token(Token = "0x4000FC5")]
    public const string COMEZONE_TO_REINFORSMENTS_ID = "TrainZone";

    [Token(Token = "0x4000FC6")]
    public const string EVENT_TO_REINFORSMENTS_ID = "455";

    [Token(Token = "0x4000FC7")]
    public const int EXIT_TO_REINFORSMENTS_ID = 435;

    [Token(Token = "0x4000FC8")]
    [FieldOffset(Offset = "0x30")]
    private bool _reinforsmentsByCountComplete;

    [Token(Token = "0x4000FC9")]
    [FieldOffset(Offset = "0x31")]
    private bool _canUseReinforsments;

    [Token(Token = "0x4000FCA")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<WildSpawnType, List<IBotOwner>> _curtCount;

    [Token(Token = "0x4000FCB")]
    [FieldOffset(Offset = "0x40")]
    private readonly Dictionary<WildSpawnType, int> _targetCount;

    [Token(Token = "0x17000484")]
    public int SECURITY
    {
        [Token(Token = "0x6001370")]
        [Address(RVA = "0x8B70E0", Offset = "0x8B5AE0", VA = "0x1808B70E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001370 token=0x6001370 RVA=0x8B70E0"); }
    }

    [Token(Token = "0x17000485")]
    public int ASSAULT
    {
        [Token(Token = "0x6001371")]
        [Address(RVA = "0x8B7120", Offset = "0x8B5B20", VA = "0x1808B7120")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001371 token=0x6001371 RVA=0x8B7120"); }
    }

    [Token(Token = "0x17000486")]
    public int SCOUT
    {
        [Token(Token = "0x6001372")]
        [Address(RVA = "0x8B7160", Offset = "0x8B5B60", VA = "0x1808B7160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001372 token=0x6001372 RVA=0x8B7160"); }
    }

    [Token(Token = "0x17000487")]
    public int SNIPE
    {
        [Token(Token = "0x6001373")]
        [Address(RVA = "0x8B71A0", Offset = "0x8B5BA0", VA = "0x1808B71A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001373 token=0x6001373 RVA=0x8B71A0"); }
    }

    [Token(Token = "0x17000488")]
    public override int TargetFollowersCount
    {
        [Token(Token = "0x6001374")]
        [Address(RVA = "0x8B71E0", Offset = "0x8B5BE0", VA = "0x1808B71E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001374 token=0x6001374 RVA=0x8B71E0"); }
    }

    [Token(Token = "0x6001375")]
    [Address(RVA = "0x8B7260", Offset = "0x8B5C60", VA = "0x1808B7260")]
    public GluhalBossFollowers([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001375 token=0x6001375 RVA=0x8B7260");
    }

    [Token(Token = "0x6001376")]
    [Address(RVA = "0x8B7720", Offset = "0x8B6120", VA = "0x1808B7720", Slot = "7")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001376 token=0x6001376 RVA=0x8B7720");
    }

    [Token(Token = "0x6001377")]
    [Address(RVA = "0x8B7BE0", Offset = "0x8B65E0", VA = "0x1808B7BE0", Slot = "9")]
    public override void AddFollower(IBotOwner botFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001377 token=0x6001377 RVA=0x8B7BE0");
    }

    [Token(Token = "0x6001378")]
    [Address(RVA = "0x8B8340", Offset = "0x8B6D40", VA = "0x1808B8340", Slot = "11")]
    public override List<string> DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001378 token=0x6001378 RVA=0x8B8340");
    }

    [Token(Token = "0x6001379")]
    [Address(RVA = "0x8B89D0", Offset = "0x8B73D0", VA = "0x1808B89D0", Slot = "10")]
    public override void Remove(BotOwner botFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001379 token=0x6001379 RVA=0x8B89D0");
    }

    [Token(Token = "0x600137A")]
    [Address(RVA = "0x8B8D80", Offset = "0x8B7780", VA = "0x1808B8D80", Slot = "12")]
    public override void CheckFollowers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137A token=0x600137A RVA=0x8B8D80");
    }

    [Token(Token = "0x600137B")]
    [Address(RVA = "0x8B8E70", Offset = "0x8B7870", VA = "0x1808B8E70", Slot = "8")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137B token=0x600137B RVA=0x8B8E70");
    }

    [Token(Token = "0x600137C")]
    [Address(RVA = "0x8B9060", Offset = "0x8B7A60", VA = "0x1808B9060")]
    private void PlayerComeToPlace(string obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137C token=0x600137C RVA=0x8B9060");
    }

    [Token(Token = "0x600137D")]
    [Address(RVA = "0x8B91A0", Offset = "0x8B7BA0", VA = "0x1808B91A0")]
    private void OnEvent(string obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137D token=0x600137D RVA=0x8B91A0");
    }

    [Token(Token = "0x600137E")]
    [Address(RVA = "0x8B92E0", Offset = "0x8B7CE0", VA = "0x1808B92E0")]
    private void OnExitActivated(int obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137E token=0x600137E RVA=0x8B92E0");
    }

    [Token(Token = "0x600137F")]
    [Address(RVA = "0x8B93D0", Offset = "0x8B7DD0", VA = "0x1808B93D0")]
    private void OnReinforcementsTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600137F token=0x600137F RVA=0x8B93D0");
    }

    [Token(Token = "0x6001380")]
    [Address(RVA = "0x8B93E0", Offset = "0x8B7DE0", VA = "0x1808B93E0")]
    private void AskReinforcements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001380 token=0x6001380 RVA=0x8B93E0");
    }

    [Token(Token = "0x6001381")]
    [Address(RVA = "0x8B9920", Offset = "0x8B8320", VA = "0x1808B9920", Slot = "13")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001381 token=0x6001381 RVA=0x8B9920");
    }
}
