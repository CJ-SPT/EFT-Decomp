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
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037D1")]
public sealed class CharacterCustomizationScreen : UIElement
{
    [Token(Token = "0x20037D2")]
    public sealed class CharacterCustomizationTabController : UIElementTabController<CharacterCustomizationScreen>
    {
        [Token(Token = "0x4011F6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private readonly Profile _profile;

        [Token(Token = "0x4011F6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly IEftSession _session;

        [Token(Token = "0x6015681")]
        [Address(RVA = "0x14CF020", Offset = "0x14CDA20", VA = "0x1814CF020")]
        public CharacterCustomizationTabController(CharacterCustomizationScreen content, Profile profile, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015681 token=0x6015681 RVA=0x14CF020");
        }

        [Token(Token = "0x6015682")]
        [Address(RVA = "0x14CF170", Offset = "0x14CDB70", VA = "0x1814CF170", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015682 token=0x6015682 RVA=0x14CF170");
        }

        [Token(Token = "0x6015683")]
        [Address(RVA = "0x14CF1A0", Offset = "0x14CDBA0", VA = "0x1814CF1A0", Slot = "7")]
        public override Task<bool> TryHide()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015683 token=0x6015683 RVA=0x14CF1A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037D3")]
    [CompilerGenerated]
    private struct _003CApplyChanges_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterCustomizationScreen _003C_003E4__this;

        [Token(Token = "0x4011F71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IEftSession session;

        [Token(Token = "0x4011F72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile profile;

        [Token(Token = "0x4011F73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Dictionary<EBodyModelPart, AvailableCustomization> _003Ccustomizations_003E5__2;

        [Token(Token = "0x4011F74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Task<IResult> _003CapplyTask_003E5__3;

        [Token(Token = "0x4011F75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private object _003C_003E7__wrap3;

        [Token(Token = "0x4011F76")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private int _003C_003E7__wrap4;

        [Token(Token = "0x4011F77")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4011F78")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6015684")]
        [Address(RVA = "0x14CF230", Offset = "0x14CDC30", VA = "0x1814CF230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015684 token=0x6015684 RVA=0x14CF230");
        }

        [Token(Token = "0x6015685")]
        [Address(RVA = "0x14CFF30", Offset = "0x14CE930", VA = "0x1814CFF30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015685 token=0x6015685 RVA=0x14CFF30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037D4")]
    [CompilerGenerated]
    private struct _003CRollback_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x4011F79")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011F7A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F7B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Dictionary<EBodyModelPart, AvailableCustomization> customizations;

        [Token(Token = "0x4011F7C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CharacterCustomizationScreen _003C_003E4__this;

        [Token(Token = "0x4011F7D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Profile profile;

        [Token(Token = "0x4011F7E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015686")]
        [Address(RVA = "0x14CFF90", Offset = "0x14CE990", VA = "0x1814CFF90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015686 token=0x6015686 RVA=0x14CFF90");
        }

        [Token(Token = "0x6015687")]
        [Address(RVA = "0x14D0AC0", Offset = "0x14CF4C0", VA = "0x1814D0AC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015687 token=0x6015687 RVA=0x14D0AC0");
        }
    }

    [Token(Token = "0x4011F64")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AppearanceSelector _appearanceSelector;

    [Token(Token = "0x4011F65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Action m_OnCustomizationRollback;

    [Token(Token = "0x4011F66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private Profile _profile;

    [Token(Token = "0x4011F67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private IEftSession _session;

    [Token(Token = "0x4011F68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private BodyCustomization _confirmedCustomization;

    [Token(Token = "0x4011F69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private BodyCustomization _submittedCustomization;

    [Token(Token = "0x4011F6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly Dictionary<EBodyModelPart, AvailableCustomization> _pendingCustomizations;

    [Token(Token = "0x4011F6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private Task _applyChangesTask;

    [Token(Token = "0x14000447")]
    public event Action OnCustomizationRollback
    {
        [Token(Token = "0x6015672")]
        [Address(RVA = "0x14CD6A0", Offset = "0x14CC0A0", VA = "0x1814CD6A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015672 token=0x6015672 RVA=0x14CD6A0"); }
        [Token(Token = "0x6015673")]
        [Address(RVA = "0x14CD790", Offset = "0x14CC190", VA = "0x1814CD790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015673 token=0x6015673 RVA=0x14CD790"); }
    }

    [Token(Token = "0x6015674")]
    [Address(RVA = "0x14CD880", Offset = "0x14CC280", VA = "0x1814CD880")]
    public void Show(Profile profile, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015674 token=0x6015674 RVA=0x14CD880");
    }

    [Token(Token = "0x6015675")]
    [Address(RVA = "0x14CDD50", Offset = "0x14CC750", VA = "0x1814CDD50")]
    private void HeadSelectedHandler(MongoID headId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015675 token=0x6015675 RVA=0x14CDD50");
    }

    [Token(Token = "0x6015676")]
    [Address(RVA = "0x14CDD90", Offset = "0x14CC790", VA = "0x1814CDD90")]
    private void VoiceSelectedHandler(MongoID voiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015676 token=0x6015676 RVA=0x14CDD90");
    }

    [Token(Token = "0x6015677")]
    [Address(RVA = "0x14CDDD0", Offset = "0x14CC7D0", VA = "0x1814CDDD0")]
    private void SelectCustomization(EBodyModelPart bodyPart, MongoID customizationId, ECustomizationType customizationType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015677 token=0x6015677 RVA=0x14CDDD0");
    }

    [Token(Token = "0x6015678")]
    [Address(RVA = "0x14CE060", Offset = "0x14CCA60", VA = "0x1814CE060")]
    public void ApplyChanges()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015678 token=0x6015678 RVA=0x14CE060");
    }

    [Token(Token = "0x6015679")]
    [Address(RVA = "0x14CE1D0", Offset = "0x14CCBD0", VA = "0x1814CE1D0")]
    [AsyncStateMachine(typeof(_003CApplyChanges_003Ed__16))]
    private Task ApplyChanges(Profile profile, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015679 token=0x6015679 RVA=0x14CE1D0");
    }

    [Token(Token = "0x601567A")]
    [Address(RVA = "0x14CE460", Offset = "0x14CCE60", VA = "0x1814CE460")]
    private void Confirm(Dictionary<EBodyModelPart, AvailableCustomization> customizations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567A token=0x601567A RVA=0x14CE460");
    }

    [Token(Token = "0x601567B")]
    [Address(RVA = "0x14CE740", Offset = "0x14CD140", VA = "0x1814CE740")]
    private void Submit(Dictionary<EBodyModelPart, AvailableCustomization> customizations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567B token=0x601567B RVA=0x14CE740");
    }

    [Token(Token = "0x601567C")]
    [Address(RVA = "0x14CEA20", Offset = "0x14CD420", VA = "0x1814CEA20")]
    [AsyncStateMachine(typeof(_003CRollback_003Ed__19))]
    private Task Rollback(Profile profile, Dictionary<EBodyModelPart, AvailableCustomization> customizations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567C token=0x601567C RVA=0x14CEA20");
    }

    [Token(Token = "0x601567D")]
    [Address(RVA = "0x14CEC90", Offset = "0x14CD690", VA = "0x1814CEC90", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567D token=0x601567D RVA=0x14CEC90");
    }

    [Token(Token = "0x601567E")]
    [Address(RVA = "0x14CEE10", Offset = "0x14CD810", VA = "0x1814CEE10")]
    public CharacterCustomizationScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567E token=0x601567E RVA=0x14CEE10");
    }

    [Token(Token = "0x601567F")]
    [Address(RVA = "0x14CEEE0", Offset = "0x14CD8E0", VA = "0x1814CEEE0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601567F token=0x601567F RVA=0x14CEEE0");
    }

    [Token(Token = "0x6015680")]
    [Address(RVA = "0x14CEF80", Offset = "0x14CD980", VA = "0x1814CEF80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__11_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015680 token=0x6015680 RVA=0x14CEF80");
    }
}
