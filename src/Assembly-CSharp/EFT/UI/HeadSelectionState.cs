// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Arena.UI;
using Il2CppDummyDll;
using PlayerIcons;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20037A9")]
public class HeadSelectionState : EftScreenState
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037AA")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__20 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HeadSelectionState _003C_003E4__this;

        [Token(Token = "0x4011E65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x60155AF")]
        [Address(RVA = "0x14BC6C0", Offset = "0x14BB0C0", VA = "0x1814BC6C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AF token=0x60155AF RVA=0x14BC6C0");
        }

        [Token(Token = "0x60155B0")]
        [Address(RVA = "0x14BCF20", Offset = "0x14BB920", VA = "0x1814BCF20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155B0 token=0x60155B0 RVA=0x14BCF20");
        }
    }

    [Token(Token = "0x4011E59")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private Action<string> m_OnNicknameValueChanged;

    [Token(Token = "0x4011E5A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private Action<string> m_OnNicknameSubmited;

    [Token(Token = "0x4011E5B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AppearanceSelector _appearanceSelector;

    [Token(Token = "0x4011E5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private NicknameField _nicknameField;

    [Token(Token = "0x4011E5D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private CreateProfileOperation.PreliminaryProfileData _profileData;

    [Token(Token = "0x4011E5E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private Dictionary<EPlayerSide, Profile> _previewProfiles;

    [Token(Token = "0x4011E5F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private PlayerIconCreatorMaterialChanger _materialChanger;

    [Token(Token = "0x4011E60")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Profile _previewProfile;

    [Token(Token = "0x4011E61")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private bool _isNicknameBackendValid;

    [Token(Token = "0x170037C4")]
    public override bool ShowNextButtonWhenNotReady
    {
        [Token(Token = "0x601559F")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "21")]
        get
        {
            // Reimplemented token=0x0601559F nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x170037C5")]
    public override string NextButtonDisabledTooltip
    {
        [Token(Token = "0x60155A0")]
        [Address(RVA = "0x14BB3B0", Offset = "0x14B9DB0", VA = "0x1814BB3B0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A0 token=0x60155A0 RVA=0x14BB3B0"); }
    }

    [Token(Token = "0x170037C6")]
    protected override float TransitionDuration
    {
        [Token(Token = "0x60155A1")]
        [Address(RVA = "0x14BB4D0", Offset = "0x14B9ED0", VA = "0x1814BB4D0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A1 token=0x60155A1 RVA=0x14BB4D0"); }
    }

    [Token(Token = "0x1400043F")]
    public event Action<string> OnNicknameValueChanged
    {
        [Token(Token = "0x601559B")]
        [Address(RVA = "0x14BAF30", Offset = "0x14B9930", VA = "0x1814BAF30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601559B token=0x601559B RVA=0x14BAF30"); }
        [Token(Token = "0x601559C")]
        [Address(RVA = "0x14BB050", Offset = "0x14B9A50", VA = "0x1814BB050")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601559C token=0x601559C RVA=0x14BB050"); }
    }

    [Token(Token = "0x14000440")]
    public event Action<string> OnNicknameSubmited
    {
        [Token(Token = "0x601559D")]
        [Address(RVA = "0x14BB170", Offset = "0x14B9B70", VA = "0x1814BB170")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601559D token=0x601559D RVA=0x14BB170"); }
        [Token(Token = "0x601559E")]
        [Address(RVA = "0x14BB290", Offset = "0x14B9C90", VA = "0x1814BB290")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601559E token=0x601559E RVA=0x14BB290"); }
    }

    [Token(Token = "0x60155A2")]
    [Address(RVA = "0x14BB4E0", Offset = "0x14B9EE0", VA = "0x1814BB4E0")]
    public void Init(
        CreateProfileOperation.PreliminaryProfileData profileData,
        Dictionary<EPlayerSide, Profile> profiles,
        PlayerIconCreatorMaterialChanger materialChanger,
        string reservedNickname
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A2 token=0x60155A2 RVA=0x14BB4E0");
    }

    [Token(Token = "0x60155A3")]
    [Address(RVA = "0x14BB9B0", Offset = "0x14BA3B0", VA = "0x1814BB9B0", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__20))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A3 token=0x60155A3 RVA=0x14BB9B0");
    }

    [Token(Token = "0x60155A4")]
    [Address(RVA = "0x14BBB60", Offset = "0x14BA560", VA = "0x1814BBB60", Slot = "27")]
    public override Task HideState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A4 token=0x60155A4 RVA=0x14BBB60");
    }

    [Token(Token = "0x60155A5")]
    [Address(RVA = "0x14BBBC0", Offset = "0x14BA5C0", VA = "0x1814BBBC0")]
    public bool NicknameError(ENicknameError error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A5 token=0x60155A5 RVA=0x14BBBC0");
    }

    [Token(Token = "0x60155A6")]
    [Address(RVA = "0x14BBE20", Offset = "0x14BA820", VA = "0x1814BBE20")]
    public void NicknameForceSubmit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A6 token=0x60155A6 RVA=0x14BBE20");
    }

    [Token(Token = "0x60155A7")]
    [Address(RVA = "0x14BBEC0", Offset = "0x14BA8C0", VA = "0x1814BBEC0")]
    private void HeadSelectedHandler(MongoID headId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A7 token=0x60155A7 RVA=0x14BBEC0");
    }

    [Token(Token = "0x60155A8")]
    [Address(RVA = "0x14BBFE0", Offset = "0x14BA9E0", VA = "0x1814BBFE0")]
    private void VoiceSelectedHandler(MongoID voiceId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A8 token=0x60155A8 RVA=0x14BBFE0");
    }

    [Token(Token = "0x60155A9")]
    [Address(RVA = "0x14BC100", Offset = "0x14BAB00", VA = "0x1814BC100")]
    private void NicknameValueChangeHandler(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155A9 token=0x60155A9 RVA=0x14BC100");
    }

    [Token(Token = "0x60155AA")]
    [Address(RVA = "0x14BC190", Offset = "0x14BAB90", VA = "0x1814BC190")]
    private void UpdateStateReady()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AA token=0x60155AA RVA=0x14BC190");
    }

    [Token(Token = "0x60155AB")]
    [Address(RVA = "0x14BC240", Offset = "0x14BAC40", VA = "0x1814BC240")]
    private void SubmitNicknameHandler(string nickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AB token=0x60155AB RVA=0x14BC240");
    }

    [Token(Token = "0x60155AC")]
    [Address(RVA = "0x14BC2D0", Offset = "0x14BACD0", VA = "0x1814BC2D0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AC token=0x60155AC RVA=0x14BC2D0");
    }

    [Token(Token = "0x60155AD")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    public HeadSelectionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AD token=0x60155AD RVA=0x14BC6A0");
    }

    [Token(Token = "0x60155AE")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155AE token=0x60155AE RVA=0x14BC6B0");
    }
}
