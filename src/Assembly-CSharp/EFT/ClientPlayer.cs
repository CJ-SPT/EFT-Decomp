// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BitPacking;
using Comfort.Common;
using Dissonance;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.Ballistics;
using EFT.GlobalEvents;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Network;
using EFT.NetworkPackets;
using EFT.Quests;
using EFT.Settings.Sound;
using EFT.SynchronizableObjects;
using EFT.Vehicle;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20020C6")]
[UsedImplicitly]
public class ClientPlayer : NetworkPlayer
{
    [Token(Token = "0x20020C7")]
    public interface IClientPlayerDataSender
    {
        [Token(Token = "0x17001E7B")]
        ulong BytesWritten
        {
            [Token(Token = "0x600D42C")]
            get;
        }

        [Token(Token = "0x1400026B")]
        event DataSender.DataSentDelegate DataSentEvent;

        [Token(Token = "0x600D42A")]
        void Send(ref Client2ServerPacket client2ServerPacket, float deltaTime, float time, float lastServerTime);

        [Token(Token = "0x600D42B")]
        void Dispatch();
    }

    [Token(Token = "0x20020C8")]
    public sealed class DataSender : IClientPlayerDataSender
    {
        [Token(Token = "0x20020C9")]
        public delegate void DataSentDelegate(ClientPlayer player, int bytes, ulong totalBytes);

