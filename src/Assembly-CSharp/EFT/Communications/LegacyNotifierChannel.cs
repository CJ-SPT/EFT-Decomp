// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JsonType;

namespace EFT.Communications;

[Token(Token = "0x2002385")]
internal sealed class LegacyNotifierChannel
{
    [Token(Token = "0x2002386")]
    private sealed class SpamChecker
    {
        [Token(Token = "0x400CBB5")]
        private const int SpamProtectionStartsFrom = 60;

        [Token(Token = "0x400CBB6")]
        private const float SpamProtectionNormalAvgMinTime = 0.5f;

        [Token(Token = "0x400CBB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _messageCounter;

        [Token(Token = "0x400CBB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        private float _time;

        [Token(Token = "0x600E222")]
        [Address(RVA = "0xC89220", Offset = "0xC87C20", VA = "0x180C89220")]
        internal void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E222 token=0x600E222 RVA=0xC89220");
        }

        [Token(Token = "0x600E223")]
        [Address(RVA = "0xC89280", Offset = "0xC87C80", VA = "0x180C89280")]
        internal bool IsSpam(bool messageReceived = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E223 token=0x600E223 RVA=0xC89280");
        }

        [Token(Token = "0x600E224")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SpamChecker()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E224 token=0x600E224 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002387")]
    private sealed class ChannelCreationTimeout
    {
        [Token(Token = "0x400CBB9")]
        private const int LinkRequestDelay = 60;

        [Token(Token = "0x400CBBA")]
        private const int LinkRequestDelayMax = 120;

        [Token(Token = "0x400CBBB")]
        private const int LinkRequestDelayIncrement = 30;

        [Token(Token = "0x400CBBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _delay;

        [Token(Token = "0x600E225")]
        [Address(RVA = "0xC89410", Offset = "0xC87E10", VA = "0x180C89410")]
        internal void Reset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E225 token=0x600E225 RVA=0xC89410");
        }

        [Token(Token = "0x600E226")]
        [Address(RVA = "0xC89420", Offset = "0xC87E20", VA = "0x180C89420")]
        internal int Delay(bool update = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E226 token=0x600E226 RVA=0xC89420");
        }

        [Token(Token = "0x600E227")]
        [Address(RVA = "0xC89460", Offset = "0xC87E60", VA = "0x180C89460")]
        internal Task Wait(bool update = true)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E227 token=0x600E227 RVA=0xC89460");
        }

        [Token(Token = "0x600E228")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChannelCreationTimeout()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E228 token=0x600E228 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2002388")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2002389")]
        private struct _003C_003CCreateNotifierChannel_003Eb__0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400CBBF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400CBC0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400CBC1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass38_0 _003C_003E4__this;

            [Token(Token = "0x400CBC2")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public Result<NotifierParams> result;

            [Token(Token = "0x400CBC3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600E22B")]
            [Address(RVA = "0xC898A0", Offset = "0xC882A0", VA = "0x180C898A0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22B token=0x600E22B RVA=0xC898A0");
            }

            [Token(Token = "0x600E22C")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22C token=0x600E22C RVA=0x9C8840");
            }
        }

        [Token(Token = "0x400CBBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int generation;

        [Token(Token = "0x400CBBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public LegacyNotifierChannel _003C_003E4__this;

        [Token(Token = "0x600E229")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E229 token=0x600E229 RVA=0x6C2000");
        }

        [Token(Token = "0x600E22A")]
        [Address(RVA = "0xC89660", Offset = "0xC88060", VA = "0x180C89660")]
        [AsyncStateMachine(typeof(_003C_003CCreateNotifierChannel_003Eb__0_003Ed))]
        internal void _003CCreateNotifierChannel_003Eb__0(Result<NotifierParams> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22A token=0x600E22A RVA=0xC89660");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200238A")]
    [CompilerGenerated]
    private struct _003CRecreateNotifierChannel_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x400CBC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CBC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CBC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LegacyNotifierChannel _003C_003E4__this;

        [Token(Token = "0x400CBC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool withDelay;

        [Token(Token = "0x400CBC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int _003Cgeneration_003E5__2;

        [Token(Token = "0x400CBC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E22D")]
        [Address(RVA = "0xC89D70", Offset = "0xC88770", VA = "0x180C89D70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22D token=0x600E22D RVA=0xC89D70");
        }

        [Token(Token = "0x600E22E")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E22E token=0x600E22E RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400CBA6")]
    private const string DEFAULT_NOTIFICATION_ID = "default_id";

    [Token(Token = "0x400CBA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly long[] _reconnectCodes;

    [Token(Token = "0x400CBA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly long[] _createNewChannelCodes;

    [Token(Token = "0x400CBA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly SpamChecker _spamChecker;

    [Token(Token = "0x400CBAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly ChannelCreationTimeout _channelCreationTimeout;

    [Token(Token = "0x400CBAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly Func<bool> _isActivated;

    [Token(Token = "0x400CBAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly Action _onSpamDetected;

    [Token(Token = "0x400CBAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly LegacyPayloadProcessor _processPayload;

    [Token(Token = "0x400CBAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private string _lastNotificationId;

    [Token(Token = "0x400CBAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private NotifierParams _notifierParams;

    [Token(Token = "0x400CBB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private ILongPollingRequest _longPollingRequest;

    [Token(Token = "0x400CBB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private IClientSession _session;

    [Token(Token = "0x400CBB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private ENotificationTransportType _transportType;

    [Token(Token = "0x400CBB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
    private bool _opened;

    [Token(Token = "0x400CBB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private int _generation;

    [Token(Token = "0x17002021")]
    private bool Enabled
    {
        [Token(Token = "0x600E20D")]
        [Address(RVA = "0xC86EF0", Offset = "0xC858F0", VA = "0x180C86EF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E20D token=0x600E20D RVA=0xC86EF0"); }
    }

    [Token(Token = "0x17002022")]
    public bool IsOpen
    {
        [Token(Token = "0x600E20E")]
        [Address(RVA = "0x8F0E80", Offset = "0x8EF880", VA = "0x1808F0E80")]
        get
        {
            // Reimplemented token=0x0600E20E nativeRVA=0x8F0E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opened;
        }
    }

    [Token(Token = "0x17002023")]
    private bool HasNotifierParams
    {
        [Token(Token = "0x600E20F")]
        [Address(RVA = "0xC86FB0", Offset = "0xC859B0", VA = "0x180C86FB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E20F token=0x600E20F RVA=0xC86FB0"); }
    }

    [Token(Token = "0x600E210")]
    [Address(RVA = "0xC86FD0", Offset = "0xC859D0", VA = "0x180C86FD0")]
    public LegacyNotifierChannel(Func<bool> isActivated, Action onSpamDetected, LegacyPayloadProcessor processPayload)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E210 token=0x600E210 RVA=0xC86FD0");
    }

    [Token(Token = "0x600E211")]
    [Address(RVA = "0xC87450", Offset = "0xC85E50", VA = "0x180C87450")]
    public void Init(IClientSession session, ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E211 token=0x600E211 RVA=0xC87450");
    }

    [Token(Token = "0x600E212")]
    [Address(RVA = "0xC87520", Offset = "0xC85F20", VA = "0x180C87520")]
    public void Unbind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E212 token=0x600E212 RVA=0xC87520");
    }

    [Token(Token = "0x600E213")]
    [Address(RVA = "0xC876D0", Offset = "0xC860D0", VA = "0x180C876D0")]
    public void ResetTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E213 token=0x600E213 RVA=0xC876D0");
    }

    [Token(Token = "0x600E214")]
    [Address(RVA = "0xC876F0", Offset = "0xC860F0", VA = "0x180C876F0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E214 token=0x600E214 RVA=0xC876F0");
    }

    [Token(Token = "0x600E215")]
    [Address(RVA = "0xC87730", Offset = "0xC86130", VA = "0x180C87730")]
    public void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E215 token=0x600E215 RVA=0xC87730");
    }

    [Token(Token = "0x600E216")]
    [Address(RVA = "0xC877A0", Offset = "0xC861A0", VA = "0x180C877A0")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E216 token=0x600E216 RVA=0xC877A0");
    }

    [Token(Token = "0x600E217")]
    [Address(RVA = "0xC877D0", Offset = "0xC861D0", VA = "0x180C877D0")]
    public void ChangeTransport(ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E217 token=0x600E217 RVA=0xC877D0");
    }

    [Token(Token = "0x600E218")]
    [Address(RVA = "0xC87A90", Offset = "0xC86490", VA = "0x180C87A90")]
    private void SetLastNotificationId(string eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E218 token=0x600E218 RVA=0xC87A90");
    }

    [Token(Token = "0x600E219")]
    [Address(RVA = "0xC87B70", Offset = "0xC86570", VA = "0x180C87B70")]
    private void RequestCreate(ENotificationTransportType transportType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E219 token=0x600E219 RVA=0xC87B70");
    }

    [Token(Token = "0x600E21A")]
    [Address(RVA = "0xC87EA0", Offset = "0xC868A0", VA = "0x180C87EA0")]
    private void RequestOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21A token=0x600E21A RVA=0xC87EA0");
    }

    [Token(Token = "0x600E21B")]
    [Address(RVA = "0xC882D0", Offset = "0xC86CD0", VA = "0x180C882D0")]
    private void RequestClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21B token=0x600E21B RVA=0xC882D0");
    }

    [Token(Token = "0x600E21C")]
    [Address(RVA = "0xC883D0", Offset = "0xC86DD0", VA = "0x180C883D0")]
    private void ErrorHandler(long responseCode, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21C token=0x600E21C RVA=0xC883D0");
    }

    [Token(Token = "0x600E21D")]
    [Address(RVA = "0xC88710", Offset = "0xC87110", VA = "0x180C88710")]
    private void MessageHandler(long responseCode, byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21D token=0x600E21D RVA=0xC88710");
    }

    [Token(Token = "0x600E21E")]
    [Address(RVA = "0xC889A0", Offset = "0xC873A0", VA = "0x180C889A0")]
    private void HandleProcessResult(NotificationProcessResult processResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21E token=0x600E21E RVA=0xC889A0");
    }

    [Token(Token = "0x600E21F")]
    [Address(RVA = "0xC88B50", Offset = "0xC87550", VA = "0x180C88B50")]
    private void ProcessError(long responseCode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E21F token=0x600E21F RVA=0xC88B50");
    }

    [Token(Token = "0x600E220")]
    [Address(RVA = "0xC88E20", Offset = "0xC87820", VA = "0x180C88E20")]
    [AsyncStateMachine(typeof(_003CRecreateNotifierChannel_003Ed__37))]
    private void RecreateNotifierChannel(bool withDelay = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E220 token=0x600E220 RVA=0xC88E20");
    }

    [Token(Token = "0x600E221")]
    [Address(RVA = "0xC89000", Offset = "0xC87A00", VA = "0x180C89000")]
    private void CreateNotifierChannel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E221 token=0x600E221 RVA=0xC89000");
    }
}
