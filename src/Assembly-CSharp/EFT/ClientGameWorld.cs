// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200203B")]
internal abstract class ClientGameWorld : GameWorld
{
    [Token(Token = "0x200203C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x400BB4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ClientWorld clientWorld;

        [Token(Token = "0x400BB4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ClientGameWorld _003C_003E4__this;

        [Token(Token = "0x600D037")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D037 token=0x600D037 RVA=0x6C2000");
        }

        [Token(Token = "0x600D038")]
        [Address(RVA = "0xB0B8B0", Offset = "0xB0A2B0", VA = "0x180B0B8B0")]
        internal void _003CConnectWithNetworkWorld_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D038 token=0x600D038 RVA=0xB0B8B0");
        }

        [Token(Token = "0x600D039")]
        [Address(RVA = "0xB0BA30", Offset = "0xB0A430", VA = "0x180B0BA30")]
        internal void _003CConnectWithNetworkWorld_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D039 token=0x600D039 RVA=0xB0BA30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200203D")]
    [CompilerGenerated]
    private struct _003CBetterAudioSetup_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D03A")]
        [Address(RVA = "0xB0BBA0", Offset = "0xB0A5A0", VA = "0x180B0BBA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03A token=0x600D03A RVA=0xB0BBA0");
        }

        [Token(Token = "0x600D03B")]
        [Address(RVA = "0xB0C030", Offset = "0xB0AA30", VA = "0x180B0C030", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03B token=0x600D03B RVA=0xB0C030");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200203E")]
    [CompilerGenerated]
    private struct _003CPreloadAdditionalData_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400BB52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400BB53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400BB54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientGameWorld _003C_003E4__this;

        [Token(Token = "0x400BB55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D03C")]
        [Address(RVA = "0xB0C090", Offset = "0xB0AA90", VA = "0x180B0C090", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03C token=0x600D03C RVA=0xB0C090");
        }

        [Token(Token = "0x600D03D")]
        [Address(RVA = "0xB0C640", Offset = "0xB0B040", VA = "0x180B0C640", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D03D token=0x600D03D RVA=0xB0C640");
        }
    }

    [Token(Token = "0x400BB47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x318")]
    [CompilerGenerated]
    private float LastServerWorldTime__BackingField;

    [Token(Token = "0x400BB48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x320")]
    [CompilerGenerated]
    private readonly DetailTraumaMeshCatalogLoader DetailTraumaCatalogLoader__BackingField;

    [Token(Token = "0x400BB49")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x328")]
    private DetailTraumaParticlePool _detailTraumaParticlePool;

    [Token(Token = "0x400BB4A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x330")]
    [CompilerGenerated]
    private ClientSynchronizableObjectLogicProcessor ClientSynchronizableObjectLogicProcessor__BackingField;

    [Token(Token = "0x400BB4B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x338")]
    [CompilerGenerated]
    private KarmaClientController KarmaClientController__BackingField;

    [Token(Token = "0x400BB4C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x340")]
    private ulong _totalOutgoingBytes;

    [Token(Token = "0x17001E1D")]
    public override ulong TotalOutgoingBytes
    {
        [Token(Token = "0x600D017")]
        [Address(RVA = "0x80B030", Offset = "0x809A30", VA = "0x18080B030", Slot = "59")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D017 token=0x600D017 RVA=0x80B030"); }
    }

    [Token(Token = "0x17001E1E")]
    public float LastServerWorldTime
    {
        [Token(Token = "0x600D018")]
        [Address(RVA = "0xB089E0", Offset = "0xB073E0", VA = "0x180B089E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D018 nativeRVA=0xB089E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastServerWorldTime__BackingField;
        }
        [Token(Token = "0x600D019")]
        [Address(RVA = "0xB089F0", Offset = "0xB073F0", VA = "0x180B089F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600D019 nativeRVA=0xB089F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastServerWorldTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001E1F")]
    public DetailTraumaMeshCatalogLoader DetailTraumaCatalogLoader
    {
        [Token(Token = "0x600D01A")]
        [Address(RVA = "0x80AE70", Offset = "0x809870", VA = "0x18080AE70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D01A nativeRVA=0x80AE70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DetailTraumaCatalogLoader__BackingField;
        }
    }

    [Token(Token = "0x17001E20")]
    internal DetailTraumaParticlePool DetailTraumaParticlePool
    {
        [Token(Token = "0x600D01B")]
        [Address(RVA = "0xB08A00", Offset = "0xB07400", VA = "0x180B08A00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D01B token=0x600D01B RVA=0xB08A00"); }
    }

    [Token(Token = "0x17001E21")]
    public ClientSynchronizableObjectLogicProcessor ClientSynchronizableObjectLogicProcessor
    {
        [Token(Token = "0x600D01C")]
        [Address(RVA = "0x80AF50", Offset = "0x809950", VA = "0x18080AF50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D01C nativeRVA=0x80AF50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ClientSynchronizableObjectLogicProcessor__BackingField;
        }
        [Token(Token = "0x600D01D")]
        [Address(RVA = "0x80AF60", Offset = "0x809960", VA = "0x18080AF60")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D01D token=0x600D01D RVA=0x80AF60"); }
    }

    [Token(Token = "0x17001E22")]
    public KarmaClientController KarmaClientController
    {
        [Token(Token = "0x600D01E")]
        [Address(RVA = "0x80AFC0", Offset = "0x8099C0", VA = "0x18080AFC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D01E nativeRVA=0x80AFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.KarmaClientController__BackingField;
        }
        [Token(Token = "0x600D01F")]
        [Address(RVA = "0x80AFD0", Offset = "0x8099D0", VA = "0x18080AFD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D01F token=0x600D01F RVA=0x80AFD0"); }
    }

    [Token(Token = "0x600D020")]
    [Address(RVA = "0xB08AD0", Offset = "0xB074D0", VA = "0x180B08AD0", Slot = "23")]
    protected override SynchronizableObjectLogicProcessor SyncObjectProcessorFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D020 token=0x600D020 RVA=0xB08AD0");
    }

    [Token(Token = "0x600D021")]
    [Address(RVA = "0xB08BA0", Offset = "0xB075A0", VA = "0x180B08BA0", Slot = "26")]
    internal override void ConnectWithNetworkWorld(World world)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D021 token=0x600D021 RVA=0xB08BA0");
    }

    [Token(Token = "0x600D022")]
    [Address(RVA = "0xB090E0", Offset = "0xB07AE0", VA = "0x180B090E0")]
    private void DrawGrenadePath(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D022 token=0x600D022 RVA=0xB090E0");
    }

    [Token(Token = "0x600D023")]
    [Address(RVA = "0xB095D0", Offset = "0xB07FD0", VA = "0x180B095D0", Slot = "36")]
    [AsyncStateMachine(typeof(_003CPreloadAdditionalData_003Ed__24))]
    protected override Task PreloadAdditionalData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D023 token=0x600D023 RVA=0xB095D0");
    }

    [Token(Token = "0x600D024")]
    [Address(RVA = "0xB09780", Offset = "0xB08180", VA = "0x180B09780")]
    [AsyncStateMachine(typeof(_003CBetterAudioSetup_003Ed__25))]
    private Task BetterAudioSetup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D024 token=0x600D024 RVA=0xB09780");
    }

    [Token(Token = "0x600D025")]
    [Address(RVA = "0xB098C0", Offset = "0xB082C0", VA = "0x180B098C0", Slot = "43")]
    public override void ShotDelegate(Shot shotResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D025 token=0x600D025 RVA=0xB098C0");
    }

    [Token(Token = "0x600D026")]
    [Address(RVA = "0xB0A0F0", Offset = "0xB08AF0", VA = "0x180B0A0F0")]
    private void NetworkWorldOnRpcLampStateChanged(int netId, Turnable.EState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D026 token=0x600D026 RVA=0xB0A0F0");
    }

    [Token(Token = "0x600D027")]
    [Address(RVA = "0xB0A190", Offset = "0xB08B90", VA = "0x180B0A190")]
    private void NetworkWorldOnRpcWindowHit(int netId, Vector3 hitPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D027 token=0x600D027 RVA=0xB0A190");
    }

    [Token(Token = "0x600D028")]
    [Address(RVA = "0xB0A280", Offset = "0xB08C80", VA = "0x180B0A280", Slot = "45")]
    public override PlayerHitInfo HackShot(DamageInfo damageInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D028 token=0x600D028 RVA=0xB0A280");
    }

    [Token(Token = "0x600D029")]
    [Address(RVA = "0xB0A550", Offset = "0xB08F50", VA = "0x180B0A550", Slot = "52")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D029 token=0x600D029 RVA=0xB0A550");
    }

    [Token(Token = "0x600D02A")]
    [Address(RVA = "0xB0A5E0", Offset = "0xB08FE0", VA = "0x180B0A5E0", Slot = "56")]
    public override void RegisterPlayer(IPlayer iPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02A token=0x600D02A RVA=0xB0A5E0");
    }

    [Token(Token = "0x600D02B")]
    [Address(RVA = "0xB0AA80", Offset = "0xB09480", VA = "0x180B0AA80")]
    private void OnFlare(IPlayer iPlayer, Vector3 flarePosition, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02B token=0x600D02B RVA=0xB0AA80");
    }

    [Token(Token = "0x600D02C")]
    [Address(RVA = "0xB0AB90", Offset = "0xB09590", VA = "0x180B0AB90", Slot = "57")]
    public override void UnregisterPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02C token=0x600D02C RVA=0xB0AB90");
    }

    [Token(Token = "0x600D02D")]
    [Address(RVA = "0xB0ACD0", Offset = "0xB096D0", VA = "0x180B0ACD0", Slot = "50")]
    protected override void OtherElseWorldTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02D token=0x600D02D RVA=0xB0ACD0");
    }

    [Token(Token = "0x600D02E")]
    [Address(RVA = "0xB0AD70", Offset = "0xB09770", VA = "0x180B0AD70", Slot = "30")]
    public override void InitAirdrop(
        [Optional] string lootTemplateId,
        [Optional] [DefaultParameterValue(false)] bool takeNearbyPoint,
        [Optional] Vector3 position
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02E token=0x600D02E RVA=0xB0AD70");
    }

    [Token(Token = "0x600D02F")]
    [Address(RVA = "0xB0B0B0", Offset = "0xB09AB0", VA = "0x180B0B0B0")]
    private GameObject TakeAirdropPoint([Optional] [DefaultParameterValue(false)] bool takeNearbyPoint, [Optional] Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D02F token=0x600D02F RVA=0xB0B0B0");
    }

    [Token(Token = "0x600D030")]
    [Address(RVA = "0xB0B100", Offset = "0xB09B00", VA = "0x180B0B100")]
    private void FlareSuccessEventHandler(string profileId, Vector3 flarePosition, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D030 token=0x600D030 RVA=0xB0B100");
    }

    [Token(Token = "0x600D031")]
    [Address(RVA = "0xB0B1C0", Offset = "0xB09BC0", VA = "0x180B0B1C0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D031 token=0x600D031 RVA=0xB0B1C0");
    }

    [Token(Token = "0x600D032")]
    [Address(RVA = "0xB0B3D0", Offset = "0xB09DD0", VA = "0x180B0B3D0")]
    private void OnPacketSent(ClientPlayer player, int bytes, ulong totalBytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D032 token=0x600D032 RVA=0xB0B3D0");
    }

    [Token(Token = "0x600D033")]
    [Address(RVA = "0xB0B3E0", Offset = "0xB09DE0", VA = "0x180B0B3E0", Slot = "33")]
    protected override void SpawnLootCorpse(JsonCorpse lootItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D033 token=0x600D033 RVA=0xB0B3E0");
    }

    [Token(Token = "0x600D034")]
    [Address(RVA = "0xB0B490", Offset = "0xB09E90", VA = "0x180B0B490", Slot = "53")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D034 token=0x600D034 RVA=0xB0B490");
    }

    [Token(Token = "0x600D035")]
    [Address(RVA = "0xB0B690", Offset = "0xB0A090", VA = "0x180B0B690")]
    protected ClientGameWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D035 token=0x600D035 RVA=0xB0B690");
    }

    [Token(Token = "0x600D036")]
    [Address(RVA = "0xB0B810", Offset = "0xB0A210", VA = "0x180B0B810")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D036 token=0x600D036 RVA=0xB0B810");
    }
}
