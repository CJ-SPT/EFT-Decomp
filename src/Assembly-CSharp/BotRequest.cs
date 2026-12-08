// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20005EF")]
public abstract class BotRequest
{
    [Token(Token = "0x4002064")]
    [FieldOffset(Offset = "0x10")]
    protected AICoreActionEnd FinishNodeLogic;

    [Token(Token = "0x4002065")]
    [FieldOffset(Offset = "0x20")]
    protected AICoreActionEnd ContinueNodeLogic;

    [Token(Token = "0x4002066")]
    public const float BASE_REQUEST_LIFETIME_SEC = 120f;

    [Token(Token = "0x4002067")]
    [FieldOffset(Offset = "0x30")]
    public IPlayer Requester;

    [Token(Token = "0x4002068")]
    [FieldOffset(Offset = "0x38")]
    public BotRequestType BotRequestType;

    [Token(Token = "0x4002069")]
    [FieldOffset(Offset = "0x3C")]
    public float EndTimeBeforeTaken;

    [Token(Token = "0x400206A")]
    [FieldOffset(Offset = "0x40")]
    public float EndTimeByExecutor;

    [Token(Token = "0x400206B")]
    [FieldOffset(Offset = "0x44")]
    public bool ShallEndByExecutor;

    [Token(Token = "0x400206C")]
    [FieldOffset(Offset = "0x45")]
    public bool EndIfCantExecute;

    [Token(Token = "0x400206D")]
    [FieldOffset(Offset = "0x46")]
    public bool DisposeOtherRequestsWhenTaken;

    [Token(Token = "0x400206E")]
    [FieldOffset(Offset = "0x48")]
    protected BotOwner Executor;

    [Token(Token = "0x400206F")]
    [FieldOffset(Offset = "0x50")]
    private BotGroupRequestController _groupRequestController;

    [Token(Token = "0x4002070")]
    [FieldOffset(Offset = "0x58")]
    private List<IBotOwner> _possibleExecutors;

