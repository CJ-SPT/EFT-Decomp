// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003896")]
public abstract class BaseInventoryItemContextInteractions : BaseItemContextInteractions
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003897")]
    [CompilerGenerated]
    private struct _003CInstallMod_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4012397")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012398")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseInventoryItemContextInteractions _003C_003E4__this;

        [Token(Token = "0x401239A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015AAA")]
        [Address(RVA = "0x152A940", Offset = "0x1529340", VA = "0x18152A940", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AAA token=0x6015AAA RVA=0x152A940");
        }

        [Token(Token = "0x6015AAB")]
        [Address(RVA = "0x152AC30", Offset = "0x1529630", VA = "0x18152AC30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AAB token=0x6015AAB RVA=0x152AC30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003898")]
    [CompilerGenerated]
    private struct _003CLoadWeapon_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x401239B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401239C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x401239D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BaseInventoryItemContextInteractions _003C_003E4__this;

        [Token(Token = "0x401239E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015AAC")]
        [Address(RVA = "0x152AC90", Offset = "0x1529690", VA = "0x18152AC90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AAC token=0x6015AAC RVA=0x152AC90");
        }

        [Token(Token = "0x6015AAD")]
        [Address(RVA = "0x152AF00", Offset = "0x1529900", VA = "0x18152AF00", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AAD token=0x6015AAD RVA=0x152AF00");
        }
    }

    [Token(Token = "0x4012394")]
    public const string HIDEOUT_WEAPON_MODIFICATION_REQUIRED = "bonus/UnlockWeaponModification_required";

    [Token(Token = "0x4012395")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly IReadOnlyList<EItemInfoButton> _interactions;

    [Token(Token = "0x4012396")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private readonly CompoundItem[] _collections;

    [Token(Token = "0x1700383D")]
    protected override IEnumerable<EItemInfoButton> AvailableInteractions
    {
        [Token(Token = "0x6015AA1")]
        [Address(RVA = "0x1528FE0", Offset = "0x15279E0", VA = "0x181528FE0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA1 token=0x6015AA1 RVA=0x1528FE0"); }
    }

    [Token(Token = "0x1700383E")]
    protected override IEnumerable<EItemInfoButton> SubInteractions
    {
        [Token(Token = "0x6015AA2")]
        [Address(RVA = "0x1529040", Offset = "0x1527A40", VA = "0x181529040", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA2 token=0x6015AA2 RVA=0x1529040"); }
    }

    [Token(Token = "0x6015AA3")]
    [Address(RVA = "0x15291C0", Offset = "0x1527BC0", VA = "0x1815291C0")]
    protected BaseInventoryItemContextInteractions(
        ItemContext itemContext,
        ItemUiContext itemUiContext,
        CompoundItem[] collections,
        Action closeAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA3 token=0x6015AA3 RVA=0x15291C0");
    }

    [Token(Token = "0x6015AA4")]
    [Address(RVA = "0x1529240", Offset = "0x1527C40", VA = "0x181529240", Slot = "10")]
    protected override void ExecuteInteractionInternal(EItemInfoButton interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA4 token=0x6015AA4 RVA=0x1529240");
    }

    [Token(Token = "0x6015AA5")]
    [Address(RVA = "0x1529680", Offset = "0x1528080", VA = "0x181529680", Slot = "16")]
    public override void CreateSubInteractions(EItemInfoButton parentInteraction, ISubInteractionsWrapper subInteractionsWrapper)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA5 token=0x6015AA5 RVA=0x1529680");
    }

    [Token(Token = "0x6015AA6")]
    [Address(RVA = "0x1529D00", Offset = "0x1528700", VA = "0x181529D00")]
    private void ReloadWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA6 token=0x6015AA6 RVA=0x1529D00");
    }

    [Token(Token = "0x6015AA7")]
    [Address(RVA = "0x1529D90", Offset = "0x1528790", VA = "0x181529D90")]
    [AsyncStateMachine(typeof(_003CLoadWeapon_003Ed__11))]
    private Task LoadWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA7 token=0x6015AA7 RVA=0x1529D90");
    }

    [Token(Token = "0x6015AA8")]
    [Address(RVA = "0x1529F40", Offset = "0x1528940", VA = "0x181529F40")]
    [AsyncStateMachine(typeof(_003CInstallMod_003Ed__12))]
    private Task InstallMod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA8 token=0x6015AA8 RVA=0x1529F40");
    }

    [Token(Token = "0x6015AA9")]
    [Address(RVA = "0x152A0F0", Offset = "0x1528AF0", VA = "0x18152A0F0")]
    static BaseInventoryItemContextInteractions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015AA9 token=0x6015AA9 RVA=0x152A0F0");
    }
}
