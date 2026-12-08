// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000240")]
public class DecisionProxy
{
    [Token(Token = "0x2000241")]
    private class PreviousState
    {
        [Token(Token = "0x4000BD4")]
        [FieldOffset(Offset = "0x10")]
        private BotLogicDecision _decision;

        [Token(Token = "0x4000BD5")]
        [FieldOffset(Offset = "0x14")]
        private int _id;

        [Token(Token = "0x4000BD6")]
        [FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private int Amount__BackingField;

        [Token(Token = "0x17000348")]
        public int Amount
        {
            [Token(Token = "0x6000CC6")]
            [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06000CC6 nativeRVA=0x78F5F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Amount__BackingField;
            }
            [Token(Token = "0x6000CC7")]
            [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06000CC7 nativeRVA=0x7D6760.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Amount__BackingField = value;
            }
        }

        [Token(Token = "0x6000CC8")]
        [Address(RVA = "0x2147EF0", Offset = "0x21468F0", VA = "0x182147EF0")]
        public void SetDecision(BotLogicDecision decision, int id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC8 token=0x6000CC8 RVA=0x2147EF0");
        }

        [Token(Token = "0x6000CC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PreviousState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC9 token=0x6000CC9 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4000BCF")]
    private const float DECISION_LOG_ERROR_PERIOD = 10f;

    [Token(Token = "0x4000BD0")]
    [FieldOffset(Offset = "0x0")]
    private static bool _showMultipleDecisionLog;

    [Token(Token = "0x4000BD1")]
    [FieldOffset(Offset = "0x10")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4000BD2")]
    [FieldOffset(Offset = "0x18")]
    private readonly PreviousState _prevState;

    [Token(Token = "0x4000BD3")]
    [FieldOffset(Offset = "0x20")]
    private float _lastDecisionLogError;

    [Token(Token = "0x6000CC2")]
    [Address(RVA = "0x1FFA5C0", Offset = "0x1FF8FC0", VA = "0x181FFA5C0")]
    public static void ShowMultipleDecisionLog(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC2 token=0x6000CC2 RVA=0x1FFA5C0");
    }

    [Token(Token = "0x6000CC3")]
    [Address(RVA = "0x1FFA600", Offset = "0x1FF9000", VA = "0x181FFA600")]
    public DecisionProxy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC3 token=0x6000CC3 RVA=0x1FFA600");
    }

    [Token(Token = "0x6000CC4")]
    [Address(RVA = "0x1FFA710", Offset = "0x1FF9110", VA = "0x181FFA710")]
    public BotLogicDecision LogDecision(
        BotLogicDecision decision,
        ShortDecision shortDecision = ShortDecision.None,
        int id = -1,
        EDecisionMethod method = EDecisionMethod.Unknown
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC4 token=0x6000CC4 RVA=0x1FFA710");
    }

    [Token(Token = "0x6000CC5")]
    [Address(RVA = "0x1FFAA70", Offset = "0x1FF9470", VA = "0x181FFAA70")]
    private bool MayLogError()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000CC5 token=0x6000CC5 RVA=0x1FFAA70");
    }
}
