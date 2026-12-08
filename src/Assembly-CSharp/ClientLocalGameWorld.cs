// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000B91")]
internal class ClientLocalGameWorld : ClientGameWorld
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000B92")]
    [CompilerGenerated]
    private struct _003CPreloadAdditionalData_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x4004590")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004591")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004592")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientLocalGameWorld _003C_003E4__this;

        [Token(Token = "0x4004593")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6005240")]
        [Address(RVA = "0x1EA41B0", Offset = "0x1EA2BB0", VA = "0x181EA41B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005240 token=0x6005240 RVA=0x1EA41B0");
        }

        [Token(Token = "0x6005241")]
        [Address(RVA = "0x1EA4880", Offset = "0x1EA3280", VA = "0x181EA4880", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005241 token=0x6005241 RVA=0x1EA4880");
        }
    }

    [Token(Token = "0x400458F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x348")]
    private StartMissionController _startMissionController;

    [Token(Token = "0x6005235")]
    [Address(RVA = "0x1EA3D60", Offset = "0x1EA2760", VA = "0x181EA3D60", Slot = "24")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005235 token=0x6005235 RVA=0x1EA3D60");
    }

    [Token(Token = "0x6005236")]
    [Address(RVA = "0x1EA3D70", Offset = "0x1EA2770", VA = "0x181EA3D70")]
    public void StartTutorial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005236 token=0x6005236 RVA=0x1EA3D70");
    }

    [Token(Token = "0x6005237")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "29")]
    public override bool IsLocalGame()
    {
        // Reimplemented token=0x06005237 nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x6005238")]
    [Address(RVA = "0x1EA3E20", Offset = "0x1EA2820", VA = "0x181EA3E20", Slot = "48")]
    protected override void PlayerTick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005238 token=0x6005238 RVA=0x1EA3E20");
    }

    [Token(Token = "0x6005239")]
    [Address(RVA = "0x1EA3E60", Offset = "0x1EA2860", VA = "0x181EA3E60", Slot = "62")]
    protected virtual void UpdateSynchronizableObjectLogic(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005239 token=0x6005239 RVA=0x1EA3E60");
    }

    [Token(Token = "0x600523A")]
    [Address(RVA = "0x1EA3EB0", Offset = "0x1EA28B0", VA = "0x181EA3EB0", Slot = "31")]
    public override Task InitLevel(
        ItemFactory itemFactory,
        ObjectsFactoryConfig config,
        [Optional] [DefaultParameterValue(true)] bool loadBundlesAndCreatePools,
        [Optional] List<ResourceKey> resources,
        [Optional] IProgress<InitLevelProgress> progress,
        [Optional] CancellationToken ct
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523A token=0x600523A RVA=0x1EA3EB0");
    }

    [Token(Token = "0x600523B")]
    [Address(RVA = "0x1EA3FA0", Offset = "0x1EA29A0", VA = "0x181EA3FA0", Slot = "55")]
    public override void RegisterGameOwner(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523B token=0x600523B RVA=0x1EA3FA0");
    }

    [Token(Token = "0x600523C")]
    [Address(RVA = "0x1EA3FC0", Offset = "0x1EA29C0", VA = "0x181EA3FC0", Slot = "36")]
    [AsyncStateMachine(typeof(_003CPreloadAdditionalData_003Ed__8))]
    protected override Task PreloadAdditionalData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523C token=0x600523C RVA=0x1EA3FC0");
    }

    [Token(Token = "0x600523D")]
    [Address(RVA = "0x1EA4170", Offset = "0x1EA2B70", VA = "0x181EA4170", Slot = "53")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523D token=0x600523D RVA=0x1EA4170");
    }

    [Token(Token = "0x600523E")]
    [Address(RVA = "0x1EA41A0", Offset = "0x1EA2BA0", VA = "0x181EA41A0")]
    public ClientLocalGameWorld()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523E token=0x600523E RVA=0x1EA41A0");
    }

    [Token(Token = "0x600523F")]
    [Address(RVA = "0xB095D0", Offset = "0xB07FD0", VA = "0x180B095D0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600523F token=0x600523F RVA=0xB095D0");
    }
}
