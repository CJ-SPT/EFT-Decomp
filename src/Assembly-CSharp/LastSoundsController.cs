// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005DA")]
public class LastSoundsController
{
    [Token(Token = "0x4001FE3")]
    private const float DIST_IS_KILLER_SQR = 25f;

    [Token(Token = "0x4001FE4")]
    private const int neutralSoundsCount = 100;

    [Token(Token = "0x4001FE5")]
    private const int neutralSoundsCountHalf = 50;

    [Token(Token = "0x4001FE6")]
    private const float OlD_TIME = 5f;

    [Token(Token = "0x4001FE7")]
    [FieldOffset(Offset = "0x10")]
    public NeutralSound[] NeutralSounds;

    [Token(Token = "0x4001FE8")]
    [FieldOffset(Offset = "0x18")]
    private int _lastNeutralSoundIndex;

    [Token(Token = "0x4001FE9")]
    [FieldOffset(Offset = "0x1C")]
    private bool isCycle;

    [Token(Token = "0x4001FEA")]
    [FieldOffset(Offset = "0x20")]
    private BotsGroup _group;

    [Token(Token = "0x4001FEB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private ZeroGoalTarget ZeroGoalTarget__BackingField;

    [Token(Token = "0x170006D4")]
    public ZeroGoalTarget ZeroGoalTarget
    {
        [Token(Token = "0x6002BAE")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002BAE nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZeroGoalTarget__BackingField;
        }
        [Token(Token = "0x6002BAF")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BAF token=0x6002BAF RVA=0x7246B0"); }
    }

    [Token(Token = "0x6002BB0")]
    [Address(RVA = "0x1B70490", Offset = "0x1B6EE90", VA = "0x181B70490")]
    public LastSoundsController(BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB0 token=0x6002BB0 RVA=0x1B70490");
    }

    [Token(Token = "0x6002BB1")]
    [Address(RVA = "0x1B70590", Offset = "0x1B6EF90", VA = "0x181B70590")]
    public void AddNeutralSound(IPlayer player, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB1 token=0x6002BB1 RVA=0x1B70590");
    }

    [Token(Token = "0x6002BB2")]
    [Address(RVA = "0x1B707F0", Offset = "0x1B6F1F0", VA = "0x181B707F0")]
    public NeutralSound GetLastSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB2 token=0x6002BB2 RVA=0x1B707F0");
    }

    [Token(Token = "0x6002BB3")]
    [Address(RVA = "0x1B70830", Offset = "0x1B6F230", VA = "0x181B70830")]
    public IPlayer PossibleKiller(Vector3 pos, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002BB3 token=0x6002BB3 RVA=0x1B70830");
    }
}