        [Token(Token = "0x400BE20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private readonly ClientPlayer _player;

        [Token(Token = "0x400BE21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly SendDelegate _sendDelegate;

        [Token(Token = "0x400BE22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly IBitWriterStream _writerStream;

        [Token(Token = "0x400BE23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Client2ServerPacket _previousCriticalPacket;

        [Token(Token = "0x400BE24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x648")]
        private readonly LoopedQueue<Client2ServerPacket> _packetsQueue;

        [Token(Token = "0x400BE25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x650")]
        private ulong _bytesWritten;

        [Token(Token = "0x400BE26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x658")]
        private readonly float _sendRateLimitSeconds;

        [Token(Token = "0x400BE27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x65C")]
        private float _timeTillNextPacketsDispatch;

        [Token(Token = "0x400BE28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x660")]
        private float _deltaTimeFromLastCriticalPacket;

        [Token(Token = "0x400BE29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x664")]
        private int _nonCriticalPacketsCount;

        [Token(Token = "0x400BE2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x668")]
        [CompilerGenerated]
        private DataSentDelegate m__dataSentEvent;

        [Token(Token = "0x400BE2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x670")]
        public bool PreventDispatch;

        [Token(Token = "0x400BE2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x671")]
        private bool _hasCriticalDataToSend;

        [Token(Token = "0x17001E7C")]
        private ulong EFT_002EClientPlayer_002EIClientPlayerDataSender_002EBytesWritten
        {
            [Token(Token = "0x600D432")]
            [Address(RVA = "0xB54610", Offset = "0xB53010", VA = "0x180B54610", Slot = "6")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D432 token=0x600D432 RVA=0xB54610"); }
        }

        [Token(Token = "0x1400026C")]
        private event DataSentDelegate _dataSentEvent
        {
            [Token(Token = "0x600D42F")]
            [Address(RVA = "0xB54100", Offset = "0xB52B00", VA = "0x180B54100")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D42F token=0x600D42F RVA=0xB54100"); }
            [Token(Token = "0x600D430")]
            [Address(RVA = "0xB54200", Offset = "0xB52C00", VA = "0x180B54200")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D430 token=0x600D430 RVA=0xB54200"); }
        }

        [Token(Token = "0x1400026D")]
        private event DataSentDelegate EFT_002EClientPlayer_002EIClientPlayerDataSender_002EDataSentEvent
        {
            [Token(Token = "0x600D433")]
            [Address(RVA = "0xB54100", Offset = "0xB52B00", VA = "0x180B54100", Slot = "7")]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D433 token=0x600D433 RVA=0xB54100"); }
            [Token(Token = "0x600D434")]
            [Address(RVA = "0xB54200", Offset = "0xB52C00", VA = "0x180B54200", Slot = "8")]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D434 token=0x600D434 RVA=0xB54200"); }
        }

        [Token(Token = "0x600D431")]
        [Address(RVA = "0xB54300", Offset = "0xB52D00", VA = "0x180B54300")]
        internal DataSender(ClientPlayer player, SendDelegate sendDelegate, int sendRateFramesLimit)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D431 token=0x600D431 RVA=0xB54300");
        }

        [Token(Token = "0x600D435")]
        [Address(RVA = "0xB54620", Offset = "0xB53020", VA = "0x180B54620", Slot = "4")]
        private void EFT_002EClientPlayer_002EIClientPlayerDataSender_002ESend(
            ref Client2ServerPacket client2ServerPacket,
            float deltaTime,
            float time,
            float lastServerTime
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D435 token=0x600D435 RVA=0xB54620");
        }

        [Token(Token = "0x600D436")]
        [Address(RVA = "0xB54780", Offset = "0xB53180", VA = "0x180B54780", Slot = "5")]
        private void EFT_002EClientPlayer_002EIClientPlayerDataSender_002EDispatch()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D436 token=0x600D436 RVA=0xB54780");
        }

        [Token(Token = "0x600D437")]
        [Address(RVA = "0xB55190", Offset = "0xB53B90", VA = "0x180B55190")]
        private void SendMovementShort(float lastServerTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D437 token=0x600D437 RVA=0xB55190");
        }
    }

    [Token(Token = "0x20020CA")]
    internal sealed class ClientPlayerInventoryController : PlayerOwnerInventoryController, IOperationHandler
    {
        [Token(Token = "0x20020CB")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass12_0
        {
            [Token(Token = "0x400BE2F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public IResult operationResult;

            [Token(Token = "0x400BE30")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            public OperationState lastServerResult;

            [Token(Token = "0x400BE31")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public EFT.InventoryLogic.Operations.AbstractOperation operation;

            [Token(Token = "0x400BE32")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            public ClientPlayerInventoryController _003C_003E4__this;

            [Token(Token = "0x400BE33")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
            public Callback callback;

            [Token(Token = "0x600D448")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass12_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D448 token=0x600D448 RVA=0x6C2000");
            }

            [Token(Token = "0x600D449")]
            [Address(RVA = "0xB56860", Offset = "0xB55260", VA = "0x180B56860")]
            internal void _003CExecute_003Eg__TryFinalizeOperation_007C0(IResult result)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D449 token=0x600D449 RVA=0xB56860");
            }

            [Token(Token = "0x600D44A")]
            [Address(RVA = "0xB56CC0", Offset = "0xB556C0", VA = "0x180B56CC0")]
            internal void _003CExecute_003Eg__ProcessServerCallback_007C1(OperationState serverState)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44A token=0x600D44A RVA=0xB56CC0");
            }

            [Token(Token = "0x600D44B")]
            [Address(RVA = "0xB57340", Offset = "0xB55D40", VA = "0x180B57340")]
            internal void _003CExecute_003Eb__2(IResult executeResult)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44B token=0x600D44B RVA=0xB57340");
            }
        }

        [Token(Token = "0x400BE2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
        private readonly ClientPlayer _clientPlayer;

        [Token(Token = "0x400BE2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
        [CompilerGenerated]
        private readonly IPlayerSearchController PlayerSearchController__BackingField;

        [Token(Token = "0x17001E7D")]
        public override IPlayerSearchController PlayerSearchController
        {
            [Token(Token = "0x600D43C")]
            [Address(RVA = "0x809B30", Offset = "0x808530", VA = "0x180809B30", Slot = "153")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600D43C nativeRVA=0x809B30.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.PlayerSearchController__BackingField;
            }
        }

        [Token(Token = "0x600D43D")]
        [Address(RVA = "0xB55680", Offset = "0xB54080", VA = "0x180B55680")]
        internal ClientPlayerInventoryController(ClientPlayer player, Profile profile, MongoID firstId, ushort firstOperationId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D43D token=0x600D43D RVA=0xB55680");
        }

        [Token(Token = "0x600D43E")]
        [Address(RVA = "0xB55920", Offset = "0xB54320", VA = "0x180B55920", Slot = "162")]
        private OperationCreationResult EFT_002EInventoryLogic_002EIOperationHandler_002ECreateOperationFromDescriptor(
            InventoryOperationDescriptor descriptor
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D43E token=0x600D43E RVA=0xB55920");
        }

        [Token(Token = "0x600D43F")]
        [Address(RVA = "0xB55A70", Offset = "0xB54470", VA = "0x180B55A70", Slot = "155")]
        internal override SearchContentOperation CreateSearchOperation(SearchableItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D43F token=0x600D43F RVA=0xB55A70");
        }

        [Token(Token = "0x600D440")]
        [Address(RVA = "0xB55B00", Offset = "0xB54500", VA = "0x180B55B00")]
        internal void StopSearchOperation(SearchContentOperation operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D440 token=0x600D440 RVA=0xB55B00");
        }

        [Token(Token = "0x600D441")]
        [Address(RVA = "0xB55C90", Offset = "0xB54690", VA = "0x180B55C90", Slot = "138")]
        public override void StopRecorderOperation(bool immediate, out Task completionTask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D441 token=0x600D441 RVA=0xB55C90");
        }

        [Token(Token = "0x600D442")]
        [Address(RVA = "0xB55DC0", Offset = "0xB547C0", VA = "0x180B55DC0")]
        private void CheckDesync(int inventoryHashSum, bool badBeforeExecuting, EFT.InventoryLogic.Operations.AbstractOperation operation)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D442 token=0x600D442 RVA=0xB55DC0");
        }

        [Token(Token = "0x600D443")]
        private uint SetConfirmCallback<T>(T operation, Action<OperationState> callback)
            where T : EFT.InventoryLogic.Operations.AbstractOperation
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D443 token=0x600D443 RVA=unavailable");
        }

        [Token(Token = "0x600D444")]
        [Address(RVA = "0xB55FA0", Offset = "0xB549A0", VA = "0x180B55FA0", Slot = "98")]
        public override void ExecuteStationaryOperation(StationaryWeapon stationaryWeapon, [Optional] Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D444 token=0x600D444 RVA=0xB55FA0");
        }

        [Token(Token = "0x600D445")]
        [Address(RVA = "0xB560A0", Offset = "0xB54AA0", VA = "0x180B560A0", Slot = "100")]
        internal override void Execute(EFT.InventoryLogic.Operations.AbstractOperation operation, Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D445 token=0x600D445 RVA=0xB560A0");
        }

        [Token(Token = "0x600D446")]
        [Address(RVA = "0xB56740", Offset = "0xB55140", VA = "0x180B56740", Slot = "128")]
        protected override void NotifyMagazineChecked(string name)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D446 token=0x600D446 RVA=0xB56740");
        }

        [Token(Token = "0x600D447")]
        [Address(RVA = "0xB56830", Offset = "0xB55230", VA = "0x180B56830", Slot = "136")]
        public override void GetTraderServicesDataFromServer(string traderId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D447 token=0x600D447 RVA=0xB56830");
        }
    }

    [Token(Token = "0x20020CC")]
    private sealed class PlayerVoipController : IPlayerVoipController, IDisposable
    {
        [Token(Token = "0x20020CD")]
        internal readonly struct Restriction
        {
            [Token(Token = "0x400BE4A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            [CompilerGenerated]
            private readonly DateTime DateTime__BackingField;

            [Token(Token = "0x400BE4B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            [CompilerGenerated]
            private readonly DateTime Created__BackingField;

            [Token(Token = "0x17001E87")]
            internal DateTime DateTime
            {
                [Token(Token = "0x600D46F")]
                [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
                [CompilerGenerated]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46F token=0x600D46F RVA=0x9B4CF0"); }
            }

            [Token(Token = "0x17001E88")]
            internal DateTime Created
            {
                [Token(Token = "0x600D470")]
                [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20")]
                [CompilerGenerated]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D470 token=0x600D470 RVA=0x911A20"); }
            }

            [Token(Token = "0x17001E89")]
            internal bool Completed
            {
                [Token(Token = "0x600D471")]
                [Address(RVA = "0xB59C70", Offset = "0xB58670", VA = "0x180B59C70")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D471 token=0x600D471 RVA=0xB59C70"); }
            }

            [Token(Token = "0x17001E8A")]
            internal TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D472")]
                [Address(RVA = "0xB59CE0", Offset = "0xB586E0", VA = "0x180B59CE0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D472 token=0x600D472 RVA=0xB59CE0"); }
            }

            [Token(Token = "0x600D46C")]
            [Address(RVA = "0xB59B40", Offset = "0xB58540", VA = "0x180B59B40")]
            internal Restriction(in DateTime dateTime, in DateTime created)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46C token=0x600D46C RVA=0xB59B40");
            }

            [Token(Token = "0x600D46D")]
            [Address(RVA = "0xB59B50", Offset = "0xB58550", VA = "0x180B59B50")]
            internal Restriction(in DateTime dateTime)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46D token=0x600D46D RVA=0xB59B50");
            }

            [Token(Token = "0x600D46E")]
            [Address(RVA = "0xB59BC0", Offset = "0xB585C0", VA = "0x180B59BC0")]
            internal Restriction(in TimeSpan timeSpan)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46E token=0x600D46E RVA=0xB59BC0");
            }

            [Token(Token = "0x600D473")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            internal void LogIsCompleted()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D473 token=0x600D473 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020CE")]
        internal sealed class TalksRegistry
        {
            [Token(Token = "0x20020CF")]
            private struct Talk
            {
                [Token(Token = "0x400BE50")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
                public DateTime From;

                [Token(Token = "0x400BE51")]
                [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
                public DateTime To;

                [Token(Token = "0x17001E8B")]
                public TimeSpan Duration
                {
                    [Token(Token = "0x600D479")]
                    [Address(RVA = "0xB5A640", Offset = "0xB59040", VA = "0x180B5A640")]
                    get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D479 token=0x600D479 RVA=0xB5A640"); }
                }
            }

            [Token(Token = "0x400BE4C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            private TimeSpan _activationsInterval;

            [Token(Token = "0x400BE4D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            private List<Talk> _talks;

            [Token(Token = "0x400BE4E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            private byte _activationsLimit;

            [Token(Token = "0x400BE4F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TimeSpan _size;

            [Token(Token = "0x600D474")]
            [Address(RVA = "0xB59DE0", Offset = "0xB587E0", VA = "0x180B59DE0")]
            internal static TalksRegistry Create(byte activationsLimit, float activationsInterval, float speakingInterval)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D474 token=0x600D474 RVA=0xB59DE0");
            }

            [Token(Token = "0x600D475")]
            [Address(RVA = "0xB5A050", Offset = "0xB58A50", VA = "0x180B5A050")]
            internal void RegisterTalking(DateTime from, DateTime to)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D475 token=0x600D475 RVA=0xB5A050");
            }

            [Token(Token = "0x600D476")]
            [Address(RVA = "0xB5A250", Offset = "0xB58C50", VA = "0x180B5A250")]
            internal TimeSpan TalksDuration(DateTime dateTime)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D476 token=0x600D476 RVA=0xB5A250");
            }

            [Token(Token = "0x600D477")]
            [Address(RVA = "0xB5A500", Offset = "0xB58F00", VA = "0x180B5A500")]
            internal bool CanTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D477 token=0x600D477 RVA=0xB5A500");
            }

            [Token(Token = "0x600D478")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public TalksRegistry()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D478 token=0x600D478 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D0")]
        private abstract class AbstractState
        {
            [Token(Token = "0x400BE52")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            [CompilerGenerated]
            private PlayerVoipController Controller__BackingField;

            [Token(Token = "0x17001E8C")]
            internal abstract EVoipControllerStatus Status
            {
                [Token(Token = "0x600D47A")]
                get;
            }

            [Token(Token = "0x17001E8D")]
            internal PlayerVoipController Controller
            {
                [Token(Token = "0x600D47B")]
                [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
                [CompilerGenerated]
                get
                {
                    // Reimplemented token=0x0600D47B nativeRVA=0x747140.
                    // Evidence: evidence/leaf-accessors-recovery.json.
                    return this.Controller__BackingField;
                }
                [Token(Token = "0x600D47C")]
                [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
                [CompilerGenerated]
                set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D47C token=0x600D47C RVA=0x700780"); }
            }

            [Token(Token = "0x17001E8E")]
            internal TalksRegistry TalksRegistry
            {
                [Token(Token = "0x600D47D")]
                [Address(RVA = "0xB5A6B0", Offset = "0xB590B0", VA = "0x180B5A6B0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D47D token=0x600D47D RVA=0xB5A6B0"); }
            }

            [Token(Token = "0x17001E8F")]
            internal bool IsCurrent
            {
                [Token(Token = "0x600D47E")]
                [Address(RVA = "0xB5A6D0", Offset = "0xB590D0", VA = "0x180B5A6D0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D47E token=0x600D47E RVA=0xB5A6D0"); }
            }

            [Token(Token = "0x17001E90")]
            protected DissonanceComms DissonanceComms
            {
                [Token(Token = "0x600D47F")]
                [Address(RVA = "0xB5A6F0", Offset = "0xB590F0", VA = "0x180B5A6F0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D47F token=0x600D47F RVA=0xB5A6F0"); }
            }

            [Token(Token = "0x17001E91")]
            internal abstract TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D480")]
                get;
            }

            [Token(Token = "0x600D481")]
            [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "6")]
            internal virtual EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D481 token=0x600D481 RVA=0xB5A720");
            }

            [Token(Token = "0x600D482")]
            [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "7")]
            internal virtual EVoipControllerStatus ToggleTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D482 token=0x600D482 RVA=0xB5A720");
            }

            [Token(Token = "0x600D483")]
            [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "8")]
            internal virtual EVoipControllerStatus StopTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D483 token=0x600D483 RVA=0xB5A720");
            }

            [Token(Token = "0x600D484")]
            [Address(RVA = "0xB5A740", Offset = "0xB59140", VA = "0x180B5A740", Slot = "9")]
            internal virtual void VoipEnabled()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D484 token=0x600D484 RVA=0xB5A740");
            }

            [Token(Token = "0x600D485")]
            [Address(RVA = "0xB5A860", Offset = "0xB59260", VA = "0x180B5A860", Slot = "10")]
            internal virtual void VoipDisabled()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D485 token=0x600D485 RVA=0xB5A860");
            }

            [Token(Token = "0x600D486")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
            internal virtual void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D486 token=0x600D486 RVA=0x6C2000");
            }

            [Token(Token = "0x600D487")]
            [Address(RVA = "0xB5AA10", Offset = "0xB59410", VA = "0x180B5AA10", Slot = "12")]
            internal virtual void DeviceChangedHandler()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D487 token=0x600D487 RVA=0xB5AA10");
            }

            [Token(Token = "0x600D488")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            protected AbstractState()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D488 token=0x600D488 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D1")]
        private abstract class AbstractStateMuted : AbstractState
        {
            [Token(Token = "0x600D489")]
            [Address(RVA = "0xB5AC10", Offset = "0xB59610", VA = "0x180B5AC10", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D489 token=0x600D489 RVA=0xB5AC10");
            }

            [Token(Token = "0x600D48A")]
            [Address(RVA = "0xB5ACB0", Offset = "0xB596B0", VA = "0x180B5ACB0", Slot = "9")]
            internal override void VoipEnabled()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48A token=0x600D48A RVA=0xB5ACB0");
            }

            [Token(Token = "0x600D48B")]
            [Address(RVA = "0xB5AFC0", Offset = "0xB599C0", VA = "0x180B5AFC0", Slot = "11")]
            internal override void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48B token=0x600D48B RVA=0xB5AFC0");
            }

            [Token(Token = "0x600D48C")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            protected AbstractStateMuted()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48C token=0x600D48C RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D2")]
        private sealed class StateOff : AbstractStateRestricted
        {
            [Token(Token = "0x17001E92")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D48D")]
                [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48D token=0x600D48D RVA=0x6C36F0"); }
            }

            [Token(Token = "0x17001E93")]
            internal override TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D490")]
                [Address(RVA = "0xB5AFF0", Offset = "0xB599F0", VA = "0x180B5AFF0", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D490 token=0x600D490 RVA=0xB5AFF0"); }
            }

            [Token(Token = "0x600D48E")]
            [Address(RVA = "0xB5AFE0", Offset = "0xB599E0", VA = "0x180B5AFE0", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48E token=0x600D48E RVA=0xB5AFE0");
            }

            [Token(Token = "0x600D48F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
            internal override void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D48F token=0x600D48F RVA=0x6C2000");
            }

            [Token(Token = "0x600D491")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateOff()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D491 token=0x600D491 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D3")]
        private sealed class StateReady : AbstractStateMuted
        {
            [Token(Token = "0x17001E94")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D492")]
                [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D492 token=0x600D492 RVA=0xB5B000"); }
            }

            [Token(Token = "0x17001E95")]
            internal override TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D493")]
                [Address(RVA = "0xB5B010", Offset = "0xB59A10", VA = "0x180B5B010", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D493 token=0x600D493 RVA=0xB5B010"); }
            }

            [Token(Token = "0x600D494")]
            [Address(RVA = "0xB5B070", Offset = "0xB59A70", VA = "0x180B5B070", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D494 token=0x600D494 RVA=0xB5B070");
            }

            [Token(Token = "0x600D495")]
            [Address(RVA = "0xB5B120", Offset = "0xB59B20", VA = "0x180B5B120", Slot = "7")]
            internal override EVoipControllerStatus ToggleTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D495 token=0x600D495 RVA=0xB5B120");
            }

            [Token(Token = "0x600D496")]
            [Address(RVA = "0xB5B2B0", Offset = "0xB59CB0", VA = "0x180B5B2B0")]
            private EVoipControllerStatus BlockTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D496 token=0x600D496 RVA=0xB5B2B0");
            }

            [Token(Token = "0x600D497")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateReady()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D497 token=0x600D497 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D4")]
        private sealed class StateTalking : AbstractState
        {
            [Token(Token = "0x400BE53")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            private Restriction _restriction;

            [Token(Token = "0x17001E96")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D498")]
                [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D498 token=0x600D498 RVA=0x90B070"); }
            }

            [Token(Token = "0x17001E97")]
            internal override TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D499")]
                [Address(RVA = "0xB5AFF0", Offset = "0xB599F0", VA = "0x180B5AFF0", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D499 token=0x600D499 RVA=0xB5AFF0"); }
            }

            [Token(Token = "0x600D49A")]
            [Address(RVA = "0xB5B2E0", Offset = "0xB59CE0", VA = "0x180B5B2E0", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49A token=0x600D49A RVA=0xB5B2E0");
            }

            [Token(Token = "0x600D49B")]
            [Address(RVA = "0xB5B6F0", Offset = "0xB5A0F0", VA = "0x180B5B6F0", Slot = "7")]
            internal override EVoipControllerStatus ToggleTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49B token=0x600D49B RVA=0xB5B6F0");
            }

            [Token(Token = "0x600D49C")]
            [Address(RVA = "0xB5B710", Offset = "0xB5A110", VA = "0x180B5B710", Slot = "8")]
            internal override EVoipControllerStatus StopTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49C token=0x600D49C RVA=0xB5B710");
            }

            [Token(Token = "0x600D49D")]
            [Address(RVA = "0xB5B7C0", Offset = "0xB5A1C0", VA = "0x180B5B7C0", Slot = "11")]
            internal override void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49D token=0x600D49D RVA=0xB5B7C0");
            }

            [Token(Token = "0x600D49E")]
            [Address(RVA = "0xB5B860", Offset = "0xB5A260", VA = "0x180B5B860")]
            private void LimitTalk()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49E token=0x600D49E RVA=0xB5B860");
            }

            [Token(Token = "0x600D49F")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateTalking()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D49F token=0x600D49F RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D5")]
        private abstract class AbstractStateRestricted : AbstractStateMuted
        {
            [Token(Token = "0x400BE54")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            protected Restriction Restriction;

            [Token(Token = "0x17001E98")]
            internal override TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D4A0")]
                [Address(RVA = "0xB5AFF0", Offset = "0xB599F0", VA = "0x180B5AFF0", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A0 token=0x600D4A0 RVA=0xB5AFF0"); }
            }

            [Token(Token = "0x600D4A1")]
            [Address(RVA = "0xB5B8F0", Offset = "0xB5A2F0", VA = "0x180B5B8F0", Slot = "11")]
            internal override void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A1 token=0x600D4A1 RVA=0xB5B8F0");
            }

            [Token(Token = "0x600D4A2")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            protected AbstractStateRestricted()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A2 token=0x600D4A2 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D6")]
        private sealed class StateLimited : AbstractStateRestricted
        {
            [Token(Token = "0x17001E99")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D4A3")]
                [Address(RVA = "0xB5B940", Offset = "0xB5A340", VA = "0x180B5B940", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A3 token=0x600D4A3 RVA=0xB5B940"); }
            }

            [Token(Token = "0x600D4A4")]
            [Address(RVA = "0xB5B950", Offset = "0xB5A350", VA = "0x180B5B950", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A4 token=0x600D4A4 RVA=0xB5B950");
            }

            [Token(Token = "0x600D4A5")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateLimited()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A5 token=0x600D4A5 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D7")]
        private sealed class StateBlocked : AbstractStateRestricted
        {
            [Token(Token = "0x17001E9A")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D4A6")]
                [Address(RVA = "0xB5BA30", Offset = "0xB5A430", VA = "0x180B5BA30", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A6 token=0x600D4A6 RVA=0xB5BA30"); }
            }

            [Token(Token = "0x600D4A7")]
            [Address(RVA = "0xB5BA40", Offset = "0xB5A440", VA = "0x180B5BA40", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A7 token=0x600D4A7 RVA=0xB5BA40");
            }

            [Token(Token = "0x600D4A8")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateBlocked()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A8 token=0x600D4A8 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D8")]
        private sealed class StateBanned : AbstractStateRestricted
        {
            [Token(Token = "0x17001E9B")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D4AA")]
                [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AA token=0x600D4AA RVA=0xB5BC10"); }
            }

            [Token(Token = "0x17001E9C")]
            internal bool BanCompleted
            {
                [Token(Token = "0x600D4AC")]
                [Address(RVA = "0xB5BCA0", Offset = "0xB5A6A0", VA = "0x180B5BCA0")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AC token=0x600D4AC RVA=0xB5BCA0"); }
            }

            [Token(Token = "0x17001E9D")]
            internal override TimeSpan TimeToNextStatus
            {
                [Token(Token = "0x600D4AD")]
                [Address(RVA = "0xB5AFF0", Offset = "0xB599F0", VA = "0x180B5AFF0", Slot = "5")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AD token=0x600D4AD RVA=0xB5AFF0"); }
            }

            [Token(Token = "0x600D4A9")]
            [Address(RVA = "0xB5BB90", Offset = "0xB5A590", VA = "0x180B5BB90")]
            internal static StateBanned Create(PlayerVoipController controller)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4A9 token=0x600D4A9 RVA=0xB5BB90");
            }

            [Token(Token = "0x600D4AB")]
            [Address(RVA = "0xB5BC20", Offset = "0xB5A620", VA = "0x180B5BC20", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AB token=0x600D4AB RVA=0xB5BC20");
            }

            [Token(Token = "0x600D4AE")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateBanned()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AE token=0x600D4AE RVA=0x6C2000");
            }
        }

        [Token(Token = "0x20020D9")]
        private sealed class StateMicrophoneFail : AbstractStateRestricted
        {
            [Token(Token = "0x17001E9E")]
            internal override EVoipControllerStatus Status
            {
                [Token(Token = "0x600D4AF")]
                [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "4")]
                get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4AF token=0x600D4AF RVA=0xB5BCB0"); }
            }

            [Token(Token = "0x600D4B0")]
            [Address(RVA = "0xB5BCC0", Offset = "0xB5A6C0", VA = "0x180B5BCC0", Slot = "6")]
            internal override EVoipControllerStatus Run()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B0 token=0x600D4B0 RVA=0xB5BCC0");
            }

            [Token(Token = "0x600D4B1")]
            [Address(RVA = "0xB5AFC0", Offset = "0xB599C0", VA = "0x180B5AFC0", Slot = "11")]
            internal override void Update()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B1 token=0x600D4B1 RVA=0xB5AFC0");
            }

            [Token(Token = "0x600D4B2")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public StateMicrophoneFail()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B2 token=0x600D4B2 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x400BE34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private ClientPlayer _clientPlayer;

        [Token(Token = "0x400BE35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly CompositeDisposable _compositeDisposable;

        [Token(Token = "0x400BE36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly TalksRegistry _talksRegistry;

        [Token(Token = "0x400BE37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private readonly StateReady _stateReady;

        [Token(Token = "0x400BE38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private readonly StateTalking _stateTalking;

        [Token(Token = "0x400BE39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private readonly StateLimited _stateLimited;

        [Token(Token = "0x400BE3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private readonly StateBlocked _stateBlocked;

        [Token(Token = "0x400BE3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private readonly StateBanned _stateBanned;

        [Token(Token = "0x400BE3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private readonly StateOff _stateOff;

        [Token(Token = "0x400BE3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private readonly StateMicrophoneFail _stateMicrophoneFail;

        [Token(Token = "0x400BE3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private AbstractState _currentState;

        [Token(Token = "0x400BE3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private readonly TimeSpan BlockingTime__BackingField;

        [Token(Token = "0x400BE40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        [CompilerGenerated]
        private readonly TimeSpan SpeakingSecondsInterval__BackingField;

        [Token(Token = "0x400BE41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private readonly TimeSpan SpeakingSecondsLimit__BackingField;

        [Token(Token = "0x400BE42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private readonly TimeSpan SpeakingPause__BackingField;

        [Token(Token = "0x400BE43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private DateTime? _interactionDateTime;

        [Token(Token = "0x400BE44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private bool _voIPEnabled;

        [Token(Token = "0x400BE45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x99")]
        private bool _forceMuteVoIP;

        [Token(Token = "0x400BE46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        [CompilerGenerated]
        private readonly BindableState<EVoipControllerStatus> Status__BackingField;

        [Token(Token = "0x400BE47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        [CompilerGenerated]
        private readonly BindableState<bool> HasInteraction__BackingField;

        [Token(Token = "0x400BE48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        [CompilerGenerated]
        private readonly BindableState<bool> TalkDetected__BackingField;

        [Token(Token = "0x400BE49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        [CompilerGenerated]
        private Action m_AbuseNotification;

        [Token(Token = "0x17001E7E")]
        private DissonanceComms DissonanceComms
        {
            [Token(Token = "0x600D44C")]
            [Address(RVA = "0xB576B0", Offset = "0xB560B0", VA = "0x180B576B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44C token=0x600D44C RVA=0xB576B0"); }
        }

        [Token(Token = "0x17001E7F")]
        private TimeSpan BlockingTime
        {
            [Token(Token = "0x600D44D")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44D token=0x600D44D RVA=0x722830"); }
        }

        [Token(Token = "0x17001E80")]
        private TimeSpan SpeakingSecondsInterval
        {
            [Token(Token = "0x600D44E")]
            [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44E token=0x600D44E RVA=0x6F3AD0"); }
        }

        [Token(Token = "0x17001E81")]
        private TimeSpan SpeakingSecondsLimit
        {
            [Token(Token = "0x600D44F")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D44F token=0x600D44F RVA=0x722900"); }
        }

        [Token(Token = "0x17001E82")]
        private TimeSpan SpeakingPause
        {
            [Token(Token = "0x600D450")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D450 token=0x600D450 RVA=0x702D60"); }
        }

        [Token(Token = "0x17001E83")]
        public BindableState<EVoipControllerStatus> Status
        {
            [Token(Token = "0x600D453")]
            [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600D453 nativeRVA=0x702D50.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Status__BackingField;
            }
        }

        [Token(Token = "0x17001E84")]
        public BindableState<bool> HasInteraction
        {
            [Token(Token = "0x600D454")]
            [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20", Slot = "5")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600D454 nativeRVA=0x702D20.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HasInteraction__BackingField;
            }
        }

        [Token(Token = "0x17001E85")]
        public BindableState<bool> TalkDetected
        {
            [Token(Token = "0x600D455")]
            [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0", Slot = "6")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600D455 nativeRVA=0x722BC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.TalkDetected__BackingField;
            }
        }

        [Token(Token = "0x17001E86")]
        private TimeSpan EFT_002EIPlayerVoipController_002ETimeToNextStatus
        {
            [Token(Token = "0x600D45C")]
            [Address(RVA = "0xB58BC0", Offset = "0xB575C0", VA = "0x180B58BC0", Slot = "7")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45C token=0x600D45C RVA=0xB58BC0"); }
        }

        [Token(Token = "0x1400026E")]
        public event Action AbuseNotification
        {
            [Token(Token = "0x600D456")]
            [Address(RVA = "0xB586D0", Offset = "0xB570D0", VA = "0x180B586D0", Slot = "12")]
            [CompilerGenerated]
            add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D456 token=0x600D456 RVA=0xB586D0"); }
            [Token(Token = "0x600D457")]
            [Address(RVA = "0xB587D0", Offset = "0xB571D0", VA = "0x180B587D0", Slot = "13")]
            [CompilerGenerated]
            remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D457 token=0x600D457 RVA=0xB587D0"); }
        }

        [Token(Token = "0x600D451")]
        [Address(RVA = "0xB576D0", Offset = "0xB560D0", VA = "0x180B576D0")]
        internal PlayerVoipController([NotNull] ClientPlayer clientPlayer, [NotNull] SoundSettingsGroup soundSettings)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D451 token=0x600D451 RVA=0xB576D0");
        }

        [Token(Token = "0x600D452")]
        [Address(RVA = "0xB58530", Offset = "0xB56F30", VA = "0x180B58530", Slot = "14")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D452 token=0x600D452 RVA=0xB58530");
        }

        [Token(Token = "0x600D458")]
        [Address(RVA = "0xB588D0", Offset = "0xB572D0", VA = "0x180B588D0")]
        internal void VoipAbuseNotification()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D458 token=0x600D458 RVA=0xB588D0");
        }

        [Token(Token = "0x600D459")]
        [Address(RVA = "0xB588F0", Offset = "0xB572F0", VA = "0x180B588F0")]
        internal void Update()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D459 token=0x600D459 RVA=0xB588F0");
        }

        [Token(Token = "0x600D45A")]
        [Address(RVA = "0xB58A30", Offset = "0xB57430", VA = "0x180B58A30")]
        private void UpdateInteraction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45A token=0x600D45A RVA=0xB58A30");
        }

        [Token(Token = "0x600D45B")]
        [Address(RVA = "0xB58B40", Offset = "0xB57540", VA = "0x180B58B40")]
        private void SetDefaultInteractionDateTime()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45B token=0x600D45B RVA=0xB58B40");
        }

        [Token(Token = "0x600D45D")]
        [Address(RVA = "0xB58BF0", Offset = "0xB575F0", VA = "0x180B58BF0", Slot = "8")]
        private EVoipControllerStatus EFT_002EIPlayerVoipController_002EToggleTalk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45D token=0x600D45D RVA=0xB58BF0");
        }

        [Token(Token = "0x600D45E")]
        [Address(RVA = "0xB58C20", Offset = "0xB57620", VA = "0x180B58C20", Slot = "9")]
        private EVoipControllerStatus EFT_002EIPlayerVoipController_002EStopTalk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45E token=0x600D45E RVA=0xB58C20");
        }

        [Token(Token = "0x600D45F")]
        [Address(RVA = "0xB58C50", Offset = "0xB57650", VA = "0x180B58C50", Slot = "10")]
        private void EFT_002EIPlayerVoipController_002EReportAbuse()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D45F token=0x600D45F RVA=0xB58C50");
        }

        [Token(Token = "0x600D460")]
        [Address(RVA = "0xB58CD0", Offset = "0xB576D0", VA = "0x180B58CD0", Slot = "11")]
        public void ForceMuteVoIP(bool enable)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D460 token=0x600D460 RVA=0xB58CD0");
        }

        [Token(Token = "0x600D461")]
        [Address(RVA = "0xB58D40", Offset = "0xB57740", VA = "0x180B58D40")]
        private EVoipControllerStatus RunState(AbstractState state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D461 token=0x600D461 RVA=0xB58D40");
        }

        [Token(Token = "0x600D462")]
        [Address(RVA = "0xB58F90", Offset = "0xB57990", VA = "0x180B58F90")]
        private void UpdatePlayerVoipState(EVoipControllerStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D462 token=0x600D462 RVA=0xB58F90");
        }

        [Token(Token = "0x600D463")]
        [Address(RVA = "0xB59000", Offset = "0xB57A00", VA = "0x180B59000")]
        private void OnVoipEnabledChanged(bool enabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D463 token=0x600D463 RVA=0xB59000");
        }

        [Token(Token = "0x600D464")]
        [Address(RVA = "0xB59060", Offset = "0xB57A60", VA = "0x180B59060")]
        private void AudioConfigurationChangedHandler(bool hasChanged)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D464 token=0x600D464 RVA=0xB59060");
        }

        [Token(Token = "0x600D465")]
        [Address(RVA = "0xB590D0", Offset = "0xB57AD0", VA = "0x180B590D0")]
        private void OnVoipDeviceChanged(string device)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D465 token=0x600D465 RVA=0xB590D0");
        }

        [Token(Token = "0x600D466")]
        [Address(RVA = "0xB59350", Offset = "0xB57D50", VA = "0x180B59350")]
        private Restriction CreateTalkRestriction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D466 token=0x600D466 RVA=0xB59350");
        }

        [Token(Token = "0x600D467")]
        [Address(RVA = "0xB59630", Offset = "0xB58030", VA = "0x180B59630")]
        private Restriction CreateLimitRestriction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D467 token=0x600D467 RVA=0xB59630");
        }

        [Token(Token = "0x600D468")]
        [Address(RVA = "0xB59700", Offset = "0xB58100", VA = "0x180B59700")]
        private Restriction CreateBanRestriction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D468 token=0x600D468 RVA=0xB59700");
        }

        [Token(Token = "0x600D469")]
        [Address(RVA = "0xB597D0", Offset = "0xB581D0", VA = "0x180B597D0")]
        private Restriction CreateBlockRestriction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D469 token=0x600D469 RVA=0xB597D0");
        }

        [Token(Token = "0x600D46A")]
        [Address(RVA = "0xB59890", Offset = "0xB58290", VA = "0x180B59890")]
        private void TryDetectTalk()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46A token=0x600D46A RVA=0xB59890");
        }

        [Token(Token = "0x600D46B")]
        [Address(RVA = "0xB59AC0", Offset = "0xB584C0", VA = "0x180B59AC0")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D46B token=0x600D46B RVA=0xB59AC0");
        }
    }

    [Token(Token = "0x20020DA")]
    private readonly struct OperationState
    {
        [Token(Token = "0x400BE55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly int InventoryHash;

        [Token(Token = "0x400BE56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public readonly bool BadBeforeExecution;

        [Token(Token = "0x400BE57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly EOperationStatus Status;

        [Token(Token = "0x400BE58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly string Error;

        [Token(Token = "0x600D4B3")]
        [Address(RVA = "0xB5BD40", Offset = "0xB5A740", VA = "0x180B5BD40")]
        public OperationState(int inventoryHash, bool badBeforeExecution, EOperationStatus status, string error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B3 token=0x600D4B3 RVA=0xB5BD40");
        }
    }

    [Token(Token = "0x20020DB")]
    public delegate void SendDelegate(NetworkChannel channel, NetworkMessageType messageType, in ArraySegment<byte> segment);

    [Token(Token = "0x20020DC")]
    internal sealed class ChunkedProfileSpawnParameters
    {
        [Token(Token = "0x400BE59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer Player;

        [Token(Token = "0x400BE5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public byte[] MessageTail;

        [Token(Token = "0x400BE5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback Callback;

        [Token(Token = "0x400BE5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool IsAlive;

        [Token(Token = "0x400BE5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public Quaternion Rotation;

        [Token(Token = "0x400BE5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public bool IsInPronePose;

        [Token(Token = "0x400BE5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float PoseLevel;

        [Token(Token = "0x400BE60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public EVoipState VoipState;

        [Token(Token = "0x400BE61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x45")]
        public bool IsInBufferZone;

        [Token(Token = "0x400BE62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public int BufferZoneUsageTimeLeft;

        [Token(Token = "0x400BE63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public bool LeftStance;

        [Token(Token = "0x600D4B8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ChunkedProfileSpawnParameters()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B8 token=0x600D4B8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x20020DD")]
    private struct EndedCutsceneInfoForServer
    {
        [Token(Token = "0x400BE64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string calledOnSceneName;

        [Token(Token = "0x400BE65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public int cutseneID;
    }

    [Serializable]
    [Token(Token = "0x20020DE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400BE66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400BE67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<TacticalComboVisualController, LightsState> _003C_003E9__259_0;

        [Token(Token = "0x400BE68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Slot, Item> _003C_003E9__260_0;

        [Token(Token = "0x400BE69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<LightComponent, LightsState> _003C_003E9__260_1;

        [Token(Token = "0x600D4B9")]
        [Address(RVA = "0xB5BF80", Offset = "0xB5A980", VA = "0x180B5BF80")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4B9 token=0x600D4B9 RVA=0xB5BF80");
        }

        [Token(Token = "0x600D4BA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BA token=0x600D4BA RVA=0x6C2000");
        }

        [Token(Token = "0x600D4BB")]
        [Address(RVA = "0xB5C020", Offset = "0xB5AA20", VA = "0x180B5C020")]
        internal LightsState _003CSendHeadlightsPacket_003Eb__259_0(TacticalComboVisualController x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BB token=0x600D4BB RVA=0xB5C020");
        }

        [Token(Token = "0x600D4BC")]
        [Address(RVA = "0x7BF060", Offset = "0x7BDA60", VA = "0x1807BF060")]
        internal Item _003CSendWeaponLightPacket_003Eb__260_0(Slot x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BC token=0x600D4BC RVA=0x7BF060");
        }

        [Token(Token = "0x600D4BD")]
        [Address(RVA = "0xB5C0D0", Offset = "0xB5AAD0", VA = "0x180B5C0D0")]
        internal LightsState _003CSendWeaponLightPacket_003Eb__260_1(LightComponent x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BD token=0x600D4BD RVA=0xB5C0D0");
        }
    }

    [Serializable]
    [Token(Token = "0x20020DF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__45<TClientPlayer>
        where TClientPlayer : ClientPlayer
    {
        [Token(Token = "0x400BE6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__45<TClientPlayer> _003C_003E9;

        [Token(Token = "0x400BE6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__45_0;

        [Token(Token = "0x400BE6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<float> _003C_003E9__45_1;

        [Token(Token = "0x600D4BE")]
        static _003C_003Ec__45()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BE token=0x600D4BE RVA=unavailable");
        }

        [Token(Token = "0x600D4BF")]
        public _003C_003Ec__45()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4BF token=0x600D4BF RVA=unavailable");
        }

        [Token(Token = "0x600D4C0")]
        internal float _003CCreate_003Eb__45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C0 token=0x600D4C0 RVA=unavailable");
        }

        [Token(Token = "0x600D4C1")]
        internal float _003CCreate_003Eb__45_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C1 token=0x600D4C1 RVA=unavailable");
        }
    }

    [Token(Token = "0x20020E0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400BE6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Callback callback;

        [Token(Token = "0x600D4C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C2 token=0x600D4C2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4C3")]
        [Address(RVA = "0xB5C160", Offset = "0xB5AB60", VA = "0x180B5C160")]
        internal void _003CInteract_003Eb__0(bool succeed)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C3 token=0x600D4C3 RVA=0xB5C160");
        }
    }

    [Token(Token = "0x20020E1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass167_0
    {
        [Token(Token = "0x400BE6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public byte[] profileZip;

        [Token(Token = "0x400BE6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Profile profile;

        [Token(Token = "0x600D4C4")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass167_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C4 token=0x600D4C4 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4C5")]
        [Address(RVA = "0xB5C230", Offset = "0xB5AC30", VA = "0x180B5C230")]
        internal void _003CCompleteDeserializeInitialData_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C5 token=0x600D4C5 RVA=0xB5C230");
        }
    }

    [Token(Token = "0x20020E2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass167_1
    {
        [Token(Token = "0x400BE70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string pointName;

        [Token(Token = "0x600D4C6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass167_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C6 token=0x600D4C6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4C7")]
        [Address(RVA = "0xB5C4B0", Offset = "0xB5AEB0", VA = "0x180B5C4B0")]
        internal bool _003CCompleteDeserializeInitialData_003Eb__1(SecretExfiltrationPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C7 token=0x600D4C7 RVA=0xB5C4B0");
        }
    }

    [Token(Token = "0x20020E3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400BE71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool withNetwork;

        [Token(Token = "0x400BE73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<EmptyHandsController, IEmptyHandsController> process;

        [Token(Token = "0x400BE74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4C8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C8 token=0x600D4C8 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4C9")]
        [Address(RVA = "0xB5C520", Offset = "0xB5AF20", VA = "0x180B5C520")]
        internal EmptyHandsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4C9 token=0x600D4C9 RVA=0xB5C520");
        }

        [Token(Token = "0x600D4CA")]
        [Address(RVA = "0xB5C560", Offset = "0xB5AF60", VA = "0x180B5C560")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CA token=0x600D4CA RVA=0xB5C560");
        }

        [Token(Token = "0x600D4CB")]
        [Address(RVA = "0xB5C630", Offset = "0xB5B030", VA = "0x180B5C630")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CB token=0x600D4CB RVA=0xB5C630");
        }
    }

    [Token(Token = "0x20020E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass180_0
    {
        [Token(Token = "0x400BE75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public LootableContainer container;

        [Token(Token = "0x600D4CC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass180_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CC token=0x600D4CC RVA=0x6C2000");
        }

        [Token(Token = "0x600D4CD")]
        [Address(RVA = "0xB5C6E0", Offset = "0xB5B0E0", VA = "0x180B5C6E0")]
        internal void _003CTryInteractionCallback_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CD token=0x600D4CD RVA=0xB5C6E0");
        }
    }

    [Token(Token = "0x20020E5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400BE77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Weapon weapon;

        [Token(Token = "0x400BE79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<FirearmController, IFirearmHandsController> process;

        [Token(Token = "0x400BE7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4CE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CE token=0x600D4CE RVA=0x6C2000");
        }

        [Token(Token = "0x600D4CF")]
        [Address(RVA = "0xB5C870", Offset = "0xB5B270", VA = "0x180B5C870")]
        internal FirearmController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4CF token=0x600D4CF RVA=0xB5C870");
        }

        [Token(Token = "0x600D4D0")]
        [Address(RVA = "0xB5C8F0", Offset = "0xB5B2F0", VA = "0x180B5C8F0")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D0 token=0x600D4D0 RVA=0xB5C8F0");
        }

        [Token(Token = "0x600D4D1")]
        [Address(RVA = "0xB5CA30", Offset = "0xB5B430", VA = "0x180B5CA30")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D1 token=0x600D4D1 RVA=0xB5CA30");
        }
    }

    [Token(Token = "0x20020E6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x400BE7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ThrowWeap throwWeap;

        [Token(Token = "0x400BE7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<GrenadeHandsController, IGrenadeController> process;

        [Token(Token = "0x400BE7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D2 token=0x600D4D2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4D3")]
        [Address(RVA = "0xB5CAE0", Offset = "0xB5B4E0", VA = "0x180B5CAE0")]
        internal GrenadeHandsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D3 token=0x600D4D3 RVA=0xB5CAE0");
        }

        [Token(Token = "0x600D4D4")]
        [Address(RVA = "0xB5CB30", Offset = "0xB5B530", VA = "0x180B5CB30")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D4 token=0x600D4D4 RVA=0xB5CB30");
        }

        [Token(Token = "0x600D4D5")]
        [Address(RVA = "0xB5CC70", Offset = "0xB5B670", VA = "0x180B5CC70")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D5 token=0x600D4D5 RVA=0xB5CC70");
        }
    }

    [Token(Token = "0x20020E7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400BE7F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE80")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Meds meds;

        [Token(Token = "0x400BE81")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public OneAndList<EBodyPart> bodyParts;

        [Token(Token = "0x400BE82")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public int animationVariant;

        [Token(Token = "0x400BE83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Process<MedsController, IMedsController> process;

        [Token(Token = "0x400BE84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action confirmCallback;

        [Token(Token = "0x600D4D6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D6 token=0x600D4D6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4D7")]
        [Address(RVA = "0xB5CD20", Offset = "0xB5B720", VA = "0x180B5CD20")]
        internal MedsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D7 token=0x600D4D7 RVA=0xB5CD20");
        }

        [Token(Token = "0x600D4D8")]
        [Address(RVA = "0xB5CDB0", Offset = "0xB5B7B0", VA = "0x180B5CDB0")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D8 token=0x600D4D8 RVA=0xB5CDB0");
        }

        [Token(Token = "0x600D4D9")]
        [Address(RVA = "0xB5CF90", Offset = "0xB5B990", VA = "0x180B5CF90")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4D9 token=0x600D4D9 RVA=0xB5CF90");
        }
    }

    [Token(Token = "0x20020E8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass21_0
    {
        [Token(Token = "0x400BE85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public RecorderItem recorder;

        [Token(Token = "0x400BE87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RecorderHandler recorderHandler;

        [Token(Token = "0x400BE88")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Process<RecorderHandsController, IRecorderController> process;

        [Token(Token = "0x400BE89")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Action confirmCallback;

        [Token(Token = "0x600D4DA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass21_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DA token=0x600D4DA RVA=0x6C2000");
        }

        [Token(Token = "0x600D4DB")]
        [Address(RVA = "0xB5D040", Offset = "0xB5BA40", VA = "0x180B5D040")]
        internal RecorderHandsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DB token=0x600D4DB RVA=0xB5D040");
        }

        [Token(Token = "0x600D4DC")]
        [Address(RVA = "0xB5D080", Offset = "0xB5BA80", VA = "0x180B5D080")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DC token=0x600D4DC RVA=0xB5D080");
        }

        [Token(Token = "0x600D4DD")]
        [Address(RVA = "0xB5D1C0", Offset = "0xB5BBC0", VA = "0x180B5D1C0")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DD token=0x600D4DD RVA=0xB5D1C0");
        }
    }

    [Token(Token = "0x20020E9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x400BE8A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE8B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FoodDrink foodDrink;

        [Token(Token = "0x400BE8C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public OneAndList<EBodyPart> bodyParts;

        [Token(Token = "0x400BE8D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float amount;

        [Token(Token = "0x400BE8E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        public int animationVariant;

        [Token(Token = "0x400BE8F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Process<MedsController, IMedsController> process;

        [Token(Token = "0x400BE90")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Action confirmCallback;

        [Token(Token = "0x600D4DE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DE token=0x600D4DE RVA=0x6C2000");
        }

        [Token(Token = "0x600D4DF")]
        [Address(RVA = "0xB5D270", Offset = "0xB5BC70", VA = "0x180B5D270")]
        internal MedsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4DF token=0x600D4DF RVA=0xB5D270");
        }

        [Token(Token = "0x600D4E0")]
        [Address(RVA = "0xB5D310", Offset = "0xB5BD10", VA = "0x180B5D310")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E0 token=0x600D4E0 RVA=0xB5D310");
        }

        [Token(Token = "0x600D4E1")]
        [Address(RVA = "0xB5D4F0", Offset = "0xB5BEF0", VA = "0x180B5D4F0")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E1 token=0x600D4E1 RVA=0xB5D4F0");
        }
    }

    [Token(Token = "0x20020EA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x400BE91")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE92")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public KnifeComponent knife;

        [Token(Token = "0x400BE93")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<KnifeController, IKnifeController> process;

        [Token(Token = "0x400BE94")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4E2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E2 token=0x600D4E2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4E3")]
        [Address(RVA = "0xB5D5A0", Offset = "0xB5BFA0", VA = "0x180B5D5A0")]
        internal KnifeController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E3 token=0x600D4E3 RVA=0xB5D5A0");
        }

        [Token(Token = "0x600D4E4")]
        [Address(RVA = "0xB5D660", Offset = "0xB5C060", VA = "0x180B5D660")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E4 token=0x600D4E4 RVA=0xB5D660");
        }

        [Token(Token = "0x600D4E5")]
        [Address(RVA = "0xB5D7A0", Offset = "0xB5C1A0", VA = "0x180B5D7A0")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E5 token=0x600D4E5 RVA=0xB5D7A0");
        }
    }

    [Token(Token = "0x20020EB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0<T>
        where T : UsableItemController
    {
        [Token(Token = "0x400BE95")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE96")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x400BE97")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Process<T, IUsableItemController> process;

        [Token(Token = "0x400BE98")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action confirmCallback;

        [Token(Token = "0x600D4E6")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E6 token=0x600D4E6 RVA=unavailable");
        }

        [Token(Token = "0x600D4E7")]
        internal T _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E7 token=0x600D4E7 RVA=unavailable");
        }

        [Token(Token = "0x600D4E8")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E8 token=0x600D4E8 RVA=unavailable");
        }

        [Token(Token = "0x600D4E9")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4E9 token=0x600D4E9 RVA=unavailable");
        }
    }

    [Token(Token = "0x20020EC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [Token(Token = "0x400BE99")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE9A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ThrowWeap throwWeap;

        [Token(Token = "0x400BE9B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<QuickGrenadeThrowHandsController, IQuickGrenadeThrowController> process;

        [Token(Token = "0x400BE9C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4EA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4EA token=0x600D4EA RVA=0x6C2000");
        }

        [Token(Token = "0x600D4EB")]
        [Address(RVA = "0xB5D850", Offset = "0xB5C250", VA = "0x180B5D850")]
        internal QuickGrenadeThrowHandsController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4EB token=0x600D4EB RVA=0xB5D850");
        }

        [Token(Token = "0x600D4EC")]
        [Address(RVA = "0xB5D8A0", Offset = "0xB5C2A0", VA = "0x180B5D8A0")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4EC token=0x600D4EC RVA=0xB5D8A0");
        }

        [Token(Token = "0x600D4ED")]
        [Address(RVA = "0xB5D9E0", Offset = "0xB5C3E0", VA = "0x180B5D9E0")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4ED token=0x600D4ED RVA=0xB5D9E0");
        }
    }

    [Token(Token = "0x20020ED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass26_0
    {
        [Token(Token = "0x400BE9D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BE9E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public KnifeComponent knife;

        [Token(Token = "0x400BE9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<QuickKnifeKickController, IQuickKnifeKickController> process;

        [Token(Token = "0x400BEA0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4EE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass26_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4EE token=0x600D4EE RVA=0x6C2000");
        }

        [Token(Token = "0x600D4EF")]
        [Address(RVA = "0xB5DA90", Offset = "0xB5C490", VA = "0x180B5DA90")]
        internal QuickKnifeKickController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4EF token=0x600D4EF RVA=0xB5DA90");
        }

        [Token(Token = "0x600D4F0")]
        [Address(RVA = "0xB5DB50", Offset = "0xB5C550", VA = "0x180B5DB50")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F0 token=0x600D4F0 RVA=0xB5DB50");
        }

        [Token(Token = "0x600D4F1")]
        [Address(RVA = "0xB5DC90", Offset = "0xB5C690", VA = "0x180B5DC90")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F1 token=0x600D4F1 RVA=0xB5DC90");
        }
    }

    [Token(Token = "0x20020EE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x400BEA1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BEA2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Item item;

        [Token(Token = "0x400BEA3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Process<QuickUseItemController, IQuickUseItem> process;

        [Token(Token = "0x400BEA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action confirmCallback;

        [Token(Token = "0x600D4F2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F2 token=0x600D4F2 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4F3")]
        [Address(RVA = "0xB5DD40", Offset = "0xB5C740", VA = "0x180B5DD40")]
        internal QuickUseItemController _003CProceed_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F3 token=0x600D4F3 RVA=0xB5DD40");
        }

        [Token(Token = "0x600D4F4")]
        [Address(RVA = "0xB5DD90", Offset = "0xB5C790", VA = "0x180B5DD90")]
        internal void _003CProceed_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F4 token=0x600D4F4 RVA=0xB5DD90");
        }

        [Token(Token = "0x600D4F5")]
        [Address(RVA = "0xB5DED0", Offset = "0xB5C8D0", VA = "0x180B5DED0")]
        internal void _003CProceed_003Eb__2(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F5 token=0x600D4F5 RVA=0xB5DED0");
        }
    }

    [Token(Token = "0x20020EF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass29_0
    {
        [Token(Token = "0x400BEA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public uint id;

        [Token(Token = "0x400BEA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action<bool> confirmAction;

        [Token(Token = "0x600D4F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass29_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F6 token=0x600D4F6 RVA=0x6C2000");
        }

        [Token(Token = "0x600D4F7")]
        [Address(RVA = "0xB5DF80", Offset = "0xB5C980", VA = "0x180B5DF80")]
        internal void _003CSetConfirmCallback_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F7 token=0x600D4F7 RVA=0xB5DF80");
        }
    }

    [Token(Token = "0x20020F0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0<TClientPlayer>
        where TClientPlayer : ClientPlayer
    {
        [Token(Token = "0x400BEA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TClientPlayer player;

        [Token(Token = "0x600D4F8")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F8 token=0x600D4F8 RVA=unavailable");
        }

        [Token(Token = "0x600D4F9")]
        internal void _003CCreate_003Eb__2(BaseReconnectEvent reconnectEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4F9 token=0x600D4F9 RVA=unavailable");
        }

        [Token(Token = "0x600D4FA")]
        internal void _003CCreate_003Eb__3(SendEndCutsceneOnServerEvent tpEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FA token=0x600D4FA RVA=unavailable");
        }

        [Token(Token = "0x600D4FB")]
        internal void _003CCreate_003Eb__5(CutsceneForMyPlayerStartedEvent tpEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FB token=0x600D4FB RVA=unavailable");
        }

        [Token(Token = "0x600D4FC")]
        internal void _003CCreate_003Eb__4(SyncClientEventState createPlayerEvent)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FC token=0x600D4FC RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F1")]
    [CompilerGenerated]
    private struct _003CCompleteDeserializeInitialData_003Ed__167 : IAsyncStateMachine
    {
        [Token(Token = "0x400BEA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BEA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BEAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public byte[] profileZip;

        [Token(Token = "0x400BEAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkReader reader;

        [Token(Token = "0x400BEAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool isAlive;

        [Token(Token = "0x400BEAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BEAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Callback callback;

        [Token(Token = "0x400BEAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass167_0 _003C_003E8__1;

        [Token(Token = "0x400BEB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Quaternion rotation;

        [Token(Token = "0x400BEB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public bool isInPronePose;

        [Token(Token = "0x400BEB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        public float poseLevel;

        [Token(Token = "0x400BEB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public EVoipState voipState;

        [Token(Token = "0x400BEB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x69")]
        public bool isInBufferZone;

        [Token(Token = "0x400BEB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
        public int bufferZoneUsageTimeLeft;

        [Token(Token = "0x400BEB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public bool leftStance;

        [Token(Token = "0x400BEB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private byte[] _003ChealthState_003E5__2;

        [Token(Token = "0x400BEB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        private string _003CitemId_003E5__3;

        [Token(Token = "0x400BEB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private EHandsControllerType _003Ctype_003E5__4;

        [Token(Token = "0x400BEBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
        private bool _003CisInSpawnOperation_003E5__5;

        [Token(Token = "0x400BEBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8D")]
        private bool _003CisStationaryWeapon_003E5__6;

        [Token(Token = "0x400BEBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        private Vector2 _003CstationaryRotation_003E5__7;

        [Token(Token = "0x400BEBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        private Quaternion _003CplayerStationaryRot_003E5__8;

        [Token(Token = "0x400BEBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        private int _003CanimationVariant_003E5__9;

        [Token(Token = "0x400BEBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        private MongoID _003CfirstId_003E5__10;

        [Token(Token = "0x400BEC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        private ushort _003CfirstOperationId_003E5__11;

        [Token(Token = "0x400BEC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCA")]
        private bool _003CisInBtr_003E5__12;

        [Token(Token = "0x400BEC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        private InteractWithBtrPacket _003CbtrPacket_003E5__13;

        [Token(Token = "0x400BEC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private List<(string pointId, int occupant)> _003CraidDialogEntryReconnectState_003E5__14;

        [Token(Token = "0x400BEC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        private Dictionary<MongoID, int> _003CglobalSaveStates_003E5__15;

        [Token(Token = "0x400BEC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D4FD")]
        [Address(RVA = "0xB5E0F0", Offset = "0xB5CAF0", VA = "0x180B5E0F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FD token=0x600D4FD RVA=0xB5E0F0");
        }

        [Token(Token = "0x600D4FE")]
        [Address(RVA = "0xB5F990", Offset = "0xB5E390", VA = "0x180B5F990", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FE token=0x600D4FE RVA=0xB5F990");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F2")]
    [CompilerGenerated]
    private struct _003CContinueChunkedProfileSpawn_003Ed__166 : IAsyncStateMachine
    {
        [Token(Token = "0x400BEC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BEC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BEC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BEC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ChunkedProfileSpawnParameters parameters;

        [Token(Token = "0x400BECA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public byte[] compressedProfile;

        [Token(Token = "0x400BECB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D4FF")]
        [Address(RVA = "0xB5F9F0", Offset = "0xB5E3F0", VA = "0x180B5F9F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D4FF token=0x600D4FF RVA=0xB5F9F0");
        }

        [Token(Token = "0x600D500")]
        [Address(RVA = "0xB5FED0", Offset = "0xB5E8D0", VA = "0x180B5FED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D500 token=0x600D500 RVA=0xB5FED0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F3")]
    [CompilerGenerated]
    private struct _003CDeserializeInitialData_003Ed__165 : IAsyncStateMachine
    {
        [Token(Token = "0x400BECC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BECD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BECE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkReader reader;

        [Token(Token = "0x400BECF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BED0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Callback callback;

        [Token(Token = "0x400BED1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public bool isAlive;

        [Token(Token = "0x400BED2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public Quaternion rotation;

        [Token(Token = "0x400BED3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        public bool isInPronePose;

        [Token(Token = "0x400BED4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float poseLevel;

        [Token(Token = "0x400BED5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
        public EVoipState voipState;

        [Token(Token = "0x400BED6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x55")]
        public bool isInBufferZone;

        [Token(Token = "0x400BED7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public int bufferZoneUsageTimeLeft;

        [Token(Token = "0x400BED8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        public bool leftStance;

        [Token(Token = "0x400BED9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D501")]
        [Address(RVA = "0xB5FF30", Offset = "0xB5E930", VA = "0x180B5FF30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D501 token=0x600D501 RVA=0xB5FF30");
        }

        [Token(Token = "0x600D502")]
        [Address(RVA = "0xB604B0", Offset = "0xB5EEB0", VA = "0x180B604B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D502 token=0x600D502 RVA=0xB604B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F4")]
    [CompilerGenerated]
    private struct _003COnDeserializeInitialState_003Ed__168 : IAsyncStateMachine
    {
        [Token(Token = "0x400BEDA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BEDB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BEDC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BEDD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x400BEDE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public MongoID firstId;

        [Token(Token = "0x400BEDF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ushort firstOperationId;

        [Token(Token = "0x400BEE0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public Dictionary<MongoID, int> globalSaveStates;

        [Token(Token = "0x400BEE1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public byte[] healthState;

        [Token(Token = "0x400BEE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public Quaternion rotation;

        [Token(Token = "0x400BEE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public EVoipState voipState;

        [Token(Token = "0x400BEE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x71")]
        public bool leftStance;

        [Token(Token = "0x400BEE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public List<(string pointId, int occupant)> raidDialogReconnectState;

        [Token(Token = "0x400BEE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public bool isAlive;

        [Token(Token = "0x400BEE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
        public EHandsControllerType type;

        [Token(Token = "0x400BEE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public string itemId;

        [Token(Token = "0x400BEE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public bool isStationaryWeapon;

        [Token(Token = "0x400BEEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
        public int animationVariant;

        [Token(Token = "0x400BEEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public Callback callback;

        [Token(Token = "0x400BEEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public Vector2 stationaryRotation;

        [Token(Token = "0x400BEED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public Quaternion playerStationaryRotation;

        [Token(Token = "0x400BEEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public bool isInSpawnOperation;

        [Token(Token = "0x400BEEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
        public float poseLevel;

        [Token(Token = "0x400BEF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public bool isInPronePose;

        [Token(Token = "0x400BEF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC1")]
        public bool isInBufferZone;

        [Token(Token = "0x400BEF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
        public int bufferZoneUsageTimeLeft;

        [Token(Token = "0x400BEF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
        public bool isInBtr;

        [Token(Token = "0x400BEF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
        public InteractWithBtrPacket btrPacket;

        [Token(Token = "0x400BEF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
        private ClientPlayerInventoryController _003CinventoryController_003E5__2;

        [Token(Token = "0x400BEF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
        private ClientNetworkQuestLocationObjectsController _003CquestLocationObjectsController_003E5__3;

        [Token(Token = "0x400BEF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BEF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
        private TaskAwaiter<ClientEmptyHandsController> _003C_003Eu__2;

        [Token(Token = "0x400BEF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
        private TaskAwaiter<ClientFirearmController> _003C_003Eu__3;

        [Token(Token = "0x400BEFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
        private TaskAwaiter<ClientMedsController> _003C_003Eu__4;

        [Token(Token = "0x400BEFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
        private TaskAwaiter<ClientGrenadeHandsController> _003C_003Eu__5;

        [Token(Token = "0x400BEFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
        private TaskAwaiter<ClientKnifeController> _003C_003Eu__6;

        [Token(Token = "0x400BEFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
        private Item _003Citem_003E5__4;

        [Token(Token = "0x400BEFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
        private TaskAwaiter<ClientPortableRangeFinderController> _003C_003Eu__7;

        [Token(Token = "0x400BEFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
        private TaskAwaiter<ClientRadioTransmitterController> _003C_003Eu__8;

        [Token(Token = "0x400BF00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
        private TaskAwaiter<ClientQuickGrenadeThrowHandsController> _003C_003Eu__9;

        [Token(Token = "0x400BF01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
        private TaskAwaiter<ClientQuickKnifeKickController> _003C_003Eu__10;

        [Token(Token = "0x400BF02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
        private TaskAwaiter<ClientRecorderHandsController> _003C_003Eu__11;

        [Token(Token = "0x600D503")]
        [Address(RVA = "0xB60510", Offset = "0xB5EF10", VA = "0x180B60510", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D503 token=0x600D503 RVA=0xB60510");
        }

        [Token(Token = "0x600D504")]
        [Address(RVA = "0xB63930", Offset = "0xB62330", VA = "0x180B63930", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D504 token=0x600D504 RVA=0xB63930");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F5")]
    [CompilerGenerated]
    private struct _003COnGameSessionEnd_003Ed__241 : IAsyncStateMachine
    {
        [Token(Token = "0x400BF03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BF04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BF05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BF06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ExitStatus exitStatus;

        [Token(Token = "0x400BF07")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float pastTime;

        [Token(Token = "0x400BF08")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public string locationId;

        [Token(Token = "0x400BF09")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string exitName;

        [Token(Token = "0x400BF0A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D505")]
        [Address(RVA = "0xB63990", Offset = "0xB62390", VA = "0x180B63990", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D505 token=0x600D505 RVA=0xB63990");
        }

        [Token(Token = "0x600D506")]
        [Address(RVA = "0xB64090", Offset = "0xB62A90", VA = "0x180B64090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D506 token=0x600D506 RVA=0xB64090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20020F6")]
    [CompilerGenerated]
    private struct _003CProcessReconnectInBtr_003Ed__247 : IAsyncStateMachine
    {
        [Token(Token = "0x400BF0B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BF0C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BF0D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task onCurrentHandsControllerSpawned;

        [Token(Token = "0x400BF0E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public InteractWithBtrPacket interactionBtrPacket;

        [Token(Token = "0x400BF0F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientPlayer _003C_003E4__this;

        [Token(Token = "0x400BF10")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400BF11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x600D507")]
        [Address(RVA = "0xB640F0", Offset = "0xB62AF0", VA = "0x180B640F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D507 token=0x600D507 RVA=0xB640F0");
        }

        [Token(Token = "0x600D508")]
        [Address(RVA = "0xB64580", Offset = "0xB62F80", VA = "0x180B64580", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D508 token=0x600D508 RVA=0xB64580");
        }
    }

    [Token(Token = "0x400BDDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCC8")]
    protected HandsChangePacket _handsChangePacket;

    [Token(Token = "0x400BDDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xCF0")]
    private InteractWithDoorPacket _interactWithDoorPacket;

    [Token(Token = "0x400BDDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD10")]
    private InteractWithBtrPacket _interactWithBtrPacket;

    [Token(Token = "0x400BDDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD1C")]
    private InteractWithTripwirePacket _interactWithTripwirePacket;

    [Token(Token = "0x400BDDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD28")]
    private InteractWithTransitPacket _interactWithTransitPacket;

    [Token(Token = "0x400BDE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD40")]
    private InteractWithEventObjectPacket _interactWithEventObjectPacket;

    [Token(Token = "0x400BDE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD50")]
    protected LootInteractionPacket _lootInteractionPacket;

    [Token(Token = "0x400BDE2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD68")]
    private StationaryWeaponPacket _stationaryWeaponPacket;

    [Token(Token = "0x400BDE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD80")]
    private PlantItemPacket _plantItemPacket;

    [Token(Token = "0x400BDE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD98")]
    private Client2ServerPacket _client2ServerPacket;

    [Token(Token = "0x400BDE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13B8")]
    private Client2ServerPacket _previousClient2ServerPacket;

    [Token(Token = "0x400BDE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19D8")]
    private bool _hasPreviousClient2ServerPacket;

    [Token(Token = "0x400BDE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19D9")]
    private bool _requireExtraPrecisionMovement;

    [Token(Token = "0x400BDE8")]
    private const int TalkRestrictionDepth = 20;

    [Token(Token = "0x400BDE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly TimeSpan TalkDetectionTime;

    [Token(Token = "0x400BDEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19E0")]
    [CompilerGenerated]
    private DateTime TalkDateTime__BackingField;

    [Token(Token = "0x400BDEB")]
    private const float FULL_POSITION_SYNC_INTERVAL = 2.17f;

    [Token(Token = "0x400BDEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19E8")]
    private readonly Dictionary<uint, Action<OperationState>> _operationCallbacks;

    [Token(Token = "0x400BDED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19F0")]
    private readonly HashSet<uint> _blockHandsOperations;

    [Token(Token = "0x400BDEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x19F8")]
    private ushort? _lastStationaryWeaponOperationId;

    [Token(Token = "0x400BDEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A00")]
    private long _criticalPacketsSent;

    [Token(Token = "0x400BDF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A08")]
    private long _criticalPacketsProcessedByServer;

    [Token(Token = "0x400BDF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A10")]
    private QueueSum _unprocessedCriticalPacketsTimeQueue;

    [Token(Token = "0x400BDF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static Queue<Tuple<ushort, DateTime>> _rttQueue;

    [Token(Token = "0x400BDF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A18")]
    private float _lastRTT;

    [Token(Token = "0x400BDF4")]
    private const float RTT_DELAY = 0.3f;

    [Token(Token = "0x400BDF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A1C")]
    [CompilerGenerated]
    private bool IsInitialized__BackingField;

    [Token(Token = "0x400BDF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A20")]
    private ClientPlayerInventoryController _clientInventoryController;

    [Token(Token = "0x400BDF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A28")]
    private ClientPlayerHealthController _clientHealthController;

    [Token(Token = "0x400BDF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A30")]
    private float _clientTime;

    [Token(Token = "0x400BDF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A38")]
    private IClientPlayerDataSender _dataSender;

    [Token(Token = "0x400BDFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A40")]
    private readonly Dictionary<uint, Callback> _networkCallbacks;

    [Token(Token = "0x400BDFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A48")]
    private uint _nextNetCallbackId;

    [Token(Token = "0x400BDFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A4C")]
    public int ScavExfilMask;

    [Token(Token = "0x400BDFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A50")]
    [CompilerGenerated]
    private int SyncedSessionExp__BackingField;

    [Token(Token = "0x400BDFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A58")]
    private VoipSettings _voipSettings;

    [Token(Token = "0x400BDFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A60")]
    private PlayerVoipController _voipController;

    [Token(Token = "0x400BE00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A68")]
    private INetworkGame _game;

    [Token(Token = "0x400BE01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A70")]
    private ClientGameWorld _clientGameWorld;

    [Token(Token = "0x400BE02")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A78")]
    private Action _unsubscribeFromGlobalEvents;

    [Token(Token = "0x400BE03")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A80")]
    private Action _unsubscribeFromClientSpawn;

    [Token(Token = "0x400BE04")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A88")]
    private Action _unsubscribeFromReconnectEvent;

    [Token(Token = "0x400BE05")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A90")]
    private bool _isInCutscene;

    [Token(Token = "0x400BE06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A91")]
    private bool _sendEndCutsceneOnServer;

    [Token(Token = "0x400BE07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A98")]
    private EndedCutsceneInfoForServer _cutsceneEndInfo;

    [Token(Token = "0x400BE08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AA8")]
    private ERaidMode _raidMode;

    [Token(Token = "0x400BE09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AAC")]
    private VaultingPacket _vaultingPacket;

    [Token(Token = "0x400BE0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AD4")]
    private InteractionPacket _interactionPacket;

    [Token(Token = "0x400BE0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AD7")]
    private InventoryInteractionPacket _inventoryInteractionPacket;

    [Token(Token = "0x400BE0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1ADC")]
    private MountingPacket _mountingPacket;

    [Token(Token = "0x400BE0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AF8")]
    private bool _deferredMountingEnter;

    [Token(Token = "0x400BE0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1AF9")]
    private bool _mountEnterSent;

    [Token(Token = "0x400BE0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B00")]
    private LeftHandPacket _leftHandPacket;

    [Token(Token = "0x400BE10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B18")]
    private ClientPlayerMovementContext _clientPlayerMovementContext;

    [Token(Token = "0x400BE11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B20")]
    public bool TranslateNetCommands;

    [Token(Token = "0x400BE12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B28")]
    private TaskCompletionSource<bool> _raidDialogEntryClaimTcs;

    [Token(Token = "0x400BE13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B30")]
    private Vector3 _debugLastPositionSent;

    [Token(Token = "0x400BE14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B40")]
    private MovementInfoPacket infoPacketOnStartCutscene;

    [Token(Token = "0x400BE15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CB8")]
    [CompilerGenerated]
    private bool IsBot__BackingField;

    [Token(Token = "0x400BE16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CC0")]
    public DeferredNetworkMessage DeferredNetworkMessage;

    [Token(Token = "0x400BE17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CC8")]
    private IBitReaderStream _reader;

    [Token(Token = "0x400BE18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CD0")]
    private readonly Queue<EFT.InventoryLogic.Operations.AbstractOperation> _operationQueue;

    [Token(Token = "0x400BE19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CD8")]
    [CompilerGenerated]
    private Action<bool> m_SetActiveLighthouseTraderZoneDebug;

    [Token(Token = "0x400BE1A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CE0")]
    [CompilerGenerated]
    private Action<LighthouseTraderZoneData> m_OnSyncLighthouseTraderZoneData;

    [Token(Token = "0x400BE1B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CE8")]
    private readonly LoopedQueue<ClientShot> ClientShots;

    [Token(Token = "0x400BE1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CF0")]
    private IClientSession _session;

    [Token(Token = "0x400BE1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CF8")]
    private bool _syncPositionPacketApplied;

    [Token(Token = "0x400BE1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CF9")]
    private bool _needFullSyncPosition;

    [Token(Token = "0x400BE1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CFC")]
    private float _lastTimeFullSyncPosition;

    [Token(Token = "0x17001E6B")]
    private bool IsTalked
    {
        [Token(Token = "0x600D388")]
        [Address(RVA = "0xB42FA0", Offset = "0xB419A0", VA = "0x180B42FA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D388 token=0x600D388 RVA=0xB42FA0"); }
    }

    [Token(Token = "0x17001E6C")]
    public DateTime TalkDateTime
    {
        [Token(Token = "0x600D389")]
        [Address(RVA = "0xB430A0", Offset = "0xB41AA0", VA = "0x180B430A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D389 token=0x600D389 RVA=0xB430A0"); }
        [Token(Token = "0x600D38A")]
        [Address(RVA = "0xB430B0", Offset = "0xB41AB0", VA = "0x180B430B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38A token=0x600D38A RVA=0xB430B0"); }
    }

    [Token(Token = "0x17001E6D")]
    public long UnprocessedCriticalPackets
    {
        [Token(Token = "0x600D38E")]
        [Address(RVA = "0xB433D0", Offset = "0xB41DD0", VA = "0x180B433D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38E token=0x600D38E RVA=0xB433D0"); }
    }

    [Token(Token = "0x17001E6E")]
    private float UnprocessedCriticalPacketsTime
    {
        [Token(Token = "0x600D38F")]
        [Address(RVA = "0xB433E0", Offset = "0xB41DE0", VA = "0x180B433E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38F token=0x600D38F RVA=0xB433E0"); }
    }

    [Token(Token = "0x17001E6F")]
    public int UnprocessedCriticalPacketsTimeMs
    {
        [Token(Token = "0x600D390")]
        [Address(RVA = "0xB43400", Offset = "0xB41E00", VA = "0x180B43400")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D390 token=0x600D390 RVA=0xB43400"); }
    }

    [Token(Token = "0x17001E70")]
    public static bool RTTEnabled
    {
        [Token(Token = "0x600D391")]
        [Address(RVA = "0xB43430", Offset = "0xB41E30", VA = "0x180B43430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D391 token=0x600D391 RVA=0xB43430"); }
        [Token(Token = "0x600D392")]
        [Address(RVA = "0xB43490", Offset = "0xB41E90", VA = "0x180B43490")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D392 token=0x600D392 RVA=0xB43490"); }
    }

    [Token(Token = "0x17001E71")]
    public bool IsInitialized
    {
        [Token(Token = "0x600D393")]
        [Address(RVA = "0xB43650", Offset = "0xB42050", VA = "0x180B43650")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D393 nativeRVA=0xB43650.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsInitialized__BackingField;
        }
        [Token(Token = "0x600D394")]
        [Address(RVA = "0xB43660", Offset = "0xB42060", VA = "0x180B43660")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D394 nativeRVA=0xB43660.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsInitialized__BackingField = value;
        }
    }

    [Token(Token = "0x17001E72")]
    internal override PlayerInventoryController InventoryController
    {
        [Token(Token = "0x600D395")]
        [Address(RVA = "0xB43670", Offset = "0xB42070", VA = "0x180B43670", Slot = "246")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D395 token=0x600D395 RVA=0xB43670"); }
    }

    [Token(Token = "0x17001E73")]
    public int SyncedSessionExp
    {
        [Token(Token = "0x600D397")]
        [Address(RVA = "0xB43690", Offset = "0xB42090", VA = "0x180B43690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D397 nativeRVA=0xB43690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SyncedSessionExp__BackingField;
        }
        [Token(Token = "0x600D398")]
        [Address(RVA = "0xB436A0", Offset = "0xB420A0", VA = "0x180B436A0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D398 nativeRVA=0xB436A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.SyncedSessionExp__BackingField = value;
        }
    }

    [Token(Token = "0x17001E74")]
    public override bool IsVisible
    {
        [Token(Token = "0x600D39A")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "184")]
        get
        {
            // Reimplemented token=0x0600D39A nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
        [Token(Token = "0x600D39B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "185")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D39B token=0x600D39B RVA=0x6C2000"); }
    }

    [Token(Token = "0x17001E75")]
    public bool IsWaitingForNetworkCallback
    {
        [Token(Token = "0x600D39E")]
        [Address(RVA = "0xB43AA0", Offset = "0xB424A0", VA = "0x180B43AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D39E token=0x600D39E RVA=0xB43AA0"); }
    }

    [Token(Token = "0x17001E76")]
    public override AbstractHandsController HandsController
    {
        [Token(Token = "0x600D3C5")]
        [Address(RVA = "0x82CEF0", Offset = "0x82B8F0", VA = "0x18082CEF0", Slot = "164")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C5 token=0x600D3C5 RVA=0x82CEF0"); }
        [Token(Token = "0x600D3C6")]
        [Address(RVA = "0xB48490", Offset = "0xB46E90", VA = "0x180B48490", Slot = "165")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C6 token=0x600D3C6 RVA=0xB48490"); }
    }

    [Token(Token = "0x17001E77")]
    public bool IsBot
    {
        [Token(Token = "0x600D3CC")]
        [Address(RVA = "0xB48B70", Offset = "0xB47570", VA = "0x180B48B70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D3CC nativeRVA=0xB48B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsBot__BackingField;
        }
        [Token(Token = "0x600D3CD")]
        [Address(RVA = "0xB48B80", Offset = "0xB47580", VA = "0x180B48B80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600D3CD nativeRVA=0xB48B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsBot__BackingField = value;
        }
    }

    [Token(Token = "0x17001E78")]
    public override bool OnHisWayToOperateStationaryWeapon
    {
        [Token(Token = "0x600D3E5")]
        [Address(RVA = "0xB4E410", Offset = "0xB4CE10", VA = "0x180B4E410", Slot = "86")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E5 token=0x600D3E5 RVA=0xB4E410"); }
    }

    [Token(Token = "0x17001E79")]
    public override Vector3 LocalShotDirection
    {
        [Token(Token = "0x600D401")]
        [Address(RVA = "0xB501D0", Offset = "0xB4EBD0", VA = "0x180B501D0", Slot = "146")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D401 token=0x600D401 RVA=0xB501D0"); }
    }

    [Token(Token = "0x17001E7A")]
    protected override float Distance
    {
        [Token(Token = "0x600D419")]
        [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "104")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D419 token=0x600D419 RVA=0x7D5FC0"); }
    }

    [Token(Token = "0x14000268")]
    public event Action<bool> SetActiveLighthouseTraderZoneDebug
    {
        [Token(Token = "0x600D3F1")]
        [Address(RVA = "0xB4EE20", Offset = "0xB4D820", VA = "0x180B4EE20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F1 token=0x600D3F1 RVA=0xB4EE20"); }
        [Token(Token = "0x600D3F2")]
        [Address(RVA = "0xB4EF40", Offset = "0xB4D940", VA = "0x180B4EF40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F2 token=0x600D3F2 RVA=0xB4EF40"); }
    }

    [Token(Token = "0x14000269")]
    public event Action<LighthouseTraderZoneData> OnSyncLighthouseTraderZoneData
    {
        [Token(Token = "0x600D3F4")]
        [Address(RVA = "0xB4F080", Offset = "0xB4DA80", VA = "0x180B4F080")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F4 token=0x600D3F4 RVA=0xB4F080"); }
        [Token(Token = "0x600D3F5")]
        [Address(RVA = "0xB4F1A0", Offset = "0xB4DBA0", VA = "0x180B4F1A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F5 token=0x600D3F5 RVA=0xB4F1A0"); }
    }

    [Token(Token = "0x1400026A")]
    public event DataSender.DataSentDelegate OnPacketSent
    {
        [Token(Token = "0x600D409")]
        [Address(RVA = "0xB50AA0", Offset = "0xB4F4A0", VA = "0x180B50AA0")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D409 token=0x600D409 RVA=0xB50AA0"); }
        [Token(Token = "0x600D40A")]
        [Address(RVA = "0xB50B00", Offset = "0xB4F500", VA = "0x180B50B00")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40A token=0x600D40A RVA=0xB50B00"); }
    }

    [Token(Token = "0x600D379")]
    [Address(RVA = "0xB40520", Offset = "0xB3EF20", VA = "0x180B40520", Slot = "123")]
    public override void Interact(IItemOwner loot, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D379 token=0x600D379 RVA=0xB40520");
    }

    [Token(Token = "0x600D37A")]
    [Address(RVA = "0xB407F0", Offset = "0xB3F1F0", VA = "0x180B407F0", Slot = "122")]
    protected override void DropCurrentController(Action callback, bool fastDrop, [Optional] Item nextControllerItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37A token=0x600D37A RVA=0xB407F0");
    }

    [Token(Token = "0x600D37B")]
    [Address(RVA = "0xB408E0", Offset = "0xB3F2E0", VA = "0x180B408E0", Slot = "124")]
    protected override void Proceed(bool withNetwork, Callback<IEmptyHandsController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37B token=0x600D37B RVA=0xB408E0");
    }

    [Token(Token = "0x600D37C")]
    [Address(RVA = "0xB40BE0", Offset = "0xB3F5E0", VA = "0x180B40BE0", Slot = "125")]
    protected override void Proceed(Weapon weapon, Callback<IFirearmHandsController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37C token=0x600D37C RVA=0xB40BE0");
    }

    [Token(Token = "0x600D37D")]
    [Address(RVA = "0xB40FC0", Offset = "0xB3F9C0", VA = "0x180B40FC0", Slot = "126")]
    protected override void Proceed(ThrowWeap throwWeap, Callback<IGrenadeController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37D token=0x600D37D RVA=0xB40FC0");
    }

    [Token(Token = "0x600D37E")]
    [Address(RVA = "0xB41340", Offset = "0xB3FD40", VA = "0x180B41340", Slot = "127")]
    protected override void Proceed(
        Meds meds,
        OneAndList<EBodyPart> bodyParts,
        Callback<IMedsController> callback,
        int animationVariant,
        bool scheduled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37E token=0x600D37E RVA=0xB41340");
    }

    [Token(Token = "0x600D37F")]
    [Address(RVA = "0xB416E0", Offset = "0xB400E0", VA = "0x180B416E0", Slot = "129")]
    protected override void Proceed(RecorderItem recorder, Callback<IRecorderController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D37F token=0x600D37F RVA=0xB416E0");
    }

    [Token(Token = "0x600D380")]
    [Address(RVA = "0xB41AF0", Offset = "0xB404F0", VA = "0x180B41AF0", Slot = "128")]
    protected override void Proceed(
        FoodDrink foodDrink,
        float amount,
        Callback<IMedsController> callback,
        int animationVariant,
        bool scheduled = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D380 token=0x600D380 RVA=0xB41AF0");
    }

    [Token(Token = "0x600D381")]
    [Address(RVA = "0xB41EA0", Offset = "0xB408A0", VA = "0x180B41EA0", Slot = "130")]
    protected override void Proceed(KnifeComponent knife, Callback<IKnifeController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D381 token=0x600D381 RVA=0xB41EA0");
    }

    [Token(Token = "0x600D382")]
    internal override void Proceed<T>(Item item, Callback<IUsableItemController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D382 token=0x600D382 RVA=unavailable");
    }

    [Token(Token = "0x600D383")]
    [Address(RVA = "0xB42240", Offset = "0xB40C40", VA = "0x180B42240", Slot = "133")]
    protected override void Proceed(ThrowWeap throwWeap, Callback<IQuickGrenadeThrowController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D383 token=0x600D383 RVA=0xB42240");
    }

    [Token(Token = "0x600D384")]
    [Address(RVA = "0xB425C0", Offset = "0xB40FC0", VA = "0x180B425C0", Slot = "134")]
    protected override void Proceed(KnifeComponent knife, Callback<IQuickKnifeKickController> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D384 token=0x600D384 RVA=0xB425C0");
    }

    [Token(Token = "0x600D385")]
    [Address(RVA = "0xB42960", Offset = "0xB41360", VA = "0x180B42960", Slot = "132")]
    protected override void Proceed(Item item, Callback<IQuickUseItem> callback, bool scheduled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D385 token=0x600D385 RVA=0xB42960");
    }

    [Token(Token = "0x600D386")]
    [Address(RVA = "0xB42CF0", Offset = "0xB416F0", VA = "0x180B42CF0")]
    private static void TryBegin(IResult result, Action confirmAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D386 token=0x600D386 RVA=0xB42CF0");
    }

    [Token(Token = "0x600D387")]
    [Address(RVA = "0xB42D70", Offset = "0xB41770", VA = "0x180B42D70")]
    private uint SetConfirmCallback(Action<bool> confirmAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D387 token=0x600D387 RVA=0xB42D70");
    }

    [Token(Token = "0x600D38B")]
    [Address(RVA = "0xB430C0", Offset = "0xB41AC0", VA = "0x180B430C0", Slot = "118")]
    protected override void InitVoip(EVoipState voipState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38B token=0x600D38B RVA=0xB430C0");
    }

    [Token(Token = "0x600D38C")]
    [Address(RVA = "0xB433A0", Offset = "0xB41DA0", VA = "0x180B433A0")]
    public void VoipAbuseNotification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38C token=0x600D38C RVA=0xB433A0");
    }

    [Token(Token = "0x600D38D")]
    internal static TClientPlayer Create<TClientPlayer>(
        ClientGameWorld gameWorld,
        INetworkGame game,
        int playerId,
        Vector3 position,
        IFrameIndexer frameIndexer,
        SendDelegate sendDelegate,
        int sendRateFramesLimit,
        EUpdateQueue updateQueue,
        EUpdateMode armsUpdateMode,
        EUpdateMode bodyUpdateMode,
        CharacterControllerSpawner.Mode characterControllerMode,
        IClientSession session,
        VoipSettings voipSettings,
        ERaidMode raidMode
    )
        where TClientPlayer : ClientPlayer
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D38D token=0x600D38D RVA=unavailable");
    }

    [Token(Token = "0x600D396")]
    [Address(RVA = "0xB43680", Offset = "0xB42080", VA = "0x180B43680")]
    public IClientPlayerDataSender GetDataSender()
    {
        // Reimplemented token=0x0600D396 nativeRVA=0xB43680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._dataSender;
    }

    [Token(Token = "0x600D399")]
    [Address(RVA = "0xB43690", Offset = "0xB42090", VA = "0x180B43690", Slot = "207")]
    public override int GetSessionExperienceForExitPrediction()
    {
        // Reimplemented token=0x0600D399 nativeRVA=0xB43690.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.SyncedSessionExp__BackingField;
    }

    [Token(Token = "0x600D39C")]
    [Address(RVA = "0xB436B0", Offset = "0xB420B0", VA = "0x180B436B0", Slot = "174")]
    protected override void ComplexLateUpdate(EUpdateQueue queue, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D39C token=0x600D39C RVA=0xB436B0");
    }

    [Token(Token = "0x600D39D")]
    [Address(RVA = "0xB43890", Offset = "0xB42290", VA = "0x180B43890", Slot = "198")]
    public override void ApplyDamageInfo(DamageInfo damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, float absorbed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D39D token=0x600D39D RVA=0xB43890");
    }

    [Token(Token = "0x600D39F")]
    [Address(RVA = "0xB43B20", Offset = "0xB42520", VA = "0x180B43B20")]
    private uint NextCallbackId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D39F token=0x600D39F RVA=0xB43B20");
    }

    [Token(Token = "0x600D3A0")]
    [Address(RVA = "0xB43BB0", Offset = "0xB425B0", VA = "0x180B43BB0", Slot = "170")]
    public override void FixedUpdateTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A0 token=0x600D3A0 RVA=0xB43BB0");
    }

    [Token(Token = "0x600D3A1")]
    [Address(RVA = "0xB43C40", Offset = "0xB42640", VA = "0x180B43C40", Slot = "66")]
    protected override void CreateMovementContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A1 token=0x600D3A1 RVA=0xB43C40");
    }

    [Token(Token = "0x600D3A2")]
    [Address(RVA = "0xB43F30", Offset = "0xB42930", VA = "0x180B43F30", Slot = "210")]
    public override void KillMe(EBodyPartColliderType colliderType, float damage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A2 token=0x600D3A2 RVA=0xB43F30");
    }

    [Token(Token = "0x600D3A3")]
    [Address(RVA = "0xB43FC0", Offset = "0xB429C0", VA = "0x180B43FC0", Slot = "211")]
    public override void DevelopResetDiscardLimits()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A3 token=0x600D3A3 RVA=0xB43FC0");
    }

    [Token(Token = "0x600D3A4")]
    [Address(RVA = "0xB440B0", Offset = "0xB42AB0", VA = "0x180B440B0", Slot = "212")]
    public override void DevelopSetEncodedRadioTransmitter(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A4 token=0x600D3A4 RVA=0xB440B0");
    }

    [Token(Token = "0x600D3A5")]
    [Address(RVA = "0xB44110", Offset = "0xB42B10", VA = "0x180B44110", Slot = "214")]
    public override void GetRadioTransmitterStatusFromServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A5 token=0x600D3A5 RVA=0xB44110");
    }

    [Token(Token = "0x600D3A6")]
    [Address(RVA = "0xB44180", Offset = "0xB42B80", VA = "0x180B44180")]
    public void GetTraderServicesDataFromServer(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A6 token=0x600D3A6 RVA=0xB44180");
    }

    [Token(Token = "0x600D3A7")]
    [Address(RVA = "0xB44200", Offset = "0xB42C00", VA = "0x180B44200")]
    public Task<bool> RaidDialogEntryPointTryClaimAsync(string pointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A7 token=0x600D3A7 RVA=0xB44200");
    }

    [Token(Token = "0x600D3A8")]
    [Address(RVA = "0xB44440", Offset = "0xB42E40", VA = "0x180B44440")]
    public void ReceiveRaidDialogEntryPointClaimResponse(bool success)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A8 token=0x600D3A8 RVA=0xB44440");
    }

    [Token(Token = "0x600D3A9")]
    [Address(RVA = "0xB444B0", Offset = "0xB42EB0", VA = "0x180B444B0")]
    public void RaidDialogEntryPointRelease(string pointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3A9 token=0x600D3A9 RVA=0xB444B0");
    }

    [Token(Token = "0x600D3AA")]
    [Address(RVA = "0xB44630", Offset = "0xB43030", VA = "0x180B44630")]
    public void SendCommonEventData(ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AA token=0x600D3AA RVA=0xB44630");
    }

    [Token(Token = "0x600D3AB")]
    [Address(RVA = "0xB447A0", Offset = "0xB431A0", VA = "0x180B447A0")]
    public void ReceiveTraderServicesDataFromServer(byte[] packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AB token=0x600D3AB RVA=0xB447A0");
    }

    [Token(Token = "0x600D3AC")]
    [Address(RVA = "0xB44B40", Offset = "0xB43540", VA = "0x180B44B40", Slot = "213")]
    public override void DevelopSetActiveLighthouseTraderZoneDebug(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AC token=0x600D3AC RVA=0xB44B40");
    }

    [Token(Token = "0x600D3AD")]
    [Address(RVA = "0xB44BA0", Offset = "0xB435A0", VA = "0x180B44BA0", Slot = "215")]
    public override void KillAIs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AD token=0x600D3AD RVA=0xB44BA0");
    }

    [Token(Token = "0x600D3AE")]
    [Address(RVA = "0xB44BF0", Offset = "0xB435F0", VA = "0x180B44BF0", Slot = "216")]
    public override void SetEventState(EEventState eventState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AE token=0x600D3AE RVA=0xB44BF0");
    }

    [Token(Token = "0x600D3AF")]
    [Address(RVA = "0xB44C70", Offset = "0xB43670", VA = "0x180B44C70", Slot = "217")]
    public override void SpawnAI(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3AF token=0x600D3AF RVA=0xB44C70");
    }

    [Token(Token = "0x600D3B0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "218")]
    public override void DevelopUnlockDoors(bool open)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B0 token=0x600D3B0 RVA=0x6C2000");
    }

    [Token(Token = "0x600D3B1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "219")]
    public override void DevelopLockDoors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B1 token=0x600D3B1 RVA=0x6C2000");
    }

    [Token(Token = "0x600D3B2")]
    [Address(RVA = "0xB44CD0", Offset = "0xB436D0", VA = "0x180B44CD0", Slot = "181")]
    public override void PauseAllEffectsOnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B2 token=0x600D3B2 RVA=0xB44CD0");
    }

    [Token(Token = "0x600D3B3")]
    [Address(RVA = "0xB44D00", Offset = "0xB43700", VA = "0x180B44D00", Slot = "182")]
    public override void UnpauseAllEffectsOnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B3 token=0x600D3B3 RVA=0xB44D00");
    }

    [Token(Token = "0x600D3B4")]
    [Address(RVA = "0xB44D50", Offset = "0xB43750", VA = "0x180B44D50", Slot = "209")]
    protected override void TriggerPhraseCommand(EPhraseTrigger phrase, int netPhraseId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B4 token=0x600D3B4 RVA=0xB44D50");
    }

    [Token(Token = "0x600D3B5")]
    [Address(RVA = "0xB44DC0", Offset = "0xB437C0", VA = "0x180B44DC0", Slot = "147")]
    protected override void OnPhraseTold(EPhraseTrigger @event, TaggedClip clip, TagBank bank, BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B5 token=0x600D3B5 RVA=0xB44DC0");
    }

    [Token(Token = "0x600D3B6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "227")]
    protected override void ManageAggressor(DamageInfo damageInfo, EBodyPart bodyPart, EBodyPartColliderType colliderType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B6 token=0x600D3B6 RVA=0x6C2000");
    }

    [Token(Token = "0x600D3B7")]
    [Address(RVA = "0xB44E60", Offset = "0xB43860", VA = "0x180B44E60", Slot = "152")]
    public override void ShowStringNotification(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B7 token=0x600D3B7 RVA=0xB44E60");
    }

    [Token(Token = "0x600D3B8")]
    [Address(RVA = "0xB44F70", Offset = "0xB43970", VA = "0x180B44F70")]
    private void OnNeedEndCutsceneOnServer(SendEndCutsceneOnServerEvent endCutsceneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B8 token=0x600D3B8 RVA=0xB44F70");
    }

    [Token(Token = "0x600D3B9")]
    [Address(RVA = "0xB45000", Offset = "0xB43A00", VA = "0x180B45000")]
    internal void CutsceneForMyPlayerStarted(CutsceneForMyPlayerStartedEvent cutsceneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3B9 token=0x600D3B9 RVA=0xB45000");
    }

    [Token(Token = "0x600D3BA")]
    [Address(RVA = "0xB450C0", Offset = "0xB43AC0", VA = "0x180B450C0")]
    public void DropCutscenes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BA token=0x600D3BA RVA=0xB450C0");
    }

    [Token(Token = "0x600D3BB")]
    [Address(RVA = "0xB45110", Offset = "0xB43B10", VA = "0x180B45110")]
    [Conditional("CONSOLE")]
    [Conditional("DEBUG")]
    private void DebugCheckSpeedLimit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BB token=0x600D3BB RVA=0xB45110");
    }

    [Token(Token = "0x600D3BC")]
    [Address(RVA = "0xB45A60", Offset = "0xB44460", VA = "0x180B45A60")]
    private void ResendPreviousMovementWithCriticalPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BC token=0x600D3BC RVA=0xB45A60");
    }

    [Token(Token = "0x600D3BD")]
    [Address(RVA = "0xB45DC0", Offset = "0xB447C0", VA = "0x180B45DC0")]
    private void SendClientInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BD token=0x600D3BD RVA=0xB45DC0");
    }

    [Token(Token = "0x600D3BE")]
    [Address(RVA = "0xB46AC0", Offset = "0xB454C0", VA = "0x180B46AC0")]
    private void SetUsableItemPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BE token=0x600D3BE RVA=0xB46AC0");
    }

    [Token(Token = "0x600D3BF")]
    [Address(RVA = "0xB46EA0", Offset = "0xB458A0", VA = "0x180B46EA0")]
    private void SetPortableRangeFinderPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3BF token=0x600D3BF RVA=0xB46EA0");
    }

    [Token(Token = "0x600D3C0")]
    [Address(RVA = "0xB46F90", Offset = "0xB45990", VA = "0x180B46F90")]
    private void SetRadioTransmitterPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C0 token=0x600D3C0 RVA=0xB46F90");
    }

    [Token(Token = "0x600D3C1")]
    [Address(RVA = "0xB470A0", Offset = "0xB45AA0", VA = "0x180B470A0")]
    private void SetRecorderPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C1 token=0x600D3C1 RVA=0xB470A0");
    }

    [Token(Token = "0x600D3C2")]
    [Address(RVA = "0xB471B0", Offset = "0xB45BB0", VA = "0x180B471B0")]
    private void FinalizeAndSendClient2ServerPacket(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C2 token=0x600D3C2 RVA=0xB471B0");
    }

    [Token(Token = "0x600D3C3")]
    [Address(RVA = "0xB474B0", Offset = "0xB45EB0", VA = "0x180B474B0")]
    private void SetMovementInfoPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C3 token=0x600D3C3 RVA=0xB474B0");
    }

    [Token(Token = "0x600D3C4")]
    [Address(RVA = "0xB48460", Offset = "0xB46E60", VA = "0x180B48460", Slot = "90")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C4 token=0x600D3C4 RVA=0xB48460");
    }

    [Token(Token = "0x600D3C7")]
    [Address(RVA = "0xB484E0", Offset = "0xB46EE0", VA = "0x180B484E0")]
    public void ResetHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C7 token=0x600D3C7 RVA=0xB484E0");
    }

    [Token(Token = "0x600D3C8")]
    [Address(RVA = "0xB48540", Offset = "0xB46F40", VA = "0x180B48540", Slot = "195")]
    public override PlayerHitInfo ApplyShot(
        DamageInfo damageInfo,
        EBodyPart bodyPartType,
        EBodyPartColliderType colliderType,
        EArmorPlateCollider armorPlateCollider,
        ShotId shotId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C8 token=0x600D3C8 RVA=0xB48540");
    }

    [Token(Token = "0x600D3C9")]
    [Address(RVA = "0xB488A0", Offset = "0xB472A0", VA = "0x180B488A0", Slot = "96")]
    public override void MouseLook(bool forceApplyToOriginalRibcage = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3C9 token=0x600D3C9 RVA=0xB488A0");
    }

    [Token(Token = "0x600D3CA")]
    [Address(RVA = "0xB488E0", Offset = "0xB472E0", VA = "0x180B488E0")]
    private void SyncEventOnSpawn(SyncClientEventState createPlayerEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3CA token=0x600D3CA RVA=0xB488E0");
    }

    [Token(Token = "0x600D3CB")]
    [Address(RVA = "0xB48A50", Offset = "0xB47450", VA = "0x180B48A50")]
    private void HandleReconnect(BaseReconnectEvent baseReconnectEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3CB token=0x600D3CB RVA=0xB48A50");
    }

    [Token(Token = "0x600D3CE")]
    [Address(RVA = "0xB48B90", Offset = "0xB47590", VA = "0x180B48B90")]
    public void OnDeserializeInitialState(NetworkReader networkReader, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3CE token=0x600D3CE RVA=0xB48B90");
    }

    [Token(Token = "0x600D3CF")]
    [Address(RVA = "0xB491C0", Offset = "0xB47BC0", VA = "0x180B491C0")]
    [AsyncStateMachine(typeof(_003CDeserializeInitialData_003Ed__165))]
    private Task DeserializeInitialData(
        Callback callback,
        NetworkReader reader,
        bool isAlive,
        Quaternion rotation,
        bool isInPronePose,
        float poseLevel,
        EVoipState voipState,
        bool isInBufferZone,
        int bufferZoneUsageTimeLeft,
        bool leftStance
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3CF token=0x600D3CF RVA=0xB491C0");
    }

    [Token(Token = "0x600D3D0")]
    [Address(RVA = "0xB49480", Offset = "0xB47E80", VA = "0x180B49480")]
    [AsyncStateMachine(typeof(_003CContinueChunkedProfileSpawn_003Ed__166))]
    internal Task ContinueChunkedProfileSpawn(byte[] compressedProfile, ChunkedProfileSpawnParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D0 token=0x600D3D0 RVA=0xB49480");
    }

    [Token(Token = "0x600D3D1")]
    [Address(RVA = "0xB496F0", Offset = "0xB480F0", VA = "0x180B496F0")]
    [AsyncStateMachine(typeof(_003CCompleteDeserializeInitialData_003Ed__167))]
    private Task CompleteDeserializeInitialData(
        Callback callback,
        NetworkReader reader,
        bool isAlive,
        Quaternion rotation,
        bool isInPronePose,
        float poseLevel,
        EVoipState voipState,
        bool isInBufferZone,
        int bufferZoneUsageTimeLeft,
        bool leftStance,
        byte[] profileZip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D1 token=0x600D3D1 RVA=0xB496F0");
    }

    [Token(Token = "0x600D3D2")]
    [Address(RVA = "0xB49A10", Offset = "0xB48410", VA = "0x180B49A10")]
    [AsyncStateMachine(typeof(_003COnDeserializeInitialState_003Ed__168))]
    private Task OnDeserializeInitialState(
        Profile profile,
        MongoID firstId,
        ushort firstOperationId,
        Quaternion rotation,
        bool isAlive,
        EHandsControllerType type,
        bool isInSpawnOperation,
        string itemId,
        byte[] healthState,
        bool isInPronePose,
        float poseLevel,
        bool isStationaryWeapon,
        Vector2 stationaryRotation,
        Quaternion playerStationaryRotation,
        int animationVariant,
        EVoipState voipState,
        bool isInBufferZone,
        int bufferZoneUsageTimeLeft,
        bool leftStance,
        Dictionary<MongoID, int> globalSaveStates,
        bool isInBtr,
        [CanBeNull] InteractWithBtrPacket btrPacket,
        [CanBeNull] List<(string pointId, int occupant)> raidDialogReconnectState,
        Callback callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D2 token=0x600D3D2 RVA=0xB49A10");
    }

    [Token(Token = "0x600D3D3")]
    [Address(RVA = "0xB49F40", Offset = "0xB48940", VA = "0x180B49F40")]
    private void ExecuteOperationQueue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D3 token=0x600D3D3 RVA=0xB49F40");
    }

    [Token(Token = "0x600D3D4")]
    [Address(RVA = "0xB4A070", Offset = "0xB48A70", VA = "0x180B4A070", Slot = "172")]
    public override void UpdateTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D4 token=0x600D3D4 RVA=0xB4A070");
    }

    [Token(Token = "0x600D3D5")]
    [Address(RVA = "0xB4A330", Offset = "0xB48D30", VA = "0x180B4A330")]
    private ushort? RTTGenerate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D5 token=0x600D3D5 RVA=0xB4A330");
    }

    [Token(Token = "0x600D3D6")]
    [Address(RVA = "0xB4A5C0", Offset = "0xB48FC0", VA = "0x180B4A5C0")]
    private void RTTReceive(ushort rttKey, int singleFixedUpdate, int serverTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D6 token=0x600D3D6 RVA=0xB4A5C0");
    }

    [Token(Token = "0x600D3D7")]
    [Address(RVA = "0xB4A870", Offset = "0xB49270", VA = "0x180B4A870", Slot = "160")]
    protected override void UpdatePhones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D7 token=0x600D3D7 RVA=0xB4A870");
    }

    [Token(Token = "0x600D3D8")]
    [Address(RVA = "0xB4A880", Offset = "0xB49280", VA = "0x180B4A880", Slot = "238")]
    public override void OnVaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D8 token=0x600D3D8 RVA=0xB4A880");
    }

    [Token(Token = "0x600D3D9")]
    [Address(RVA = "0xB4A9F0", Offset = "0xB493F0", VA = "0x180B4A9F0")]
    public void SetLeftHand(RpcSendLeftHandDataMessage.LeftHandData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3D9 token=0x600D3D9 RVA=0xB4A9F0");
    }

    [Token(Token = "0x600D3DA")]
    [Address(RVA = "0xB4AAB0", Offset = "0xB494B0", VA = "0x180B4AAB0", Slot = "239")]
    public override void ToggleLeftHand(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DA token=0x600D3DA RVA=0xB4AAB0");
    }

    [Token(Token = "0x600D3DB")]
    [Address(RVA = "0xB4AC00", Offset = "0xB49600", VA = "0x180B4AC00", Slot = "224")]
    public override void TryInteractionCallback(LootableContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DB token=0x600D3DB RVA=0xB4AC00");
    }

    [Token(Token = "0x600D3DC")]
    [Address(RVA = "0xB4AE90", Offset = "0xB49890", VA = "0x180B4AE90")]
    private void PrepareDoorPacket(WorldInteractiveObject door, InteractionResult interactionResult, EInteractionStage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DC token=0x600D3DC RVA=0xB4AE90");
    }

    [Token(Token = "0x600D3DD")]
    [Address(RVA = "0xB4B020", Offset = "0xB49A20", VA = "0x180B4B020", Slot = "77")]
    internal override void StartInteraction(
        WorldInteractiveObject door,
        InteractionResult interactionResult,
        Action callback,
        bool enterDoorState = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DD token=0x600D3DD RVA=0xB4B020");
    }

    [Token(Token = "0x600D3DE")]
    [Address(RVA = "0xB4B080", Offset = "0xB49A80", VA = "0x180B4B080", Slot = "78")]
    internal override void ExecuteInteraction(WorldInteractiveObject door, InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DE token=0x600D3DE RVA=0xB4B080");
    }

    [Token(Token = "0x600D3DF")]
    [Address(RVA = "0xB4B1C0", Offset = "0xB49BC0", VA = "0x180B4B1C0", Slot = "79")]
    internal override void CancelDoorInteraction(WorldInteractiveObject door, InteractionResult interactionResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3DF token=0x600D3DF RVA=0xB4B1C0");
    }

    [Token(Token = "0x600D3E0")]
    [Address(RVA = "0xB4B260", Offset = "0xB49C60", VA = "0x180B4B260")]
    public void OnDeserializeFromServer(ArraySegment<byte> message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E0 token=0x600D3E0 RVA=0xB4B260");
    }

    [Token(Token = "0x600D3E1")]
    [Address(RVA = "0xB4E090", Offset = "0xB4CA90", VA = "0x180B4E090", Slot = "80")]
    internal override void BtrInteraction(BTRSide btr, byte placeId, EInteractionType interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E1 token=0x600D3E1 RVA=0xB4E090");
    }

    [Token(Token = "0x600D3E2")]
    [Address(RVA = "0xB4E260", Offset = "0xB4CC60", VA = "0x180B4E260", Slot = "82")]
    internal override void TripwireInteraction(TripwireSynchronizableObject tripwire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E2 token=0x600D3E2 RVA=0xB4E260");
    }

    [Token(Token = "0x600D3E3")]
    [Address(RVA = "0xB4E2A0", Offset = "0xB4CCA0", VA = "0x180B4E2A0", Slot = "81")]
    internal override void TransitInteraction(TransitController controller, int transitPointId, string keyId, EDateTime time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E3 token=0x600D3E3 RVA=0xB4E2A0");
    }

    [Token(Token = "0x600D3E4")]
    [Address(RVA = "0xB4E3B0", Offset = "0xB4CDB0", VA = "0x180B4E3B0", Slot = "83")]
    internal override void EventObjectInteraction(EventObjectController controller, int objectId, EventObject.EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E4 token=0x600D3E4 RVA=0xB4E3B0");
    }

    [Token(Token = "0x600D3E6")]
    [Address(RVA = "0xB4E4B0", Offset = "0xB4CEB0", VA = "0x180B4E4B0", Slot = "87")]
    public override void OperateStationaryWeapon(StationaryWeapon stationaryWeapon, StationaryWeaponPacket.EStationaryCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E6 token=0x600D3E6 RVA=0xB4E4B0");
    }

    [Token(Token = "0x600D3E7")]
    [Address(RVA = "0xB4E710", Offset = "0xB4D110", VA = "0x180B4E710", Slot = "240")]
    public override void RemoveLeftHandItem(float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E7 token=0x600D3E7 RVA=0xB4E710");
    }

    [Token(Token = "0x600D3E8")]
    [Address(RVA = "0xB4E810", Offset = "0xB4D210", VA = "0x180B4E810", Slot = "241")]
    public override void OnAnimatedInteraction(EInteraction interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E8 token=0x600D3E8 RVA=0xB4E810");
    }

    [Token(Token = "0x600D3E9")]
    [Address(RVA = "0xB4E830", Offset = "0xB4D230", VA = "0x180B4E830", Slot = "242")]
    public override void ResetGestureInHands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3E9 token=0x600D3E9 RVA=0xB4E830");
    }

    [Token(Token = "0x600D3EA")]
    [Address(RVA = "0xB4E8B0", Offset = "0xB4D2B0", VA = "0x180B4E8B0", Slot = "243")]
    public override void OnInventoryInteraction(bool inventory, bool isOperation = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3EA token=0x600D3EA RVA=0xB4E8B0");
    }

    [Token(Token = "0x600D3EB")]
    [Address(RVA = "0xB4E8D0", Offset = "0xB4D2D0", VA = "0x180B4E8D0", Slot = "244")]
    public override void OnMounting(MountingPacket.EMountingCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3EB token=0x600D3EB RVA=0xB4E8D0");
    }

    [Token(Token = "0x600D3EC")]
    [Address(RVA = "0xB4E960", Offset = "0xB4D360", VA = "0x180B4E960")]
    private void FlushDeferredMountingCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3EC token=0x600D3EC RVA=0xB4E960");
    }

    [Token(Token = "0x600D3ED")]
    [Address(RVA = "0xB4E9B0", Offset = "0xB4D3B0", VA = "0x180B4E9B0")]
    private void WriteMountingPacket(MountingPacket.EMountingCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3ED token=0x600D3ED RVA=0xB4E9B0");
    }

    [Token(Token = "0x600D3EE")]
    [Address(RVA = "0xB4EB70", Offset = "0xB4D570", VA = "0x180B4EB70")]
    private bool IsReadyToSendMountingPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3EE token=0x600D3EE RVA=0xB4EB70");
    }

    [Token(Token = "0x600D3EF")]
    [Address(RVA = "0xB4EBB0", Offset = "0xB4D5B0", VA = "0x180B4EBB0", Slot = "84")]
    internal override void PlantItemNetwork(string itemId, string zoneId, bool successful)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3EF token=0x600D3EF RVA=0xB4EBB0");
    }

    [Token(Token = "0x600D3F0")]
    [Address(RVA = "0xB4ECD0", Offset = "0xB4D6D0", VA = "0x180B4ECD0")]
    private void ProcessNetworkDeath(
        string aggressorName,
        string aggressorMainCharacterName,
        EPlayerSide aggressorSide,
        EBodyPartColliderType colliderType,
        string weaponName,
        EMemberCategory memberCategory,
        WildSpawnType role
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F0 token=0x600D3F0 RVA=0xB4ECD0");
    }

    [Token(Token = "0x600D3F3")]
    [Address(RVA = "0xB4F060", Offset = "0xB4DA60", VA = "0x180B4F060")]
    private void SetActiveLighthouseTraderZoneDebugTool(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F3 token=0x600D3F3 RVA=0xB4F060");
    }

    [Token(Token = "0x600D3F6")]
    [Address(RVA = "0xB4F2C0", Offset = "0xB4DCC0", VA = "0x180B4F2C0")]
    public void SyncLighthouseTraderZoneData(LighthouseTraderZoneData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F6 token=0x600D3F6 RVA=0xB4F2C0");
    }

    [Token(Token = "0x600D3F7")]
    [Address(RVA = "0xB4F2F0", Offset = "0xB4DCF0", VA = "0x180B4F2F0")]
    public void SyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F7 token=0x600D3F7 RVA=0xB4F2F0");
    }

    [Token(Token = "0x600D3F8")]
    [Address(RVA = "0xB4F360", Offset = "0xB4DD60", VA = "0x180B4F360", Slot = "137")]
    protected override void OnSkillLevelChanged(BaseSkill skill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F8 token=0x600D3F8 RVA=0xB4F360");
    }

    [Token(Token = "0x600D3F9")]
    [Address(RVA = "0xB4F4E0", Offset = "0xB4DEE0", VA = "0x180B4F4E0", Slot = "139")]
    protected override void OnWeaponMastered(Mastering masterSkill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3F9 token=0x600D3F9 RVA=0xB4F4E0");
    }

    [Token(Token = "0x600D3FA")]
    [Address(RVA = "0xB4F640", Offset = "0xB4E040", VA = "0x180B4F640")]
    private void ProcessRpcClientOperationStatus(
        uint operationId,
        EOperationStatus status,
        string error,
        int inventoryHashSum,
        bool badBeforeExecuting
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FA token=0x600D3FA RVA=0xB4F640");
    }

    [Token(Token = "0x600D3FB")]
    [Address(RVA = "0xB4F810", Offset = "0xB4E210", VA = "0x180B4F810")]
    private void ApplyKeyUsage(KeyUsagePacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FB token=0x600D3FB RVA=0xB4F810");
    }

    [Token(Token = "0x600D3FC")]
    [Address(RVA = "0xB4FAB0", Offset = "0xB4E4B0", VA = "0x180B4FAB0")]
    private void RefreshExitTriggerRunnerVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FC token=0x600D3FC RVA=0xB4FAB0");
    }

    [Token(Token = "0x600D3FD")]
    [Address(RVA = "0xB4FB90", Offset = "0xB4E590", VA = "0x180B4FB90")]
    private void ProcessClientConfirmCallback(uint callbackId, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FD token=0x600D3FD RVA=0xB4FB90");
    }

    [Token(Token = "0x600D3FE")]
    [Address(RVA = "0xB4FEA0", Offset = "0xB4E8A0", VA = "0x180B4FEA0")]
    private void ProcessTraderInfo(string traderId, double standing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FE token=0x600D3FE RVA=0xB4FEA0");
    }

    [Token(Token = "0x600D3FF")]
    [Address(RVA = "0xB50030", Offset = "0xB4EA30", VA = "0x180B50030")]
    private void ProcessWeaponOverheat(string weaponId, float lastOverheat, float lastShotTime, bool slideReached)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D3FF token=0x600D3FF RVA=0xB50030");
    }

    [Token(Token = "0x600D400")]
    [Address(RVA = "0xB50120", Offset = "0xB4EB20", VA = "0x180B50120")]
    private void ProcessRadioTransmitter(bool isEncoded, RadioTransmitterStatus status, bool isAgressor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D400 token=0x600D400 RVA=0xB50120");
    }

    [Token(Token = "0x600D402")]
    [Address(RVA = "0xB50210", Offset = "0xB4EC10", VA = "0x180B50210", Slot = "148")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D402 token=0x600D402 RVA=0xB50210");
    }

    [Token(Token = "0x600D403")]
    [Address(RVA = "0xB504A0", Offset = "0xB4EEA0", VA = "0x180B504A0")]
    private void ProcessRpcAcceptHitDebugData(ClientShot[] clientShots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D403 token=0x600D403 RVA=0xB504A0");
    }

    [Token(Token = "0x600D404")]
    [Address(RVA = "0xB50610", Offset = "0xB4F010", VA = "0x180B50610")]
    private void ProcessRpcQuestConditionValueChanged(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D404 token=0x600D404 RVA=0xB50610");
    }

    [Token(Token = "0x600D405")]
    [Address(RVA = "0xB50700", Offset = "0xB4F100", VA = "0x180B50700")]
    private void ProcessRpcAchievementConditionValueChanged(
        int questId,
        EQuestStatus status,
        MongoID conditionId,
        double value,
        bool notify
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D405 token=0x600D405 RVA=0xB50700");
    }

    [Token(Token = "0x600D406")]
    [Address(RVA = "0xB507F0", Offset = "0xB4F1F0", VA = "0x180B507F0")]
    private void ProcessRpcPrestigeConditionValueChanged(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D406 token=0x600D406 RVA=0xB507F0");
    }

    [Token(Token = "0x600D407")]
    [Address(RVA = "0xB508E0", Offset = "0xB4F2E0", VA = "0x180B508E0")]
    public void ProcessCompletedAchievementsData(CompletedAchievementConditionsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D407 token=0x600D407 RVA=0xB508E0");
    }

    [Token(Token = "0x600D408")]
    [Address(RVA = "0xB50A40", Offset = "0xB4F440", VA = "0x180B50A40")]
    public ulong OutgoingPacketsBytes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D408 token=0x600D408 RVA=0xB50A40");
    }

    [Token(Token = "0x600D40B")]
    [Address(RVA = "0xB50B60", Offset = "0xB4F560", VA = "0x180B50B60", Slot = "202")]
    protected override void OnDead(EDamageType damageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40B token=0x600D40B RVA=0xB50B60");
    }

    [Token(Token = "0x600D40C")]
    [Address(RVA = "0xB50BF0", Offset = "0xB4F5F0", VA = "0x180B50BF0", Slot = "204")]
    protected override Corpse CreateCorpse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40C token=0x600D40C RVA=0xB50BF0");
    }

    [Token(Token = "0x600D40D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "200")]
    protected override bool ShouldVocalizeDeath(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40D token=0x600D40D RVA=0x746A10");
    }

    [Token(Token = "0x600D40E")]
    [Address(RVA = "0xB50E80", Offset = "0xB4F880", VA = "0x180B50E80", Slot = "225")]
    [AsyncStateMachine(typeof(_003COnGameSessionEnd_003Ed__241))]
    public override Task OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40E token=0x600D40E RVA=0xB50E80");
    }

    [Token(Token = "0x600D40F")]
    [Address(RVA = "0xB51120", Offset = "0xB4FB20", VA = "0x180B51120")]
    public void WriteCancelApplyingItemPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D40F token=0x600D40F RVA=0xB51120");
    }

    [Token(Token = "0x600D410")]
    [Address(RVA = "0xB51170", Offset = "0xB4FB70", VA = "0x180B51170", Slot = "236")]
    public override void Teleport(Vector3 position, bool onServerToo = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D410 token=0x600D410 RVA=0xB51170");
    }

    [Token(Token = "0x600D411")]
    [Address(RVA = "0xB51230", Offset = "0xB4FC30", VA = "0x180B51230")]
    private void ProcessCommonPacket(CommonPacket commonPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D411 token=0x600D411 RVA=0xB51230");
    }

    [Token(Token = "0x600D412")]
    [Address(RVA = "0xB51480", Offset = "0xB4FE80", VA = "0x180B51480")]
    private void ApplyTeleportPacket(SyncPositionPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D412 token=0x600D412 RVA=0xB51480");
    }

    [Token(Token = "0x600D413")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "231")]
    protected override void StartInflictSelfDamageCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D413 token=0x600D413 RVA=0x6C2000");
    }

    [Token(Token = "0x600D414")]
    [Address(RVA = "0xB51C90", Offset = "0xB50690", VA = "0x180B51C90")]
    [AsyncStateMachine(typeof(_003CProcessReconnectInBtr_003Ed__247))]
    private Task ProcessReconnectInBtr(InteractWithBtrPacket interactionBtrPacket, Task onCurrentHandsControllerSpawned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D414 token=0x600D414 RVA=0xB51C90");
    }

    [Token(Token = "0x600D415")]
    [Address(RVA = "0xB51ED0", Offset = "0xB508D0", VA = "0x180B51ED0")]
    private void ProcessInteractWithBtr(InteractWithBtrPacket interactionBtrPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D415 token=0x600D415 RVA=0xB51ED0");
    }

    [Token(Token = "0x600D416")]
    [Address(RVA = "0xB52020", Offset = "0xB50A20", VA = "0x180B52020", Slot = "106")]
    protected override void PlayToggleSound(ref bool previousState, bool isOn, AudioClip toggleOn, AudioClip toggleOff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D416 token=0x600D416 RVA=0xB52020");
    }

    [Token(Token = "0x600D417")]
    [Address(RVA = "0xB52170", Offset = "0xB50B70", VA = "0x180B52170", Slot = "113")]
    protected override void CreateNestedSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D417 token=0x600D417 RVA=0xB52170");
    }

    [Token(Token = "0x600D418")]
    [Address(RVA = "0xB521C0", Offset = "0xB50BC0", VA = "0x180B521C0", Slot = "107")]
    public override void SetAudioProtagonist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D418 token=0x600D418 RVA=0xB521C0");
    }

    [Token(Token = "0x600D41A")]
    [Address(RVA = "0xB52240", Offset = "0xB50C40", VA = "0x180B52240", Slot = "108")]
    public override void UpdateMuffledState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41A token=0x600D41A RVA=0xB52240");
    }

    [Token(Token = "0x600D41B")]
    [Address(RVA = "0xB523E0", Offset = "0xB50DE0", VA = "0x180B523E0", Slot = "111")]
    protected override void SendVoiceMuffledState(bool isMuffled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41B token=0x600D41B RVA=0xB523E0");
    }

    [Token(Token = "0x600D41C")]
    [Address(RVA = "0xB52440", Offset = "0xB50E40", VA = "0x180B52440", Slot = "116")]
    protected override void SendUnderRoofStatus(bool isUnderRoof)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41C token=0x600D41C RVA=0xB52440");
    }

    [Token(Token = "0x600D41D")]
    [Address(RVA = "0xB524A0", Offset = "0xB50EA0", VA = "0x180B524A0", Slot = "117")]
    protected override void SendTripwireInteractionSoundState(EInteractionStatus interactionStatus, bool isSuccess, bool hasMultiTool)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41D token=0x600D41D RVA=0xB524A0");
    }

    [Token(Token = "0x600D41E")]
    [Address(RVA = "0xB524E0", Offset = "0xB50EE0", VA = "0x180B524E0")]
    public void SendCutsceneViewComplete(int playerId, string cutsceneId, int cutsceneProcessId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41E token=0x600D41E RVA=0xB524E0");
    }

    [Token(Token = "0x600D41F")]
    [Address(RVA = "0xB52670", Offset = "0xB51070", VA = "0x180B52670", Slot = "158")]
    protected override void SendHeadlightsPacket(bool isSilent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D41F token=0x600D41F RVA=0xB52670");
    }

    [Token(Token = "0x600D420")]
    [Address(RVA = "0xB529E0", Offset = "0xB513E0", VA = "0x180B529E0", Slot = "159")]
    protected override void SendWeaponLightPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D420 token=0x600D420 RVA=0xB529E0");
    }

    [Token(Token = "0x600D421")]
    [Address(RVA = "0xB53010", Offset = "0xB51A10", VA = "0x180B53010")]
    internal void DevelopSetDamageCoeff(float coeff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D421 token=0x600D421 RVA=0xB53010");
    }

    [Token(Token = "0x600D422")]
    [Address(RVA = "0xB53070", Offset = "0xB51A70", VA = "0x180B53070")]
    private void OnCharacterControllerSpeedLimitChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D422 token=0x600D422 RVA=0xB53070");
    }

    [Token(Token = "0x600D423")]
    [Address(RVA = "0xB53080", Offset = "0xB51A80", VA = "0x180B53080", Slot = "188")]
    public override void SetInventoryOpened(bool opened)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D423 token=0x600D423 RVA=0xB53080");
    }

    [Token(Token = "0x600D424")]
    [Address(RVA = "0xB530A0", Offset = "0xB51AA0", VA = "0x180B530A0", Slot = "245")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D424 token=0x600D424 RVA=0xB530A0");
    }

    [Token(Token = "0x600D425")]
    [Address(RVA = "0xB53390", Offset = "0xB51D90", VA = "0x180B53390")]
    public ClientPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D425 token=0x600D425 RVA=0xB53390");
    }

    [Token(Token = "0x600D426")]
    [Address(RVA = "0xB53A30", Offset = "0xB52430", VA = "0x180B53A30")]
    static ClientPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D426 token=0x600D426 RVA=0xB53A30");
    }

    [Token(Token = "0x600D427")]
    [Address(RVA = "0xB53AE0", Offset = "0xB524E0", VA = "0x180B53AE0")]
    [CompilerGenerated]
    private void _003CExecuteOperationQueue_003Eb__172_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D427 token=0x600D427 RVA=0xB53AE0");
    }

    [Token(Token = "0x600D428")]
    [Address(RVA = "0xB53BF0", Offset = "0xB525F0", VA = "0x180B53BF0")]
    [CompilerGenerated]
    private void _003COperateStationaryWeapon_003Eb__192_0(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D428 token=0x600D428 RVA=0xB53BF0");
    }

    [Token(Token = "0x600D429")]
    [Address(RVA = "0xB53E10", Offset = "0xB52810", VA = "0x180B53E10")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D429 token=0x600D429 RVA=0xB53E10");
    }
}
