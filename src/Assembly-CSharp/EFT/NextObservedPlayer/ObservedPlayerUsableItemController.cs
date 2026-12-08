// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.CameraControl;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AF2")]
public class ObservedPlayerUsableItemController : BaseObservedPlayerHandsController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002AF3")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400ED49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400ED4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400ED4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ICommandMessage command;

        [Token(Token = "0x400ED4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public ObservedPlayerUsableItemController _003C_003E4__this;

        [Token(Token = "0x6010C47")]
        [Address(RVA = "0xFBABE0", Offset = "0xFB95E0", VA = "0x180FBABE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C47 token=0x6010C47 RVA=0xFBABE0");
        }

        [Token(Token = "0x6010C48")]
        [Address(RVA = "0xFBADC0", Offset = "0xFB97C0", VA = "0x180FBADC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C48 token=0x6010C48 RVA=0xFBADC0");
        }
    }

    [Token(Token = "0x400ED48")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly IObservedUsableItem _item;

    [Token(Token = "0x1700287E")]
    public OpticSight OpticSight
    {
        [Token(Token = "0x6010C40")]
        [Address(RVA = "0xFBA5C0", Offset = "0xFB8FC0", VA = "0x180FBA5C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C40 token=0x6010C40 RVA=0xFBA5C0"); }
    }

    [Token(Token = "0x6010C3E")]
    [Address(RVA = "0xFBA320", Offset = "0xFB8D20", VA = "0x180FBA320")]
    public static ObservedPlayerUsableItemController CreateInstance(GameObject gameObject, Item item, GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3E token=0x6010C3E RVA=0xFBA320");
    }

    [Token(Token = "0x6010C3F")]
    [Address(RVA = "0xFBA3D0", Offset = "0xFB8DD0", VA = "0x180FBA3D0")]
    private ObservedPlayerUsableItemController(BaseAnimationHandsController handsAnimationController, Item item, GameObject prefab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C3F token=0x6010C3F RVA=0xFBA3D0");
    }

    [Token(Token = "0x6010C41")]
    [Address(RVA = "0xFBA640", Offset = "0xFB9040", VA = "0x180FBA640", Slot = "6")]
    public override void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C41 token=0x6010C41 RVA=0xFBA640");
    }

    [Token(Token = "0x6010C42")]
    [Address(RVA = "0xFBA6A0", Offset = "0xFB90A0", VA = "0x180FBA6A0")]
    private static IObservedUsableItem GetObservedUsableItem(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C42 token=0x6010C42 RVA=0xFBA6A0");
    }

    [Token(Token = "0x6010C43")]
    [Address(RVA = "0xFBA7E0", Offset = "0xFB91E0", VA = "0x180FBA7E0")]
    public void SetRangeFinderAiming(bool isAiming, bool firstPersonPointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C43 token=0x6010C43 RVA=0xFBA7E0");
    }

    [Token(Token = "0x6010C44")]
    [Address(RVA = "0xFBA870", Offset = "0xFB9270", VA = "0x180FBA870")]
    public void UpdateRangeFinderForSpectating(bool isAiming, bool firstPersonPointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C44 token=0x6010C44 RVA=0xFBA870");
    }

    [Token(Token = "0x6010C45")]
    [Address(RVA = "0xFBA900", Offset = "0xFB9300", VA = "0x180FBA900", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__9))]
    public override Task Execute(ICommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C45 token=0x6010C45 RVA=0xFBA900");
    }

    [Token(Token = "0x6010C46")]
    [Address(RVA = "0xFBAB00", Offset = "0xFB9500", VA = "0x180FBAB00")]
    private void SpecificExecute(RadioTransmitterStatusCommandMessage command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C46 token=0x6010C46 RVA=0xFBAB00");
    }
}
