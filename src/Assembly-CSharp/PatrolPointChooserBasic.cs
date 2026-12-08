// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000543")]
public class PatrolPointChooserBasic
{
    [Serializable]
    [Token(Token = "0x2000544")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001D0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001D0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<PatrolWay, bool> _003C_003E9__18_0;

        [Token(Token = "0x4001D0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<PatrolWay, bool> _003C_003E9__18_1;

        [Token(Token = "0x4001D10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<PatrolPoint, bool> _003C_003E9__19_1;

        [Token(Token = "0x6002776")]
        [Address(RVA = "0x1AF0820", Offset = "0x1AEF220", VA = "0x181AF0820")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002776 token=0x6002776 RVA=0x1AF0820");
        }

        [Token(Token = "0x6002777")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002777 token=0x6002777 RVA=0x6C2000");
        }

        [Token(Token = "0x6002778")]
        [Address(RVA = "0x1AF08C0", Offset = "0x1AEF2C0", VA = "0x181AF08C0")]
        internal bool _003CChooseStartWay_003Eb__18_0(PatrolWay x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002778 token=0x6002778 RVA=0x1AF08C0");
        }

        [Token(Token = "0x6002779")]
        [Address(RVA = "0x1AF0930", Offset = "0x1AEF330", VA = "0x181AF0930")]
        internal bool _003CChooseStartWay_003Eb__18_1(PatrolWay x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002779 token=0x6002779 RVA=0x1AF0930");
        }

        [Token(Token = "0x600277A")]
        [Address(RVA = "0x1AF09A0", Offset = "0x1AEF3A0", VA = "0x181AF09A0")]
        internal bool _003CFindPointForFollower_003Eb__19_1(PatrolPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600277A token=0x600277A RVA=0x1AF09A0");
        }
    }

    [Token(Token = "0x2000545")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4001D11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public IBotOwner follower;

        [Token(Token = "0x600277B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600277B token=0x600277B RVA=0x6C2000");
        }

        [Token(Token = "0x600277C")]
        [Address(RVA = "0x1AF09C0", Offset = "0x1AEF3C0", VA = "0x181AF09C0")]
        internal bool _003CFindPointForFollower_003Eb__0(PatrolPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600277C token=0x600277C RVA=0x1AF09C0");
        }
    }

    [Token(Token = "0x2000546")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x4001D12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public PatrolPointChooserBasic _003C_003E4__this;

        [Token(Token = "0x4001D13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int minSubTargets;

        [Token(Token = "0x4001D14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PatrolPointFilterDelegate pointFilter;

        [Token(Token = "0x600277D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600277D token=0x600277D RVA=0x6C2000");
        }

        [Token(Token = "0x600277E")]
        [Address(RVA = "0x1AF09F0", Offset = "0x1AEF3F0", VA = "0x181AF09F0")]
        internal bool _003CFindNextPoint_003Eb__0(PatrolPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600277E token=0x600277E RVA=0x1AF09F0");
        }
    }

    [Token(Token = "0x4001D06")]
    protected const float NEXT_POINT_DIST_SQRT = 4f;

    [Token(Token = "0x4001D07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected BotOwner _owner;

    [Token(Token = "0x4001D08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    protected float _nextChangeWay;

    [Token(Token = "0x4001D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    protected bool _canChangeWays;

    [Token(Token = "0x4001D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D")]
    protected bool _errorPrinted;

    [Token(Token = "0x4001D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E")]
    [CompilerGenerated]
    private bool WasCutted__BackingField;

    [Token(Token = "0x4001D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float PathDistCoef__BackingField;

    [Token(Token = "0x17000644")]
    public bool WasCutted
    {
        [Token(Token = "0x6002761")]
        [Address(RVA = "0x18CD230", Offset = "0x18CBC30", VA = "0x1818CD230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002761 nativeRVA=0x18CD230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WasCutted__BackingField;
        }
        [Token(Token = "0x6002762")]
        [Address(RVA = "0x1AEC750", Offset = "0x1AEB150", VA = "0x181AEC750")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06002762 nativeRVA=0x1AEC750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WasCutted__BackingField = value;
        }
    }

    [Token(Token = "0x17000645")]
    public float PathDistCoef
    {
        [Token(Token = "0x6002763")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002763 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PathDistCoef__BackingField;
        }
        [Token(Token = "0x6002764")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06002764 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PathDistCoef__BackingField = value;
        }
    }

    [Token(Token = "0x17000646")]
    protected BotPointControl PointControl
    {
        [Token(Token = "0x6002765")]
        [Address(RVA = "0x1AEC760", Offset = "0x1AEB160", VA = "0x181AEC760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002765 token=0x6002765 RVA=0x1AEC760"); }
    }

    [Token(Token = "0x17000647")]
    protected PatrolPathControl PathControl
    {
        [Token(Token = "0x6002766")]
        [Address(RVA = "0x1AEC790", Offset = "0x1AEB190", VA = "0x181AEC790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002766 token=0x6002766 RVA=0x1AEC790"); }
    }

    [Token(Token = "0x6002767")]
    [Address(RVA = "0x1AEC7C0", Offset = "0x1AEB1C0", VA = "0x181AEC7C0")]
    public PatrolPointChooserBasic(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002767 token=0x6002767 RVA=0x1AEC7C0");
    }

    [Token(Token = "0x6002768")]
    [Address(RVA = "0x1AEC890", Offset = "0x1AEB290", VA = "0x181AEC890", Slot = "4")]
    public virtual void ChooseStartWay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002768 token=0x6002768 RVA=0x1AEC890");
    }

    [Token(Token = "0x6002769")]
    [Address(RVA = "0x1AED350", Offset = "0x1AEBD50", VA = "0x181AED350")]
    public PatrolPointContainer FindPointForFollower(IBotOwner follower, PatrolWay way)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002769 token=0x6002769 RVA=0x1AED350");
    }

    [Token(Token = "0x600276A")]
    [Address(RVA = "0x1AED830", Offset = "0x1AEC230", VA = "0x181AED830", Slot = "5")]
    public virtual PatrolPointContainer FindNextPoint(
        bool withSetting,
        bool withoutNext,
        [Optional] [DefaultParameterValue(-1)] int minSubTargets,
        [Optional] [DefaultParameterValue(true)] bool canCut,
        [Optional] PatrolPointFilterDelegate pointFilter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276A token=0x600276A RVA=0x1AED830");
    }

    [Token(Token = "0x600276B")]
    [Address(RVA = "0x1AEE250", Offset = "0x1AECC50", VA = "0x181AEE250")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276B token=0x600276B RVA=0x1AEE250");
    }

    [Token(Token = "0x600276C")]
    [Address(RVA = "0x1AEE3E0", Offset = "0x1AECDE0", VA = "0x181AEE3E0", Slot = "6")]
    public virtual void ShallChangeWay(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276C token=0x600276C RVA=0x1AEE3E0");
    }

    [Token(Token = "0x600276D")]
    [Address(RVA = "0x1AEE600", Offset = "0x1AED000", VA = "0x181AEE600")]
    public void NextPointDecision(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276D token=0x600276D RVA=0x1AEE600");
    }

    [Token(Token = "0x600276E")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
    public virtual bool IsWaySuitableByNameId(string nameId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276E token=0x600276E RVA=0x6C3680");
    }

    [Token(Token = "0x600276F")]
    [Address(RVA = "0x1AEE920", Offset = "0x1AED320", VA = "0x181AEE920")]
    protected void LogPatrolData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600276F token=0x600276F RVA=0x1AEE920");
    }

    [Token(Token = "0x6002770")]
    [Address(RVA = "0x1AEF410", Offset = "0x1AEDE10", VA = "0x181AEF410", Slot = "8")]
    protected virtual bool TryToFindWay(out PatrolWay way, out float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002770 token=0x6002770 RVA=0x1AEF410");
    }

    [Token(Token = "0x6002771")]
    [Address(RVA = "0x1AF00B0", Offset = "0x1AEEAB0", VA = "0x181AF00B0")]
    protected PatrolPointContainer GetTargetNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002771 token=0x6002771 RVA=0x1AF00B0");
    }

    [Token(Token = "0x6002772")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002772 token=0x6002772 RVA=0x6C2000");
    }

    [Token(Token = "0x6002773")]
    [Address(RVA = "0x1AF0170", Offset = "0x1AEEB70", VA = "0x181AF0170")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__26_0(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002773 token=0x6002773 RVA=0x1AF0170");
    }

    [Token(Token = "0x6002774")]
    [Address(RVA = "0x1AF0320", Offset = "0x1AEED20", VA = "0x181AF0320")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__26_1(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002774 token=0x6002774 RVA=0x1AF0320");
    }

    [Token(Token = "0x6002775")]
    [Address(RVA = "0x1AF05A0", Offset = "0x1AEEFA0", VA = "0x181AF05A0")]
    [CompilerGenerated]
    private bool _003CTryToFindWay_003Eb__26_2(PatrolWay x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002775 token=0x6002775 RVA=0x1AF05A0");
    }
}
