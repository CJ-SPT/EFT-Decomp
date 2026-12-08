// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using PlayerIcons;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20037BA")]
public class SideSelectionState : EftScreenState
{
    [Serializable]
    [Token(Token = "0x20037BB")]
    private class SelectSideNode
    {
        [Token(Token = "0x4011EE2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [SerializeField]
        private Image _icon;

        [Token(Token = "0x4011EE3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [SerializeField]
        private PlayerProfilePreview _preview;

        [Token(Token = "0x4011EE4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [SerializeField]
        private GameObject _description;

        [Token(Token = "0x4011EE5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private Color _iconAOnColor;

        [Token(Token = "0x4011EE6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Color _iconOffColor;

        [Token(Token = "0x4011EE7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private float _selectAnimationTime;

        [Token(Token = "0x4011EE8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
        private float _translationAnimationTime;

        [Token(Token = "0x170037CD")]
        public PlayerProfilePreview Preview
        {
            [Token(Token = "0x601560D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
            get
            {
                // Reimplemented token=0x0601560D nativeRVA=0x765DD0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._preview;
            }
        }

        [Token(Token = "0x170037CE")]
        public EPlayerSide Side
        {
            [Token(Token = "0x601560E")]
            [Address(RVA = "0x14C4770", Offset = "0x14C3170", VA = "0x1814C4770")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601560E token=0x601560E RVA=0x14C4770"); }
        }

        [Token(Token = "0x601560F")]
        [Address(RVA = "0x14C4790", Offset = "0x14C3190", VA = "0x1814C4790")]
        public void Init(Color iconAOnColor, Color iconOffColor, float selectionTime, float translationTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601560F token=0x601560F RVA=0x14C4790");
        }

        [Token(Token = "0x6015610")]
        [Address(RVA = "0x14C47B0", Offset = "0x14C31B0", VA = "0x1814C47B0")]
        public void SetSelected(bool selected, bool immediate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015610 token=0x6015610 RVA=0x14C47B0");
        }

        [Token(Token = "0x6015611")]
        [Address(RVA = "0x14C4C20", Offset = "0x14C3620", VA = "0x1814C4C20")]
        public void SetVisibility(bool visible, bool immediate)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015611 token=0x6015611 RVA=0x14C4C20");
        }

        [Token(Token = "0x6015612")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SelectSideNode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015612 token=0x6015612 RVA=0x6C2000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037BC")]
    [CompilerGenerated]
    private struct _003CChangeState_003Ed__14 : IAsyncStateMachine
    {
        [Token(Token = "0x4011EE9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011EEA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011EEB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SideSelectionState _003C_003E4__this;

        [Token(Token = "0x4011EEC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool enabled;

        [Token(Token = "0x4011EED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015613")]
        [Address(RVA = "0x14C4C80", Offset = "0x14C3680", VA = "0x1814C4C80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015613 token=0x6015613 RVA=0x14C4C80");
        }

        [Token(Token = "0x6015614")]
        [Address(RVA = "0x14C5370", Offset = "0x14C3D70", VA = "0x1814C5370", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015614 token=0x6015614 RVA=0x14C5370");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037BD")]
    [CompilerGenerated]
    private struct _003CHideState_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4011EEE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011EEF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011EF0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SideSelectionState _003C_003E4__this;

        [Token(Token = "0x4011EF1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015615")]
        [Address(RVA = "0x14C53D0", Offset = "0x14C3DD0", VA = "0x1814C53D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015615 token=0x6015615 RVA=0x14C53D0");
        }

        [Token(Token = "0x6015616")]
        [Address(RVA = "0x14C58D0", Offset = "0x14C42D0", VA = "0x1814C58D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015616 token=0x6015616 RVA=0x14C58D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037BE")]
    [CompilerGenerated]
    private struct _003CInitPreview_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4011EF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011EF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011EF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerProfilePreview preview;

        [Token(Token = "0x4011EF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x4011EF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float update;

        [Token(Token = "0x4011EF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public SideSelectionState _003C_003E4__this;

        [Token(Token = "0x4011EF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015617")]
        [Address(RVA = "0x14C5930", Offset = "0x14C4330", VA = "0x1814C5930", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015617 token=0x6015617 RVA=0x14C5930");
        }

        [Token(Token = "0x6015618")]
        [Address(RVA = "0x14C5CD0", Offset = "0x14C46D0", VA = "0x1814C5CD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015618 token=0x6015618 RVA=0x14C5CD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037BF")]
    [CompilerGenerated]
    private struct _003CPrepareAsync_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4011EF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011EFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011EFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SideSelectionState _003C_003E4__this;

        [Token(Token = "0x4011EFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4011EFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6015619")]
        [Address(RVA = "0x14C5D30", Offset = "0x14C4730", VA = "0x1814C5D30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015619 token=0x6015619 RVA=0x14C5D30");
        }

        [Token(Token = "0x601561A")]
        [Address(RVA = "0x14C6A40", Offset = "0x14C5440", VA = "0x1814C6A40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601561A token=0x601561A RVA=0x14C6A40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037C0")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4011EFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011EFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011F00")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SideSelectionState _003C_003E4__this;

        [Token(Token = "0x4011F01")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601561B")]
        [Address(RVA = "0x14C6AA0", Offset = "0x14C54A0", VA = "0x1814C6AA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601561B token=0x601561B RVA=0x14C6AA0");
        }

        [Token(Token = "0x601561C")]
        [Address(RVA = "0x14C71A0", Offset = "0x14C5BA0", VA = "0x1814C71A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601561C token=0x601561C RVA=0x14C71A0");
        }
    }

    [Token(Token = "0x4011EDA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [SerializeField]
    private CanvasGroup _descriptionCanvasGroup;

    [Token(Token = "0x4011EDB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color _selectedIconColor;

    [Token(Token = "0x4011EDC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Color _deselectedIconColor;

    [Token(Token = "0x4011EDD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private List<SelectSideNode> _selectSideNodes;

    [Token(Token = "0x4011EDE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private CreateProfileOperation.PreliminaryProfileData _profileData;

    [Token(Token = "0x4011EDF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Dictionary<EPlayerSide, Profile> _profiles;

    [Token(Token = "0x4011EE0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private PlayerIconCreatorMaterialChanger _materialChanger;

    [Token(Token = "0x4011EE1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private Task _prepareTask;

    [Token(Token = "0x60155FF")]
    [Address(RVA = "0x14C34F0", Offset = "0x14C1EF0", VA = "0x1814C34F0")]
    public void Init(
        CreateProfileOperation.PreliminaryProfileData profileData,
        Dictionary<EPlayerSide, Profile> profiles,
        PlayerIconCreatorMaterialChanger materialChanger
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060155FF token=0x60155FF RVA=0x14C34F0");
    }

    [Token(Token = "0x6015600")]
    [Address(RVA = "0x14C38A0", Offset = "0x14C22A0", VA = "0x1814C38A0")]
    [AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__10))]
    private Task PrepareAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015600 token=0x6015600 RVA=0x14C38A0");
    }

    [Token(Token = "0x6015601")]
    [Address(RVA = "0x14C3A50", Offset = "0x14C2450", VA = "0x1814C3A50")]
    [AsyncStateMachine(typeof(_003CInitPreview_003Ed__11))]
    private Task InitPreview(PlayerProfilePreview preview, Profile profile, float update)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015601 token=0x6015601 RVA=0x14C3A50");
    }

    [Token(Token = "0x6015602")]
    [Address(RVA = "0x14C3CE0", Offset = "0x14C26E0", VA = "0x1814C3CE0", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__12))]
    public override Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015602 token=0x6015602 RVA=0x14C3CE0");
    }

    [Token(Token = "0x6015603")]
    [Address(RVA = "0x14C3E90", Offset = "0x14C2890", VA = "0x1814C3E90", Slot = "27")]
    [AsyncStateMachine(typeof(_003CHideState_003Ed__13))]
    public override Task HideState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015603 token=0x6015603 RVA=0x14C3E90");
    }

    [Token(Token = "0x6015604")]
    [Address(RVA = "0x14C4040", Offset = "0x14C2A40", VA = "0x1814C4040", Slot = "28")]
    [AsyncStateMachine(typeof(_003CChangeState_003Ed__14))]
    protected override Task ChangeState(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015604 token=0x6015604 RVA=0x14C4040");
    }

    [Token(Token = "0x6015605")]
    [Address(RVA = "0x14C4200", Offset = "0x14C2C00", VA = "0x1814C4200")]
    private void SideClicked(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015605 token=0x6015605 RVA=0x14C4200");
    }

    [Token(Token = "0x6015606")]
    [Address(RVA = "0x14C43E0", Offset = "0x14C2DE0", VA = "0x1814C43E0")]
    private void ChangeSelectionActiveness(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015606 token=0x6015606 RVA=0x14C43E0");
    }

    [Token(Token = "0x6015607")]
    [Address(RVA = "0x14C4570", Offset = "0x14C2F70", VA = "0x1814C4570")]
    private bool IsSelectedSide(EPlayerSide side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015607 token=0x6015607 RVA=0x14C4570");
    }

    [Token(Token = "0x6015608")]
    [Address(RVA = "0x14C45A0", Offset = "0x14C2FA0", VA = "0x1814C45A0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015608 token=0x6015608 RVA=0x14C45A0");
    }

    [Token(Token = "0x6015609")]
    [Address(RVA = "0x14BC6A0", Offset = "0x14BB0A0", VA = "0x1814BC6A0")]
    public SideSelectionState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015609 token=0x6015609 RVA=0x14BC6A0");
    }

    [Token(Token = "0x601560A")]
    [Address(RVA = "0x14BC6B0", Offset = "0x14BB0B0", VA = "0x1814BC6B0")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601560A token=0x601560A RVA=0x14BC6B0");
    }

    [Token(Token = "0x601560B")]
    [Address(RVA = "0x14BDD90", Offset = "0x14BC790", VA = "0x1814BDD90")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601560B token=0x601560B RVA=0x14BDD90");
    }

    [Token(Token = "0x601560C")]
    [Address(RVA = "0x14B9690", Offset = "0x14B8090", VA = "0x1814B9690")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__2(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601560C token=0x601560C RVA=0x14B9690");
    }
}
