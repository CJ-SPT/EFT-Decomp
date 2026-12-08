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
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030D6")]
public class BackEndInventoryController : InventoryController
{
    [Token(Token = "0x20030D7")]
    public sealed class FullItemLocation
    {
        [Token(Token = "0x400FF44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string parentItem;

        [Token(Token = "0x400FF45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string container;

        [Token(Token = "0x400FF46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LocationInGrid location;

        [Token(Token = "0x6012A3B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullItemLocation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3B token=0x6012A3B RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20030D8")]
    public sealed class FullItemLocationSerializer : ISerializer<FullItemLocation>
    {
        [Token(Token = "0x400FF47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("id")]
        public string Id;

        [Token(Token = "0x400FF48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("container")]
        public string Container;

        [Token(Token = "0x400FF49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public LocationInGrid location;

        [Token(Token = "0x6012A3C")]
        [Address(RVA = "0x1177F60", Offset = "0x1176960", VA = "0x181177F60", Slot = "4")]
        public FullItemLocation Deserialize()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3C token=0x6012A3C RVA=0x1177F60");
        }

        [Token(Token = "0x6012A3D")]
        [Address(RVA = "0x1177FA0", Offset = "0x11769A0", VA = "0x181177FA0", Slot = "5")]
        public object Serialize(FullItemLocation t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3D token=0x6012A3D RVA=0x1177FA0");
        }

        [Token(Token = "0x6012A3E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FullItemLocationSerializer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3E token=0x6012A3E RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x20030D9")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400FF4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400FF4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<GlobalConfiguration.RestrictionInRaid, string> _003C_003E9__10_1;

        [Token(Token = "0x400FF4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<GlobalConfiguration.RestrictionInRaid, int> _003C_003E9__10_2;

        [Token(Token = "0x400FF4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Callback _003C_003E9__14_0;

        [Token(Token = "0x400FF4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Callback _003C_003E9__15_0;

        [Token(Token = "0x400FF4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Callback _003C_003E9__16_0;

        [Token(Token = "0x400FF50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<BaseInventoryCommand, bool> _003C_003E9__18_0;

        [Token(Token = "0x400FF51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Action<Callback> _003C_003E9__18_5;

        [Token(Token = "0x6012A3F")]
        [Address(RVA = "0x11780E0", Offset = "0x1176AE0", VA = "0x1811780E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3F token=0x6012A3F RVA=0x11780E0");
        }

        [Token(Token = "0x6012A40")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A40 token=0x6012A40 RVA=0x6C2000");
        }

        [Token(Token = "0x6012A41")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal string _003C_002Ector_003Eb__10_1(GlobalConfiguration.RestrictionInRaid restriction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A41 token=0x6012A41 RVA=0x9381A0");
        }

        [Token(Token = "0x6012A42")]
        [Address(RVA = "0x9381C0", Offset = "0x936BC0", VA = "0x1809381C0")]
        internal int _003C_002Ector_003Eb__10_2(GlobalConfiguration.RestrictionInRaid restriction)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A42 token=0x6012A42 RVA=0x9381C0");
        }

        [Token(Token = "0x6012A43")]
        [Address(RVA = "0x1178180", Offset = "0x1176B80", VA = "0x181178180")]
        internal void _003CStudyItem_003Eb__14_0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A43 token=0x6012A43 RVA=0x1178180");
        }

        [Token(Token = "0x6012A44")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CHeal_003Eb__15_0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A44 token=0x6012A44 RVA=0x6C2000");
        }

        [Token(Token = "0x6012A45")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CEat_003Eb__16_0(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A45 token=0x6012A45 RVA=0x6C2000");
        }

        [Token(Token = "0x6012A46")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CExecute_003Eb__18_0(BaseInventoryCommand com)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A46 token=0x6012A46 RVA=0x76A2A0");
        }

        [Token(Token = "0x6012A47")]
        [Address(RVA = "0xA8F420", Offset = "0xA8DE20", VA = "0x180A8F420")]
        internal void _003CExecute_003Eb__18_5(Callback callback)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A47 token=0x6012A47 RVA=0xA8F420");
        }
    }

    [Token(Token = "0x20030DA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x20030DB")]
        private struct _003C_003CExecute_003Eg__ExecuteAsync_007C3_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x400FF5A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400FF5B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400FF5C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass18_0 _003C_003E4__this;

            [Token(Token = "0x400FF5D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public Callback cb;

            [Token(Token = "0x400FF5E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6012A4D")]
            [Address(RVA = "0x1178730", Offset = "0x1177130", VA = "0x181178730", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A4D token=0x6012A4D RVA=0x1178730");
            }

            [Token(Token = "0x6012A4E")]
            [Address(RVA = "0x1178B50", Offset = "0x1177550", VA = "0x181178B50", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A4E token=0x6012A4E RVA=0x1178B50");
            }
        }

        [Token(Token = "0x400FF52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int callbackCount;

        [Token(Token = "0x400FF53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IResult mainResult;

        [Token(Token = "0x400FF54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int commandCount;

        [Token(Token = "0x400FF55")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback networkCallback;

        [Token(Token = "0x400FF56")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Task<IResult> executeTask;

        [Token(Token = "0x400FF57")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BackEndInventoryController _003C_003E4__this;

        [Token(Token = "0x400FF58")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public EFT.InventoryLogic.Operations.AbstractOperation operation;

        [Token(Token = "0x400FF59")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public Callback _003C_003E9__4;

        [Token(Token = "0x6012A48")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A48 token=0x6012A48 RVA=0x6C2000");
        }

        [Token(Token = "0x6012A49")]
        [Address(RVA = "0x1178220", Offset = "0x1176C20", VA = "0x181178220")]
        internal void _003CExecute_003Eb__4(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A49 token=0x6012A49 RVA=0x1178220");
        }

        [Token(Token = "0x6012A4A")]
        [Address(RVA = "0x11783A0", Offset = "0x1176DA0", VA = "0x1811783A0")]
        internal void _003CExecute_003Eg__MainCallback_007C1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A4A token=0x6012A4A RVA=0x11783A0");
        }

        [Token(Token = "0x6012A4B")]
        [Address(RVA = "0x1178470", Offset = "0x1176E70", VA = "0x181178470")]
        internal void _003CExecute_003Eg__BaseExecute_007C2(Callback cb)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A4B token=0x6012A4B RVA=0x1178470");
        }

        [Token(Token = "0x6012A4C")]
        [Address(RVA = "0x1178530", Offset = "0x1176F30", VA = "0x181178530")]
        [AsyncStateMachine(typeof(_003C_003CExecute_003Eg__ExecuteAsync_007C3_003Ed))]
        internal Task _003CExecute_003Eg__ExecuteAsync_007C3(Callback cb)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A4C token=0x6012A4C RVA=0x1178530");
        }
    }

    [Token(Token = "0x400FF3E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private readonly Profile _clientProfile;

    [Token(Token = "0x400FF3F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private readonly IClientSession _backendSession;

    [Token(Token = "0x400FF40")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private readonly string _mainProfileId;

    [Token(Token = "0x400FF41")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private readonly Dictionary<string, int> _restrictionsInLobby;

    [Token(Token = "0x400FF42")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly BackendIdGenerator _idGenerator;

    [Token(Token = "0x400FF43")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private SetDialogProgressOperation.DialogProgressInventoryCommand _dialogProgressCommand;

    [Token(Token = "0x17002FE3")]
    protected override MongoID NextId
    {
        [Token(Token = "0x6012A27")]
        [Address(RVA = "0x11751A0", Offset = "0x1173BA0", VA = "0x1811751A0", Slot = "65")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A27 token=0x6012A27 RVA=0x11751A0"); }
    }

    [Token(Token = "0x6012A28")]
    [Address(RVA = "0x11752E0", Offset = "0x1173CE0", VA = "0x1811752E0", Slot = "66")]
    protected override void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A28 token=0x6012A28 RVA=0x11752E0");
    }

    [Token(Token = "0x6012A29")]
    [Address(RVA = "0x1175300", Offset = "0x1173D00", VA = "0x181175300")]
    protected BackEndInventoryController(IClientSession backendSession, Profile profile, string mainProfileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A29 token=0x6012A29 RVA=0x1175300");
    }

    [Token(Token = "0x6012A2A")]
    [Address(RVA = "0x11760D0", Offset = "0x1174AD0", VA = "0x1811760D0")]
    private void Forget(MongoID itemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2A token=0x6012A2A RVA=0x11760D0");
    }

    [Token(Token = "0x6012A2B")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "75")]
    public override bool CheckedChamber(Weapon weapon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2B token=0x6012A2B RVA=0x746A10");
    }

    [Token(Token = "0x6012A2C")]
    [Address(RVA = "0x1176180", Offset = "0x1174B80", VA = "0x181176180", Slot = "142")]
    public override void CollectCompletableItem(CompletableItem completable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2C token=0x6012A2C RVA=0x1176180");
    }

    [Token(Token = "0x6012A2D")]
    [Address(RVA = "0x11762C0", Offset = "0x1174CC0", VA = "0x1811762C0", Slot = "145")]
    public override StudyItemBaseOperation StudyItem(CompletableItem item, RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2D token=0x6012A2D RVA=0x11762C0");
    }

    [Token(Token = "0x6012A2E")]
    [Address(RVA = "0x1176480", Offset = "0x1174E80", VA = "0x181176480")]
    public void Heal(Item item, EBodyPart bodyPart, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2E token=0x6012A2E RVA=0x1176480");
    }

    [Token(Token = "0x6012A2F")]
    [Address(RVA = "0x11766B0", Offset = "0x11750B0", VA = "0x1811766B0")]
    public void Eat(Item item, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A2F token=0x6012A2F RVA=0x11766B0");
    }

    [Token(Token = "0x6012A30")]
    [Address(RVA = "0x11768C0", Offset = "0x11752C0", VA = "0x1811768C0", Slot = "100")]
    internal override void Execute(EFT.InventoryLogic.Operations.AbstractOperation operation, Callback networkCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A30 token=0x6012A30 RVA=0x11768C0");
    }

    [Token(Token = "0x6012A31")]
    [Address(RVA = "0x1177190", Offset = "0x1175B90", VA = "0x181177190", Slot = "143")]
    public override void PlayTape(TapeItem tape, [Optional] RecorderItem recorder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A31 token=0x6012A31 RVA=0x1177190");
    }

    [Token(Token = "0x6012A32")]
    [Address(RVA = "0x11773A0", Offset = "0x1175DA0", VA = "0x1811773A0", Slot = "77")]
    public override EFT.InventoryLogic.Operations.AbstractOperation ConvertOperationResultToOperation(IOperationResult operationResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A32 token=0x6012A32 RVA=0x11773A0");
    }

    [Token(Token = "0x6012A33")]
    [Address(RVA = "0x1177850", Offset = "0x1176250", VA = "0x181177850", Slot = "81")]
    protected override bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A33 token=0x6012A33 RVA=0x1177850");
    }

    [Token(Token = "0x6012A34")]
    [Address(RVA = "0x1177900", Offset = "0x1176300", VA = "0x181177900", Slot = "121")]
    public override bool IsAllowedToSort(CompoundItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A34 token=0x6012A34 RVA=0x1177900");
    }

    [Token(Token = "0x6012A35")]
    [Address(RVA = "0x1177940", Offset = "0x1176340", VA = "0x181177940", Slot = "117")]
    public override GridItemAddress FindQuestGridToPickUp(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A35 token=0x6012A35 RVA=0x1177940");
    }

    [Token(Token = "0x6012A36")]
    [Address(RVA = "0x1177990", Offset = "0x1176390", VA = "0x181177990", Slot = "136")]
    public override void GetTraderServicesDataFromServer(string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A36 token=0x6012A36 RVA=0x1177990");
    }

    [Token(Token = "0x6012A37")]
    [Address(RVA = "0x11779F0", Offset = "0x11763F0", VA = "0x1811779F0", Slot = "144")]
    public override IResult IsRecorderEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A37 token=0x6012A37 RVA=0x11779F0");
    }

    [Token(Token = "0x6012A38")]
    [Address(RVA = "0x1177B00", Offset = "0x1176500", VA = "0x181177B00")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__10_0(MongoID item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A38 token=0x6012A38 RVA=0x1177B00");
    }

    [Token(Token = "0x6012A39")]
    [Address(RVA = "0x7E3B70", Offset = "0x7E2570", VA = "0x1807E3B70")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__0(EFT.InventoryLogic.Operations.AbstractOperation operation, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A39 token=0x6012A39 RVA=0x7E3B70");
    }

    [Token(Token = "0x6012A3A")]
    [Address(RVA = "0x1177D80", Offset = "0x1176780", VA = "0x181177D80")]
    [CompilerGenerated]
    internal static bool _003CIsRecorderEnable_003Eg__IsHideoutRecorderEnable_007C25_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A3A token=0x6012A3A RVA=0x1177D80");
    }
}
