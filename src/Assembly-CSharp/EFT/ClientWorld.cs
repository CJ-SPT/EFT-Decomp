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
using CommonAssets.Scripts.ArtilleryShelling.Client;
using EFT.Interactive;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using JsonType;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D69")]
internal class ClientWorld : World
{
    [Token(Token = "0x2001D6A")]
    private struct PendingCorpseSyncPacket
    {
        [Token(Token = "0x400AC50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CorpseSyncPacket Packet;

        [Token(Token = "0x400AC51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
        public float RemoteTime;

        [Token(Token = "0x400AC52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x16C")]
        public float LocalTime;
    }

    [Serializable]
    [Token(Token = "0x2001D6B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400AC53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400AC54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<WindowBreaker, bool> _003C_003E9__56_0;

        [Token(Token = "0x600C1B6")]
        [Address(RVA = "0x979C50", Offset = "0x978650", VA = "0x180979C50")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B6 token=0x600C1B6 RVA=0x979C50");
        }

        [Token(Token = "0x600C1B7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B7 token=0x600C1B7 RVA=0x6C2000");
        }

        [Token(Token = "0x600C1B8")]
        [Address(RVA = "0x979CF0", Offset = "0x9786F0", VA = "0x180979CF0")]
        internal bool _003CDeserializeWindows_003Eb__56_0(WindowBreaker x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B8 token=0x600C1B8 RVA=0x979CF0");
        }
    }

    [Token(Token = "0x2001D6C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x400AC55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BorderZonePacket packet;

        [Token(Token = "0x600C1B9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B9 token=0x600C1B9 RVA=0x6C2000");
        }

        [Token(Token = "0x600C1BA")]
        [Address(RVA = "0x979D20", Offset = "0x978720", VA = "0x180979D20")]
        internal bool _003CApplySniperFiringZonePackets_003Eb__0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BA token=0x600C1BA RVA=0x979D20");
        }
    }

    [Token(Token = "0x2001D6D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x400AC56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ItemDescriptor itemDescriptor;

        [Token(Token = "0x400AC57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public NetworkReader reader;

        [Token(Token = "0x600C1BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BB token=0x600C1BB RVA=0x6C2000");
        }

        [Token(Token = "0x600C1BC")]
        [Address(RVA = "0x979D90", Offset = "0x978790", VA = "0x180979D90")]
        internal void _003CDeserializeTransferItems_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BC token=0x600C1BC RVA=0x979D90");
        }
    }

    [Token(Token = "0x2001D6E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass62_0
    {
        [Token(Token = "0x400AC58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientWorld _003C_003E4__this;

        [Token(Token = "0x400AC59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public NetworkReader reader;

        [Token(Token = "0x600C1BD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass62_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BD token=0x600C1BD RVA=0x6C2000");
        }

        [Token(Token = "0x600C1BE")]
        [Address(RVA = "0x979E40", Offset = "0x978840", VA = "0x180979E40")]
        internal LootData _003CDeserializeLoot_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BE token=0x600C1BE RVA=0x979E40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D6F")]
    [CompilerGenerated]
    private struct _003CDeserializeTransferItems_003Ed__58 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC5A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC5B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC5C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public NetworkReader reader;

        [Token(Token = "0x400AC5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public TransferItemsController transferItemsController;

        [Token(Token = "0x400AC5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass58_0 _003C_003E8__1;

        [Token(Token = "0x400AC5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string name;

        [Token(Token = "0x400AC60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C1BF")]
        [Address(RVA = "0x97A180", Offset = "0x978B80", VA = "0x18097A180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1BF token=0x600C1BF RVA=0x97A180");
        }

        [Token(Token = "0x600C1C0")]
        [Address(RVA = "0x97A640", Offset = "0x979040", VA = "0x18097A640", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C0 token=0x600C1C0 RVA=0x97A640");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001D70")]
    [CompilerGenerated]
    private struct _003CSpawnWorldLootOnClient_003Ed__60 : IAsyncStateMachine
    {
        [Token(Token = "0x400AC61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400AC62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400AC63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientWorld _003C_003E4__this;

        [Token(Token = "0x400AC64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public NetworkReader reader;

        [Token(Token = "0x400AC65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Stopwatch _003Cstopwatch_003E5__2;

        [Token(Token = "0x400AC66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<LootData> _003C_003Eu__1;

        [Token(Token = "0x600C1C1")]
        [Address(RVA = "0x97A6A0", Offset = "0x9790A0", VA = "0x18097A6A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C1 token=0x600C1C1 RVA=0x97A6A0");
        }

        [Token(Token = "0x600C1C2")]
        [Address(RVA = "0x97ADC0", Offset = "0x9797C0", VA = "0x18097ADC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1C2 token=0x600C1C2 RVA=0x97ADC0");
        }
    }

    [Token(Token = "0x400AC3E")]
    private const float CORPSE_SYNC_PENDING_TIMEOUT = 2f;

    [Token(Token = "0x400AC3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Dictionary<int, WorldInteractiveObject.InteractiveObjectStatusInfo> _interactiveObjectsStatusInfosDictionary;

    [Token(Token = "0x400AC40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private readonly Dictionary<int, WorldInteractiveObject.InteractiveObjectStatusInfo> _receivedInteractiveObjectStatuses;

    [Token(Token = "0x400AC41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private readonly Dictionary<int, WorldInteractiveObject> _interactiveObjectsByNetId;

    [Token(Token = "0x400AC42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private WorldInteractiveObject[] _interactiveObjectsByNetIdSource;

    [Token(Token = "0x400AC43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private bool _hasDuplicatedInteractiveNetIds;

    [Token(Token = "0x400AC44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [CompilerGenerated]
    private Action<int, Turnable.EState> m_OnRpcLampStateChanged;

    [Token(Token = "0x400AC45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private Action<int, Vector3> m_OnRpcWindowHit;

    [Token(Token = "0x400AC46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private readonly List<LootSyncPacket> _lootSyncPackets;

    [Token(Token = "0x400AC47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private readonly List<PendingCorpseSyncPacket> _pendingCorpseSyncPackets;

    [Token(Token = "0x400AC48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private readonly List<SynchronizableObjectPacket> _synchronizableObjectPackets;

    [Token(Token = "0x400AC49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private readonly TaskCompletionSource<object> _spawnCompletionSource;

    [Token(Token = "0x400AC4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private readonly DeferredNetworkMessage _deferredNetworkWorldMessage;

    [Token(Token = "0x400AC4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private readonly IBitReaderStream _reader;

    [Token(Token = "0x400AC4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private ClientGameWorld _clientGameWorld;

    [Token(Token = "0x400AC4D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [CompilerGenerated]
    private bool WorldSpawned__BackingField;

    [Token(Token = "0x400AC4E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private TimeSpan _totalDeserializationTime;

    [Token(Token = "0x400AC4F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private byte[] _lootBuffer;

    [Token(Token = "0x17001CDD")]
    protected ClientGameWorld ClientGameWorld
    {
        [Token(Token = "0x600C18B")]
        [Address(RVA = "0x8098B0", Offset = "0x8082B0", VA = "0x1808098B0")]
        get
        {
            // Reimplemented token=0x0600C18B nativeRVA=0x8098B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clientGameWorld;
        }
    }

    [Token(Token = "0x17001CDE")]
    public bool WorldSpawned
    {
        [Token(Token = "0x600C18C")]
        [Address(RVA = "0x971750", Offset = "0x970150", VA = "0x180971750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C18C nativeRVA=0x971750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WorldSpawned__BackingField;
        }
        [Token(Token = "0x600C18D")]
        [Address(RVA = "0x7629B0", Offset = "0x7613B0", VA = "0x1807629B0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C18D nativeRVA=0x7629B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.WorldSpawned__BackingField = value;
        }
    }

    [Token(Token = "0x14000244")]
    public event Action<int, Turnable.EState> OnRpcLampStateChanged
    {
        [Token(Token = "0x600C187")]
        [Address(RVA = "0x9712D0", Offset = "0x96FCD0", VA = "0x1809712D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C187 token=0x600C187 RVA=0x9712D0"); }
        [Token(Token = "0x600C188")]
        [Address(RVA = "0x9713F0", Offset = "0x96FDF0", VA = "0x1809713F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C188 token=0x600C188 RVA=0x9713F0"); }
    }

    [Token(Token = "0x14000245")]
    public event Action<int, Vector3> OnRpcWindowHit
    {
        [Token(Token = "0x600C189")]
        [Address(RVA = "0x971510", Offset = "0x96FF10", VA = "0x180971510")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C189 token=0x600C189 RVA=0x971510"); }
        [Token(Token = "0x600C18A")]
        [Address(RVA = "0x971630", Offset = "0x970030", VA = "0x180971630")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C18A token=0x600C18A RVA=0x971630"); }
    }

    [Token(Token = "0x600C18E")]
    [Address(RVA = "0x971760", Offset = "0x970160", VA = "0x180971760")]
    public static ClientWorld Create(ClientGameWorld gameWorld, IDictionary<string, int> interactables)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C18E token=0x600C18E RVA=0x971760");
    }

    [Token(Token = "0x600C18F")]
    [Address(RVA = "0x971930", Offset = "0x970330", VA = "0x180971930")]
    internal void Receive(ArraySegment<byte> message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C18F token=0x600C18F RVA=0x971930");
    }

    [Token(Token = "0x600C190")]
    [Address(RVA = "0x971C10", Offset = "0x970610", VA = "0x180971C10")]
    private void ProcessWorldPacket(ArraySegment<byte> message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C190 token=0x600C190 RVA=0x971C10");
    }

    [Token(Token = "0x600C191")]
    [Address(RVA = "0x971EA0", Offset = "0x9708A0", VA = "0x180971EA0")]
    internal void Go()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C191 token=0x600C191 RVA=0x971EA0");
    }

    [Token(Token = "0x600C192")]
    [Address(RVA = "0x971F40", Offset = "0x970940", VA = "0x180971F40", Slot = "6")]
    public override void SubscribeToBorderZones(BorderZone[] zones)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C192 token=0x600C192 RVA=0x971F40");
    }

    [Token(Token = "0x600C193")]
    [Address(RVA = "0x971FB0", Offset = "0x9709B0", VA = "0x180971FB0")]
    private void Receive(ref GameWorldPacket gameWorldPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C193 token=0x600C193 RVA=0x971FB0");
    }

    [Token(Token = "0x600C194")]
    [Address(RVA = "0x972950", Offset = "0x971350", VA = "0x180972950")]
    private void ApplyVolumePackets(ref GameWorldPacket gameWorldPacket)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C194 token=0x600C194 RVA=0x972950");
    }

    [Token(Token = "0x600C195")]
    [Address(RVA = "0x972D40", Offset = "0x971740", VA = "0x180972D40")]
    private void ApplySniperFiringZonePackets(List<BorderZonePacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C195 token=0x600C195 RVA=0x972D40");
    }

    [Token(Token = "0x600C196")]
    [Address(RVA = "0x973030", Offset = "0x971A30", VA = "0x180973030")]
    private void DeserializeInteractiveObjectsStatus(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C196 token=0x600C196 RVA=0x973030");
    }

    [Token(Token = "0x600C197")]
    [Address(RVA = "0x9738C0", Offset = "0x9722C0", VA = "0x1809738C0")]
    private bool TryGetInteractiveObjectsByNetId(out Dictionary<int, WorldInteractiveObject> objectsByNetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C197 token=0x600C197 RVA=0x9738C0");
    }

    [Token(Token = "0x600C198")]
    [Address(RVA = "0x973B20", Offset = "0x972520", VA = "0x180973B20")]
    private void DeserializeInteractiveObjectsStatusFullScan(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C198 token=0x600C198 RVA=0x973B20");
    }

    [Token(Token = "0x600C199")]
    [Address(RVA = "0x973FF0", Offset = "0x9729F0", VA = "0x180973FF0")]
    private void SetInteractiveObjectStatus(Dictionary<int, WorldInteractiveObject.InteractiveObjectStatusInfo> infos, bool init)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C199 token=0x600C199 RVA=0x973FF0");
    }

    [Token(Token = "0x600C19A")]
    [Address(RVA = "0x974230", Offset = "0x972C30", VA = "0x180974230")]
    private void StoreLootSyncPackets(List<LootSyncPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19A token=0x600C19A RVA=0x974230");
    }

    [Token(Token = "0x600C19B")]
    [Address(RVA = "0x9745E0", Offset = "0x972FE0", VA = "0x1809745E0")]
    private void StoreLootSyncPacket(LootSyncPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19B token=0x600C19B RVA=0x9745E0");
    }

    [Token(Token = "0x600C19C")]
    [Address(RVA = "0x9747C0", Offset = "0x9731C0", VA = "0x1809747C0")]
    private void UpdateSyncObjectsPackets(List<SynchronizableObjectPacket> packets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19C token=0x600C19C RVA=0x9747C0");
    }

    [Token(Token = "0x600C19D")]
    [Address(RVA = "0x974C90", Offset = "0x973690", VA = "0x180974C90")]
    private void UpdateSyncObjectPacket(SynchronizableObjectPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19D token=0x600C19D RVA=0x974C90");
    }

    [Token(Token = "0x600C19E")]
    [Address(RVA = "0x974EC0", Offset = "0x9738C0", VA = "0x180974EC0")]
    private void ProcessLootSyncPackets(DictionaryListHydra<int, LootItem> lootItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19E token=0x600C19E RVA=0x974EC0");
    }

    [Token(Token = "0x600C19F")]
    [Address(RVA = "0x975110", Offset = "0x973B10", VA = "0x180975110")]
    private void StoreCorpseSyncPackets(List<CorpseSyncPacket> packets, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C19F token=0x600C19F RVA=0x975110");
    }

    [Token(Token = "0x600C1A0")]
    [Address(RVA = "0x975280", Offset = "0x973C80", VA = "0x180975280")]
    private void StoreCorpseSyncPacket(CorpseSyncPacket packet, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A0 token=0x600C1A0 RVA=0x975280");
    }

    [Token(Token = "0x600C1A1")]
    [Address(RVA = "0x975790", Offset = "0x974190", VA = "0x180975790")]
    private void ProcessCorpseSyncPackets(Dictionary<int, ObservedCorpse> observedCorpses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A1 token=0x600C1A1 RVA=0x975790");
    }

    [Token(Token = "0x600C1A2")]
    [Address(RVA = "0x975A70", Offset = "0x974470", VA = "0x180975A70")]
    private void SyncGrenades(List<GrenadeSyncPacket> packets, DictionaryListHydra<int, Throwable> grenades, float remoteTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A2 token=0x600C1A2 RVA=0x975A70");
    }

    [Token(Token = "0x600C1A3")]
    [Address(RVA = "0x975F20", Offset = "0x974920", VA = "0x180975F20")]
    private void SyncArtilleryProjectiles(
        List<ArtilleryProjectileSyncPacket> packets,
        ArtilleryShellingControllerClient clientShellingController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A3 token=0x600C1A3 RVA=0x975F20");
    }

    [Token(Token = "0x600C1A4")]
    [Address(RVA = "0x9760F0", Offset = "0x974AF0", VA = "0x1809760F0")]
    private void StorePlatformSyncPackets(List<PlatformSyncPacket> packets, MovingPlatform.NetworkAdapter[] adapters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A4 token=0x600C1A4 RVA=0x9760F0");
    }

    [Token(Token = "0x600C1A5")]
    [Address(RVA = "0x9761E0", Offset = "0x974BE0", VA = "0x1809761E0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A5 token=0x600C1A5 RVA=0x9761E0");
    }

    [Token(Token = "0x600C1A6")]
    [Address(RVA = "0x976490", Offset = "0x974E90", VA = "0x180976490")]
    private void PrepareInteractiveObjectsDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A6 token=0x600C1A6 RVA=0x976490");
    }

    [Token(Token = "0x600C1A7")]
    [Address(RVA = "0x976850", Offset = "0x975250", VA = "0x180976850")]
    public Task Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A7 token=0x600C1A7 RVA=0x976850");
    }

    [Token(Token = "0x600C1A8")]
    [Address(RVA = "0x976F00", Offset = "0x975900", VA = "0x180976F00")]
    private void DeserializeGrenades(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A8 token=0x600C1A8 RVA=0x976F00");
    }

    [Token(Token = "0x600C1A9")]
    [Address(RVA = "0x977130", Offset = "0x975B30", VA = "0x180977130")]
    private void DeserializeVolumetricGrenades(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1A9 token=0x600C1A9 RVA=0x977130");
    }

    [Token(Token = "0x600C1AA")]
    [Address(RVA = "0x977360", Offset = "0x975D60", VA = "0x180977360")]
    private void ResetInteractiveObjectsToInitialState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AA token=0x600C1AA RVA=0x977360");
    }

    [Token(Token = "0x600C1AB")]
    [Address(RVA = "0x9773D0", Offset = "0x975DD0", VA = "0x1809773D0")]
    private void DeserializeInteractiveObjects(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AB token=0x600C1AB RVA=0x9773D0");
    }

    [Token(Token = "0x600C1AC")]
    [Address(RVA = "0x9777B0", Offset = "0x9761B0", VA = "0x1809777B0")]
    private void DeserializeLamps(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AC token=0x600C1AC RVA=0x9777B0");
    }

    [Token(Token = "0x600C1AD")]
    [Address(RVA = "0x977DB0", Offset = "0x9767B0", VA = "0x180977DB0")]
    private void DeserializeWindows(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AD token=0x600C1AD RVA=0x977DB0");
    }

    [Token(Token = "0x600C1AE")]
    [Address(RVA = "0x9787E0", Offset = "0x9771E0", VA = "0x1809787E0")]
    private void DeserializeSynchronizableObjects(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AE token=0x600C1AE RVA=0x9787E0");
    }

    [Token(Token = "0x600C1AF")]
    [Address(RVA = "0x9788F0", Offset = "0x9772F0", VA = "0x1809788F0")]
    [AsyncStateMachine(typeof(_003CDeserializeTransferItems_003Ed__58))]
    private static Task DeserializeTransferItems(NetworkReader reader, TransferItemsController transferItemsController, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1AF token=0x600C1AF RVA=0x9788F0");
    }

    [Token(Token = "0x600C1B0")]
    [Address(RVA = "0x978B70", Offset = "0x977570", VA = "0x180978B70")]
    [AsyncStateMachine(typeof(_003CSpawnWorldLootOnClient_003Ed__60))]
    internal Task SpawnWorldLootOnClient(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B0 token=0x600C1B0 RVA=0x978B70");
    }

    [Token(Token = "0x600C1B1")]
    [Address(RVA = "0x978D80", Offset = "0x977780", VA = "0x180978D80")]
    private Task<LootData> DeserializeLoot(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B1 token=0x600C1B1 RVA=0x978D80");
    }

    [Token(Token = "0x600C1B2")]
    [Address(RVA = "0x979070", Offset = "0x977A70", VA = "0x180979070")]
    private void DeserializeSyncAbse(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B2 token=0x600C1B2 RVA=0x979070");
    }

    [Token(Token = "0x600C1B3")]
    [Address(RVA = "0x979080", Offset = "0x977A80", VA = "0x180979080")]
    internal void DeserializeSyncAblesSnapshot(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B3 token=0x600C1B3 RVA=0x979080");
    }

    [Token(Token = "0x600C1B4")]
    [Address(RVA = "0x979120", Offset = "0x977B20", VA = "0x180979120")]
    private void DeserializeBotCullingData(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B4 token=0x600C1B4 RVA=0x979120");
    }

    [Token(Token = "0x600C1B5")]
    [Address(RVA = "0x9791C0", Offset = "0x977BC0", VA = "0x1809791C0")]
    public ClientWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C1B5 token=0x600C1B5 RVA=0x9791C0");
    }
}
