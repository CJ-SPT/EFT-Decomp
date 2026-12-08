// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200058E")]
public class BotSecondWeaponData : BotData
{
    [Token(Token = "0x4001E87")]
    private const float START_TIME_OFFSET = 90f;

    [Token(Token = "0x4001E88")]
    private const float DELAY_BEFORE_ACTION = 1f;

    [Token(Token = "0x4001E89")]
    private const float DELAY_ACTION_TIME = 2f;

    [Token(Token = "0x4001E8A")]
    [FieldOffset(Offset = "0x18")]
    private float _nextPossibleUseTime;

    [Token(Token = "0x4001E8B")]
    [FieldOffset(Offset = "0x1C")]
    private bool _shallStart;

    [Token(Token = "0x4001E8C")]
    [FieldOffset(Offset = "0x20")]
    private float _ammoActionTime;

    [Token(Token = "0x4001E8D")]
    [FieldOffset(Offset = "0x24")]
    private float _returnToMainTime;

    [Token(Token = "0x4001E8E")]
    [FieldOffset(Offset = "0x28")]
    private IPlayer _lookTo;

    [Token(Token = "0x4001E8F")]
    [FieldOffset(Offset = "0x30")]
    private bool _canUse;

    [Token(Token = "0x17000674")]
    public bool HaveSecondWeapon
    {
        [Token(Token = "0x6002956")]
        [Address(RVA = "0x1B1F7C0", Offset = "0x1B1E1C0", VA = "0x181B1F7C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002956 token=0x6002956 RVA=0x1B1F7C0"); }
    }

    [Token(Token = "0x6002957")]
    [Address(RVA = "0x1B1F8D0", Offset = "0x1B1E2D0", VA = "0x181B1F8D0")]
    public BotSecondWeaponData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002957 token=0x6002957 RVA=0x1B1F8D0");
    }

    [Token(Token = "0x6002958")]
    [Address(RVA = "0x1B1F970", Offset = "0x1B1E370", VA = "0x181B1F970")]
    public void StartDo(BotsPairData closest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002958 token=0x6002958 RVA=0x1B1F970");
    }

    [Token(Token = "0x6002959")]
    [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
    public bool HaveActions()
    {
        // Reimplemented token=0x06002959 nativeRVA=0x804E80.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._shallStart;
    }

    [Token(Token = "0x600295A")]
    [Address(RVA = "0x1B1FA70", Offset = "0x1B1E470", VA = "0x181B1FA70")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600295A token=0x600295A RVA=0x1B1FA70");
    }

    [Token(Token = "0x600295B")]
    [Address(RVA = "0x1B20170", Offset = "0x1B1EB70", VA = "0x181B20170")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600295B token=0x600295B RVA=0x1B20170");
    }

    [Token(Token = "0x600295C")]
    [Address(RVA = "0x1B20260", Offset = "0x1B1EC60", VA = "0x181B20260")]
    private void UpdatePeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600295C token=0x600295C RVA=0x1B20260");
    }

    [Token(Token = "0x600295D")]
    [Address(RVA = "0x1B20350", Offset = "0x1B1ED50", VA = "0x181B20350")]
    public void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600295D token=0x600295D RVA=0x1B20350");
    }

    [Token(Token = "0x600295E")]
    [Address(RVA = "0x1B204C0", Offset = "0x1B1EEC0", VA = "0x181B204C0")]
    [CompilerGenerated]
    private void _003CApply_003Eb__17_0(Result<IHandsController> x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600295E token=0x600295E RVA=0x1B204C0");
    }
}
