// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer.Operations;

[Token(Token = "0x2002B35")]
public class HighThrowHandsOperation : BaseHandsOperation<(Action, Action), HighThrowHandsOperation.OperationCallbacks>
{
    [Token(Token = "0x2002B36")]
    public struct OperationCallbacks : IHandsOperationResult
    {
        [Token(Token = "0x400EF62")]
        [FieldOffset(Offset = "0x0")]
        [CompilerGenerated]
        private Task Complete__BackingField;

        [Token(Token = "0x400EF63")]
        [FieldOffset(Offset = "0x8")]
        [CompilerGenerated]
        private Task Drop__BackingField;

        [Token(Token = "0x400EF64")]
        [FieldOffset(Offset = "0x10")]
        [CompilerGenerated]
        private Task Cook__BackingField;

        [Token(Token = "0x17002939")]
        public Task Complete
        {
            [Token(Token = "0x6010EE8")]
            [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE8 token=0x6010EE8 RVA=0x9B4CF0");
            }
            [Token(Token = "0x6010EE9")]
            [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE9 token=0x6010EE9 RVA=0xAB4690"); }
        }

        [Token(Token = "0x1700293A")]
        public Task Drop
        {
            [Token(Token = "0x6010EEA")]
            [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EEA token=0x6010EEA RVA=0x911A20");
            }
            [Token(Token = "0x6010EEB")]
            [Address(RVA = "0x911A30", Offset = "0x910430", VA = "0x180911A30")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EEB token=0x6010EEB RVA=0x911A30"); }
        }

        [Token(Token = "0x1700293B")]
        public Task Cook
        {
            [Token(Token = "0x6010EEC")]
            [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
            [CompilerGenerated]
            readonly get
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EEC token=0x6010EEC RVA=0x747140");
            }
            [Token(Token = "0x6010EED")]
            [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
            [CompilerGenerated]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EED token=0x6010EED RVA=0x700780"); }
        }
    }

    [Token(Token = "0x2002B37")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass4_0
    {
        [Token(Token = "0x400EF65")]
        [FieldOffset(Offset = "0x10")]
        public (Action, Action) cookAndDropActions;

        [Token(Token = "0x400EF66")]
        [FieldOffset(Offset = "0x20")]
        public HighThrowHandsOperation _003C_003E4__this;

        [Token(Token = "0x6010EEE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass4_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EEE token=0x6010EEE RVA=0x6C2000");
        }

        [Token(Token = "0x6010EEF")]
        [Address(RVA = "0xFE5F40", Offset = "0xFE4940", VA = "0x180FE5F40")]
        internal void _003CStart_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EEF token=0x6010EEF RVA=0xFE5F40");
        }
    }

    [Token(Token = "0x17002938")]
    public override bool CanFastForward
    {
        [Token(Token = "0x6010EE2")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
        get
        {
            // Reimplemented token=0x06010EE2 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6010EE1")]
    [Address(RVA = "0xFE56C0", Offset = "0xFE40C0", VA = "0x180FE56C0")]
    public static HighThrowHandsOperation CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE1 token=0x6010EE1 RVA=0xFE56C0");
    }

    [Token(Token = "0x6010EE3")]
    [Address(RVA = "0xFE5710", Offset = "0xFE4110", VA = "0x180FE5710", Slot = "12")]
    public override OperationCallbacks Start((Action, Action) cookAndDropActions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE3 token=0x6010EE3 RVA=0xFE5710");
    }

    [Token(Token = "0x6010EE4")]
    [Address(RVA = "0xFE5D90", Offset = "0xFE4790", VA = "0x180FE5D90", Slot = "18")]
    protected virtual void SetGrenadeFireThrow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE4 token=0x6010EE4 RVA=0xFE5D90");
    }

    [Token(Token = "0x6010EE5")]
    [Address(RVA = "0xFE5DC0", Offset = "0xFE47C0", VA = "0x180FE5DC0", Slot = "19")]
    protected virtual void SetGrenadeFireIdle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE5 token=0x6010EE5 RVA=0xFE5DC0");
    }

    [Token(Token = "0x6010EE6")]
    [Address(RVA = "0xFE5DF0", Offset = "0xFE47F0", VA = "0x180FE5DF0", Slot = "16")]
    public override void FastForward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE6 token=0x6010EE6 RVA=0xFE5DF0");
    }

    [Token(Token = "0x6010EE7")]
    [Address(RVA = "0xFE5E90", Offset = "0xFE4890", VA = "0x180FE5E90")]
    public HighThrowHandsOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010EE7 token=0x6010EE7 RVA=0xFE5E90");
    }
}