    [Token(Token = "0x4002071")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool CanExecuteByMyself__BackingField;

    [Token(Token = "0x4002072")]
    [FieldOffset(Offset = "0x61")]
    [CompilerGenerated]
    private bool Taken__BackingField;

    [Token(Token = "0x4002073")]
    [FieldOffset(Offset = "0x64")]
    protected float _takenTime;

    [Token(Token = "0x4002074")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private bool Removed__BackingField;

    [Token(Token = "0x17000769")]
    public bool CanExecuteByMyself
    {
        [Token(Token = "0x6002D06")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D06 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanExecuteByMyself__BackingField;
        }
        [Token(Token = "0x6002D07")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06002D07 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanExecuteByMyself__BackingField = value;
        }
    }

    [Token(Token = "0x1700076A")]
    public bool Taken
    {
        [Token(Token = "0x6002D08")]
        [Address(RVA = "0xA1CEE0", Offset = "0xA1B8E0", VA = "0x180A1CEE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D08 nativeRVA=0xA1CEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Taken__BackingField;
        }
        [Token(Token = "0x6002D09")]
        [Address(RVA = "0xA1CEF0", Offset = "0xA1B8F0", VA = "0x180A1CEF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002D09 nativeRVA=0xA1CEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Taken__BackingField = value;
        }
    }

    [Token(Token = "0x1700076B")]
    public abstract EBotRequestMode RequestMode
    {
        [Token(Token = "0x6002D0A")]
        get;
    }

    [Token(Token = "0x1700076C")]
    protected virtual float requestLifetime
    {
        [Token(Token = "0x6002D0B")]
        [Address(RVA = "0x1B7C830", Offset = "0x1B7B230", VA = "0x181B7C830", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D0B token=0x6002D0B RVA=0x1B7C830"); }
    }

    [Token(Token = "0x1700076D")]
    public bool Removed
    {
        [Token(Token = "0x6002D0C")]
        [Address(RVA = "0x714AA0", Offset = "0x7134A0", VA = "0x180714AA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002D0C nativeRVA=0x714AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Removed__BackingField;
        }
        [Token(Token = "0x6002D0D")]
        [Address(RVA = "0x10C6AA0", Offset = "0x10C54A0", VA = "0x1810C6AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06002D0D nativeRVA=0x10C6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Removed__BackingField = value;
        }
    }

    [Token(Token = "0x6002D0E")]
    [Address(RVA = "0x1B7C840", Offset = "0x1B7B240", VA = "0x181B7C840")]
    protected BotRequest(IPlayer requester, BotRequestType requestType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D0E token=0x6002D0E RVA=0x1B7C840");
    }

    [Token(Token = "0x6002D0F")]
    [Address(RVA = "0x1B7CC10", Offset = "0x1B7B610", VA = "0x181B7CC10", Slot = "6")]
    public virtual bool CanStartExecute(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D0F token=0x6002D0F RVA=0x1B7CC10");
    }

    [Token(Token = "0x6002D10")]
    public abstract bool CanRequest(BotOwner requester);

    [Token(Token = "0x6002D11")]
    public abstract bool CanProceed();

    [Token(Token = "0x6002D12")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void PlayerDestroy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D12 token=0x6002D12 RVA=0x6C2000");
    }

    [Token(Token = "0x6002D13")]
    [Address(RVA = "0x1B7CE10", Offset = "0x1B7B810", VA = "0x181B7CE10", Slot = "10")]
    public virtual void Take(BotOwner executor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D13 token=0x6002D13 RVA=0x1B7CE10");
    }

    [Token(Token = "0x6002D14")]
    [Address(RVA = "0x1B7D310", Offset = "0x1B7BD10", VA = "0x181B7D310")]
    public void SetEndTimeOnTake(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D14 token=0x6002D14 RVA=0x1B7D310");
    }

    [Token(Token = "0x6002D15")]
    [Address(RVA = "0x1B7D380", Offset = "0x1B7BD80", VA = "0x181B7D380", Slot = "11")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D15 token=0x6002D15 RVA=0x1B7D380");
    }

    [Token(Token = "0x6002D16")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "12")]
    public virtual bool CanRequest(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D16 token=0x6002D16 RVA=0x746A10");
    }

    [Token(Token = "0x6002D17")]
    [Address(RVA = "0x1B7D400", Offset = "0x1B7BE00", VA = "0x181B7D400")]
    public void CheckIsEndBeforeTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D17 token=0x6002D17 RVA=0x1B7D400");
    }

    [Token(Token = "0x6002D18")]
    [Address(RVA = "0x147E9F0", Offset = "0x147D3F0", VA = "0x18147E9F0", Slot = "13")]
    public virtual void Complete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D18 token=0x6002D18 RVA=0x147E9F0");
    }

    [Token(Token = "0x6002D19")]
    [Address(RVA = "0x1B7D4D0", Offset = "0x1B7BED0", VA = "0x181B7D4D0")]
    public void AddPossibleExecutors(IBotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D19 token=0x6002D19 RVA=0x1B7D4D0");
    }

    [Token(Token = "0x6002D1A")]
    [Address(RVA = "0x1B7D5D0", Offset = "0x1B7BFD0", VA = "0x181B7D5D0")]
    public void UseOnlySelf()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1A token=0x6002D1A RVA=0x1B7D5D0");
    }

    [Token(Token = "0x6002D1B")]
    [Address(RVA = "0x1B7D750", Offset = "0x1B7C150", VA = "0x181B7D750")]
    public bool SetGroup(BotGroupRequestController groupRequestController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1B token=0x6002D1B RVA=0x1B7D750");
    }

    [Token(Token = "0x6002D1C")]
    [Address(RVA = "0x1B7D7C0", Offset = "0x1B7C1C0", VA = "0x181B7D7C0")]
    public void CheckSelfEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1C token=0x6002D1C RVA=0x1B7D7C0");
    }

    [Token(Token = "0x6002D1D")]
    [Address(RVA = "0x1B7D840", Offset = "0x1B7C240", VA = "0x181B7D840")]
    public string ExecutorInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1D token=0x6002D1D RVA=0x1B7D840");
    }

    [Token(Token = "0x6002D1E")]
    [Address(RVA = "0x1B7DB70", Offset = "0x1B7C570", VA = "0x181B7DB70", Slot = "14")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1E token=0x6002D1E RVA=0x1B7DB70");
    }

    [Token(Token = "0x6002D1F")]
    [Address(RVA = "0x1B7DF00", Offset = "0x1B7C900", VA = "0x181B7DF00", Slot = "15")]
    public virtual bool FindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> func,
        bool checkCurrent,
        out CustomNavigationPoint customNavigationPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D1F token=0x6002D1F RVA=0x1B7DF00");
    }

    [Token(Token = "0x6002D20")]
    [Address(RVA = "0x1044D40", Offset = "0x1043740", VA = "0x181044D40", Slot = "16")]
    public virtual AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002D20 token=0x6002D20 RVA=0x1044D40");
    }
}
