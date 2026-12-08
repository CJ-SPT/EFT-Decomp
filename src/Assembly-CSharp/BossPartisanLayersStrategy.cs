// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200048E")]
public class BossPartisanLayersStrategy : BaseBrain
{
    [Serializable]
    [Token(Token = "0x200048F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001857")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001858")]
        [FieldOffset(Offset = "0x8")]
        public static Func<bool> _003C_003E9__15_0;

        [Token(Token = "0x6002239")]
        [Address(RVA = "0x1A6D820", Offset = "0x1A6C220", VA = "0x181A6D820")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002239 token=0x6002239 RVA=0x1A6D820");
        }

        [Token(Token = "0x600223A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223A token=0x600223A RVA=0x6C2000");
        }

        [Token(Token = "0x600223B")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
        internal bool _003C_002Ector_003Eb__15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600223B token=0x600223B RVA=0x746A10");
        }
    }

    [Token(Token = "0x4001848")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001849")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x400184A")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x400184B")]
    private const int TARGET_LOGIC_MANY = 4;

    [Token(Token = "0x400184C")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x400184D")]
    private const int PUT_MINES = 6;

    [Token(Token = "0x400184E")]
    private const int PERSUIT_ENEMY = 7;

    [Token(Token = "0x400184F")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001850")]
    private const int MANY = 14;

    [Token(Token = "0x4001851")]
    private const int PUT_MINES_ALL = 17;

    [Token(Token = "0x4001852")]
    private const int HOLD_OR_COVER_LAYER = 18;

    [Token(Token = "0x4001853")]
    private const int TARGET_ZERO_SAVAGE = 16;

    [Token(Token = "0x4001854")]
    private const int TARGET_GOTO_SAVAGE = 15;

    [Token(Token = "0x4001855")]
    [FieldOffset(Offset = "0x58")]
    private float _lastChange;

    [Token(Token = "0x4001856")]
    [FieldOffset(Offset = "0x60")]
    private PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x6002232")]
    [Address(RVA = "0x1A6CA10", Offset = "0x1A6B410", VA = "0x181A6CA10")]
    public BossPartisanLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002232 token=0x6002232 RVA=0x1A6CA10");
    }

    [Token(Token = "0x6002233")]
    [Address(RVA = "0x1A6D460", Offset = "0x1A6BE60", VA = "0x181A6D460", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002233 token=0x6002233 RVA=0x1A6D460");
    }

    [Token(Token = "0x6002234")]
    [Address(RVA = "0x1A6D490", Offset = "0x1A6BE90", VA = "0x181A6D490")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002234 token=0x6002234 RVA=0x1A6D490");
    }

    [Token(Token = "0x6002235")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnExitTriggerVisited()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002235 token=0x6002235 RVA=0x6C2000");
    }

    [Token(Token = "0x6002236")]
    [Address(RVA = "0x1A6D6C0", Offset = "0x1A6C0C0", VA = "0x181A6D6C0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002236 token=0x6002236 RVA=0x1A6D6C0");
    }

    [Token(Token = "0x6002237")]
    [Address(RVA = "0x1A6D780", Offset = "0x1A6C180", VA = "0x181A6D780", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002237 token=0x6002237 RVA=0x1A6D780");
    }

    [Token(Token = "0x6002238")]
    [Address(RVA = "0x1A6D7E0", Offset = "0x1A6C1E0", VA = "0x181A6D7E0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002238 token=0x6002238 RVA=0x1A6D7E0");
    }
}
