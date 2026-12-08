// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InputSystem;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000AA9")]
public class LootTestApplication : ClientApplication<ClientBackEndEmulator.ClientBackendSessionEmulator>
{
    [Serializable]
    [Token(Token = "0x2000AAA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400403D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400403E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> _003C_003E9__0_0;

        [Token(Token = "0x400403F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, ItemTemplate>, IEnumerable<ResourceKey>> _003C_003E9__0_1;

        [Token(Token = "0x4004040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ResourceKey, string> _003C_003E9__0_2;

        [Token(Token = "0x6004B2E")]
        [Address(RVA = "0x1E107C0", Offset = "0x1E0F1C0", VA = "0x181E107C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2E token=0x6004B2E RVA=0x1E107C0");
        }

        [Token(Token = "0x6004B2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2F token=0x6004B2F RVA=0x6C2000");
        }

        [Token(Token = "0x6004B30")]
        [Address(RVA = "0x1E10860", Offset = "0x1E0F260", VA = "0x181E10860")]
        internal bool _003CStartTask_003Eb__0_0(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B30 token=0x6004B30 RVA=0x1E10860");
        }

        [Token(Token = "0x6004B31")]
        [Address(RVA = "0x1E108D0", Offset = "0x1E0F2D0", VA = "0x181E108D0")]
        internal IEnumerable<ResourceKey> _003CStartTask_003Eb__0_1(KeyValuePair<MongoID, ItemTemplate> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B31 token=0x6004B31 RVA=0x1E108D0");
        }

        [Token(Token = "0x6004B32")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003CStartTask_003Eb__0_2(ResourceKey x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B32 token=0x6004B32 RVA=0x9381A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000AAB")]
    [CompilerGenerated]
    private struct _003CStartTask_003Ed__0 : IAsyncStateMachine
    {
        [Token(Token = "0x4004041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LootTestApplication _003C_003E4__this;

        [Token(Token = "0x4004044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private ItemFactory _003CitemFactory_003E5__2;

        [Token(Token = "0x4004045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003Ci_003E5__3;

        [Token(Token = "0x4004046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4004047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TasksExtensions.OperationAwaiter<IAssetsManager, InputTree> _003C_003Eu__2;

        [Token(Token = "0x4004048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<Result<ClientLoginResult>> _003C_003Eu__3;

        [Token(Token = "0x4004049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter<ItemFactory> _003C_003Eu__4;

        [Token(Token = "0x400404A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TasksExtensions.OperationAwaiter _003C_003Eu__5;

        [Token(Token = "0x400404B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private IEnumerator<Item> _003C_003E7__wrap3;

        [Token(Token = "0x400404C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private Item _003Citem_003E5__5;

        [Token(Token = "0x400404D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__6;

        [Token(Token = "0x6004B33")]
        [Address(RVA = "0x1E10930", Offset = "0x1E0F330", VA = "0x181E10930", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B33 token=0x6004B33 RVA=0x1E10930");
        }

        [Token(Token = "0x6004B34")]
        [Address(RVA = "0x1E122E0", Offset = "0x1E10CE0", VA = "0x181E122E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B34 token=0x6004B34 RVA=0x1E122E0");
        }
    }

    [Token(Token = "0x6004B2B")]
    [Address(RVA = "0x1E10540", Offset = "0x1E0EF40", VA = "0x181E10540", Slot = "11")]
    [AsyncStateMachine(typeof(_003CStartTask_003Ed__0))]
    protected override Task StartTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2B token=0x6004B2B RVA=0x1E10540");
    }

    [Token(Token = "0x6004B2C")]
    [Address(RVA = "0x1E10710", Offset = "0x1E0F110", VA = "0x181E10710")]
    public LootTestApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2C token=0x6004B2C RVA=0x1E10710");
    }

    [Token(Token = "0x6004B2D")]
    [Address(RVA = "0x1E10780", Offset = "0x1E0F180", VA = "0x181E10780")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B2D token=0x6004B2D RVA=0x1E10780");
    }
}
