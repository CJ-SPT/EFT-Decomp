// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Achievements;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.Quests;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200212C")]
public sealed class HideoutPlayerOwner : EftGamePlayerOwner
{
    [Token(Token = "0x200212D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass81_0
    {
        [Token(Token = "0x400C003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutPlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action exitAction;

        [Token(Token = "0x600D6D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass81_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D9 token=0x600D6D9 RVA=0x6C2000");
        }

        [Token(Token = "0x600D6DA")]
        [Address(RVA = "0xB84120", Offset = "0xB82B20", VA = "0x180B84120")]
        internal void _003CShowInventoryScreen_003Eg__InventoryScreenExitAction_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DA token=0x600D6DA RVA=0xB84120");
        }
    }

    [Token(Token = "0x200212E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass82_0
    {
        [Token(Token = "0x400C005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutPlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action exitAction;

        [Token(Token = "0x600D6DB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass82_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DB token=0x600D6DB RVA=0x6C2000");
        }

        [Token(Token = "0x600D6DC")]
        [Address(RVA = "0xB84120", Offset = "0xB82B20", VA = "0x180B84120")]
        internal void _003CShowAreaItemsTransferScreen_003Eg__TransferScreenExitAction_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DC token=0x600D6DC RVA=0xB84120");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200212F")]
    [CompilerGenerated]
    private struct _003CExitShootingRange_003Ed__65 : IAsyncStateMachine
    {
        [Token(Token = "0x400C007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C00A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x400C00B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600D6DD")]
        [Address(RVA = "0xB84170", Offset = "0xB82B70", VA = "0x180B84170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DD token=0x600D6DD RVA=0xB84170");
        }

        [Token(Token = "0x600D6DE")]
        [Address(RVA = "0xB84500", Offset = "0xB82F00", VA = "0x180B84500", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DE token=0x600D6DE RVA=0xB84500");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002130")]
    [CompilerGenerated]
    private struct _003CSetShootingRangeStatus_003Ed__86 : IAsyncStateMachine
    {
        [Token(Token = "0x400C00C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400C00D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400C00E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutPlayerOwner _003C_003E4__this;

        [Token(Token = "0x400C00F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool status;

        [Token(Token = "0x400C010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x29")]
        public bool forced;

        [Token(Token = "0x400C011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600D6DF")]
        [Address(RVA = "0xB84560", Offset = "0xB82F60", VA = "0x180B84560", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6DF token=0x600D6DF RVA=0xB84560");
        }

        [Token(Token = "0x600D6E0")]
        [Address(RVA = "0xB84CD0", Offset = "0xB836D0", VA = "0x180B84CD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6E0 token=0x600D6E0 RVA=0xB84CD0");
        }
    }

    [Token(Token = "0x400BFEC")]
    private const int ROTATION_CLAMP = 50;

    [Token(Token = "0x400BFED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private Action<bool> m_OnShootingRangeStatusChange;

    [Token(Token = "0x400BFEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [CompilerGenerated]
    private Action<HideoutArea> m_OnSelectArea;

    [Token(Token = "0x400BFEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [CompilerGenerated]
    private Action<EHideoutAreaSpecialAction, AreaData> m_OnSpecialAreaActionSelection;

    [Token(Token = "0x400BFF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [CompilerGenerated]
    private Action<EHideoutAreaSpecialAction, AreaData> m_OnSpecialAreaActionExit;

    [Token(Token = "0x400BFF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [CompilerGenerated]
    private Action m_OnToggleInfoIcons;

    [Token(Token = "0x400BFF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private bool _flashlightBlock;

    [Token(Token = "0x400BFF3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private IHandsInputTranslator _dummyHandsInputTranslator;

    [Token(Token = "0x400BFF4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private IPlayerInputTranslator _dummyInputTranslator;

    [Token(Token = "0x400BFF5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    private bool _firstState;

    [Token(Token = "0x400BFF6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A4")]
    private readonly Vector3 _unseenPlayerPosition;

    [Token(Token = "0x400BFF7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    private Vector3 _backupPlayerPosition;

    [Token(Token = "0x400BFF8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1BC")]
    private Quaternion _backupPlayerRotation;

    [Token(Token = "0x400BFF9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1CC")]
    private Vector3 _startPlayerPosition;

    [Token(Token = "0x400BFFA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private Quaternion _startPlayerRotation;

    [Token(Token = "0x400BFFB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private RuntimeAnimatorController _backupAnimatorController;

    [Token(Token = "0x400BFFC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
    [CompilerGenerated]
    private bool FirstPersonMode__BackingField;

    [Token(Token = "0x400BFFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
    [CompilerGenerated]
    private HideoutPlayer HideoutPlayer__BackingField;

    [Token(Token = "0x400BFFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x200")]
    [CompilerGenerated]
    private bool InShootingRange__BackingField;

    [Token(Token = "0x400BFFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x201")]
    [CompilerGenerated]
    private bool FlashLightState__BackingField;

    [Token(Token = "0x400C000")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x208")]
    [CompilerGenerated]
    private HideoutArea HideoutArea__BackingField;

    [Token(Token = "0x400C001")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x210")]
    [CompilerGenerated]
    private bool IsGuest__BackingField;

    [Token(Token = "0x400C002")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    [CompilerGenerated]
    private string HideoutOwnerAccountId__BackingField;

    [Token(Token = "0x17001EC5")]
    public bool FirstPersonMode
    {
        [Token(Token = "0x600D6A1")]
        [Address(RVA = "0xB80B60", Offset = "0xB7F560", VA = "0x180B80B60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6A1 nativeRVA=0xB80B60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FirstPersonMode__BackingField;
        }
        [Token(Token = "0x600D6A2")]
        [Address(RVA = "0xB80B70", Offset = "0xB7F570", VA = "0x180B80B70")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D6A2 nativeRVA=0xB80B70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FirstPersonMode__BackingField = value;
        }
    }

    [Token(Token = "0x17001EC6")]
    public HideoutPlayer HideoutPlayer
    {
        [Token(Token = "0x600D6A3")]
        [Address(RVA = "0x809E40", Offset = "0x808840", VA = "0x180809E40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6A3 nativeRVA=0x809E40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideoutPlayer__BackingField;
        }
        [Token(Token = "0x600D6A4")]
        [Address(RVA = "0x809E50", Offset = "0x808850", VA = "0x180809E50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6A4 token=0x600D6A4 RVA=0x809E50"); }
    }

    [Token(Token = "0x17001EC7")]
    public bool InShootingRange
    {
        [Token(Token = "0x600D6A5")]
        [Address(RVA = "0xB80B80", Offset = "0xB7F580", VA = "0x180B80B80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6A5 nativeRVA=0xB80B80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InShootingRange__BackingField;
        }
        [Token(Token = "0x600D6A6")]
        [Address(RVA = "0xB80B90", Offset = "0xB7F590", VA = "0x180B80B90")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D6A6 nativeRVA=0xB80B90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InShootingRange__BackingField = value;
        }
    }

    [Token(Token = "0x17001EC8")]
    public bool AvailableForInteractions
    {
        [Token(Token = "0x600D6A7")]
        [Address(RVA = "0xB80BA0", Offset = "0xB7F5A0", VA = "0x180B80BA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6A7 token=0x600D6A7 RVA=0xB80BA0"); }
    }

    [Token(Token = "0x17001EC9")]
    public bool FlashLightState
    {
        [Token(Token = "0x600D6A8")]
        [Address(RVA = "0xB80BE0", Offset = "0xB7F5E0", VA = "0x180B80BE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6A8 nativeRVA=0xB80BE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FlashLightState__BackingField;
        }
        [Token(Token = "0x600D6A9")]
        [Address(RVA = "0xB80BF0", Offset = "0xB7F5F0", VA = "0x180B80BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D6A9 nativeRVA=0xB80BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FlashLightState__BackingField = value;
        }
    }

    [Token(Token = "0x17001ECA")]
    public HideoutArea HideoutArea
    {
        [Token(Token = "0x600D6AA")]
        [Address(RVA = "0x809F20", Offset = "0x808920", VA = "0x180809F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6AA nativeRVA=0x809F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideoutArea__BackingField;
        }
        [Token(Token = "0x600D6AB")]
        [Address(RVA = "0x809F30", Offset = "0x808930", VA = "0x180809F30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6AB token=0x600D6AB RVA=0x809F30"); }
    }

    [Token(Token = "0x17001ECB")]
    protected override bool SetItemInHandsImmediately
    {
        [Token(Token = "0x600D6AC")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
        get
        {
            // Reimplemented token=0x0600D6AC nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17001ECC")]
    public bool IsGuest
    {
        [Token(Token = "0x600D6AD")]
        [Address(RVA = "0xB80C00", Offset = "0xB7F600", VA = "0x180B80C00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6AD nativeRVA=0xB80C00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsGuest__BackingField;
        }
        [Token(Token = "0x600D6AE")]
        [Address(RVA = "0xB80C10", Offset = "0xB7F610", VA = "0x180B80C10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600D6AE nativeRVA=0xB80C10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsGuest__BackingField = value;
        }
    }

    [Token(Token = "0x17001ECD")]
    public string HideoutOwnerAccountId
    {
        [Token(Token = "0x600D6AF")]
        [Address(RVA = "0x80A000", Offset = "0x808A00", VA = "0x18080A000")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600D6AF nativeRVA=0x80A000.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HideoutOwnerAccountId__BackingField;
        }
        [Token(Token = "0x600D6B0")]
        [Address(RVA = "0x80A010", Offset = "0x808A10", VA = "0x18080A010")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B0 token=0x600D6B0 RVA=0x80A010"); }
    }

    [Token(Token = "0x17001ECE")]
    public override IPlayerInputTranslator PlayerInputTranslator
    {
        [Token(Token = "0x600D6B1")]
        [Address(RVA = "0xB80C20", Offset = "0xB7F620", VA = "0x180B80C20", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B1 token=0x600D6B1 RVA=0xB80C20"); }
        [Token(Token = "0x600D6B2")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B2 token=0x600D6B2 RVA=0x7229E0"); }
    }

    [Token(Token = "0x17001ECF")]
    public override IHandsInputTranslator HandsInputTranslator
    {
        [Token(Token = "0x600D6B3")]
        [Address(RVA = "0xB80C40", Offset = "0xB7F640", VA = "0x180B80C40", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B3 token=0x600D6B3 RVA=0xB80C40"); }
        [Token(Token = "0x600D6B4")]
        [Address(RVA = "0xB71D80", Offset = "0xB70780", VA = "0x180B71D80", Slot = "17")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B4 token=0x600D6B4 RVA=0xB71D80"); }
    }

    [Token(Token = "0x14000270")]
    public event Action<bool> OnShootingRangeStatusChange
    {
        [Token(Token = "0x600D697")]
        [Address(RVA = "0xB80060", Offset = "0xB7EA60", VA = "0x180B80060")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D697 token=0x600D697 RVA=0xB80060"); }
        [Token(Token = "0x600D698")]
        [Address(RVA = "0xB80180", Offset = "0xB7EB80", VA = "0x180B80180")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D698 token=0x600D698 RVA=0xB80180"); }
    }

    [Token(Token = "0x14000271")]
    public event Action<HideoutArea> OnSelectArea
    {
        [Token(Token = "0x600D699")]
        [Address(RVA = "0xB802A0", Offset = "0xB7ECA0", VA = "0x180B802A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D699 token=0x600D699 RVA=0xB802A0"); }
        [Token(Token = "0x600D69A")]
        [Address(RVA = "0xB803C0", Offset = "0xB7EDC0", VA = "0x180B803C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69A token=0x600D69A RVA=0xB803C0"); }
    }

    [Token(Token = "0x14000272")]
    public event Action<EHideoutAreaSpecialAction, AreaData> OnSpecialAreaActionSelection
    {
        [Token(Token = "0x600D69B")]
        [Address(RVA = "0xB804E0", Offset = "0xB7EEE0", VA = "0x180B804E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69B token=0x600D69B RVA=0xB804E0"); }
        [Token(Token = "0x600D69C")]
        [Address(RVA = "0xB80600", Offset = "0xB7F000", VA = "0x180B80600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69C token=0x600D69C RVA=0xB80600"); }
    }

    [Token(Token = "0x14000273")]
    public event Action<EHideoutAreaSpecialAction, AreaData> OnSpecialAreaActionExit
    {
        [Token(Token = "0x600D69D")]
        [Address(RVA = "0xB80720", Offset = "0xB7F120", VA = "0x180B80720")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69D token=0x600D69D RVA=0xB80720"); }
        [Token(Token = "0x600D69E")]
        [Address(RVA = "0xB80840", Offset = "0xB7F240", VA = "0x180B80840")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69E token=0x600D69E RVA=0xB80840"); }
    }

    [Token(Token = "0x14000274")]
    public event Action OnToggleInfoIcons
    {
        [Token(Token = "0x600D69F")]
        [Address(RVA = "0xB80960", Offset = "0xB7F360", VA = "0x180B80960")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D69F token=0x600D69F RVA=0xB80960"); }
        [Token(Token = "0x600D6A0")]
        [Address(RVA = "0xB80A60", Offset = "0xB7F460", VA = "0x180B80A60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6A0 token=0x600D6A0 RVA=0xB80A60"); }
    }

    [Token(Token = "0x600D6B5")]
    [Address(RVA = "0xB80C60", Offset = "0xB7F660", VA = "0x180B80C60")]
    public void EnterShootingRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B5 token=0x600D6B5 RVA=0xB80C60");
    }

    [Token(Token = "0x600D6B6")]
    [Address(RVA = "0xB80DB0", Offset = "0xB7F7B0", VA = "0x180B80DB0")]
    [AsyncStateMachine(typeof(_003CExitShootingRange_003Ed__65))]
    public Task ExitShootingRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B6 token=0x600D6B6 RVA=0xB80DB0");
    }

    [Token(Token = "0x600D6B7")]
    [Address(RVA = "0xB80F60", Offset = "0xB7F960", VA = "0x180B80F60")]
    public void SetPointOfView(bool firstPerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B7 token=0x600D6B7 RVA=0xB80F60");
    }

    [Token(Token = "0x600D6B8")]
    [Address(RVA = "0xB81770", Offset = "0xB80170", VA = "0x180B81770")]
    public void HidePlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B8 token=0x600D6B8 RVA=0xB81770");
    }

    [Token(Token = "0x600D6B9")]
    [Address(RVA = "0xB81840", Offset = "0xB80240", VA = "0x180B81840")]
    public void DecidePatrolStatus(bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6B9 token=0x600D6B9 RVA=0xB81840");
    }

    [Token(Token = "0x600D6BA")]
    [Address(RVA = "0xB818F0", Offset = "0xB802F0", VA = "0x180B818F0")]
    public void SelectArea(HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BA token=0x600D6BA RVA=0xB818F0");
    }

    [Token(Token = "0x600D6BB")]
    [Address(RVA = "0xB81910", Offset = "0xB80310", VA = "0x180B81910")]
    public void SelectSpecialAreaAction([CanBeNull] AreaData areaData, EHideoutAreaSpecialAction specialAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BB token=0x600D6BB RVA=0xB81910");
    }

    [Token(Token = "0x600D6BC")]
    [Address(RVA = "0xB81940", Offset = "0xB80340", VA = "0x180B81940")]
    public void ExitSpecialAreaAction([CanBeNull] AreaData areaData, EHideoutAreaSpecialAction qte)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BC token=0x600D6BC RVA=0xB81940");
    }

    [Token(Token = "0x600D6BD")]
    [Address(RVA = "0xB81970", Offset = "0xB80370", VA = "0x180B81970")]
    public void HideoutAreaInteraction([CanBeNull] HideoutArea area, bool inSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BD token=0x600D6BD RVA=0xB81970");
    }

    [Token(Token = "0x600D6BE")]
    [Address(RVA = "0xB81B40", Offset = "0xB80540", VA = "0x180B81B40", Slot = "20")]
    internal override void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BE token=0x600D6BE RVA=0xB81B40");
    }

    [Token(Token = "0x600D6BF")]
    [Address(RVA = "0xB81B50", Offset = "0xB80550", VA = "0x180B81B50", Slot = "39")]
    protected override void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6BF token=0x600D6BF RVA=0xB81B50");
    }

    [Token(Token = "0x600D6C0")]
    [Address(RVA = "0xB81D20", Offset = "0xB80720", VA = "0x180B81D20", Slot = "22")]
    protected override void CreateInputTranslators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C0 token=0x600D6C0 RVA=0xB81D20");
    }

    [Token(Token = "0x600D6C1")]
    [Address(RVA = "0xB81E40", Offset = "0xB80840", VA = "0x180B81E40", Slot = "40")]
    protected override void InitBattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C1 token=0x600D6C1 RVA=0xB81E40");
    }

    [Token(Token = "0x600D6C2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "41")]
    protected override void ShowBattleUIScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C2 token=0x600D6C2 RVA=0x6C2000");
    }

    [Token(Token = "0x600D6C3")]
    [Address(RVA = "0xB81F50", Offset = "0xB80950", VA = "0x180B81F50", Slot = "47")]
    protected override void InteractionsChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C3 token=0x600D6C3 RVA=0xB81F50");
    }

    [Token(Token = "0x600D6C4")]
    [Address(RVA = "0xB82000", Offset = "0xB80A00", VA = "0x180B82000", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C4 token=0x600D6C4 RVA=0xB82000");
    }

    [Token(Token = "0x600D6C5")]
    [Address(RVA = "0xB821A0", Offset = "0xB80BA0", VA = "0x180B821A0", Slot = "43")]
    protected override bool TranslateInventoryScreenInput(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C5 token=0x600D6C5 RVA=0xB821A0");
    }

    [Token(Token = "0x600D6C6")]
    [Address(RVA = "0xB82310", Offset = "0xB80D10", VA = "0x180B82310", Slot = "48")]
    protected override void ShowInventoryScreen(
        Action exitAction,
        IHealthController healthController,
        InventoryController controller,
        QuestController questController,
        AchievementsController achievementsController,
        PrestigeController prestigeController,
        CompoundItem lootItem,
        EInventoryTab tab,
        bool showAsGridContent = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C6 token=0x600D6C6 RVA=0xB82310");
    }

    [Token(Token = "0x600D6C7")]
    [Address(RVA = "0xB824C0", Offset = "0xB80EC0", VA = "0x180B824C0")]
    public void ShowAreaItemsTransferScreen(EAreaType areaType, Action exitAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C7 token=0x600D6C7 RVA=0xB824C0");
    }

    [Token(Token = "0x600D6C8")]
    [Address(RVA = "0xB82670", Offset = "0xB81070", VA = "0x180B82670", Slot = "44")]
    protected override bool TranslateExitScreenInput(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C8 token=0x600D6C8 RVA=0xB82670");
    }

    [Token(Token = "0x600D6C9")]
    [Address(RVA = "0xB82950", Offset = "0xB81350", VA = "0x180B82950", Slot = "21")]
    protected override IPlayerInputTranslator PlayerInputTranslatorFactory(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6C9 token=0x600D6C9 RVA=0xB82950");
    }

    [Token(Token = "0x600D6CA")]
    [Address(RVA = "0xB829B0", Offset = "0xB813B0", VA = "0x180B829B0", Slot = "30")]
    protected override IHandsInputTranslator GrenadeInputTranslatorFactory(IGrenadeController grenadeController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CA token=0x600D6CA RVA=0xB829B0");
    }

    [Token(Token = "0x600D6CB")]
    [Address(RVA = "0xB82A40", Offset = "0xB81440", VA = "0x180B82A40")]
    [AsyncStateMachine(typeof(_003CSetShootingRangeStatus_003Ed__86))]
    private Task SetShootingRangeStatus(bool status, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CB token=0x600D6CB RVA=0xB82A40");
    }

    [Token(Token = "0x600D6CC")]
    [Address(RVA = "0xB82C10", Offset = "0xB81610", VA = "0x180B82C10")]
    private void ToggleCameraFlashlight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CC token=0x600D6CC RVA=0xB82C10");
    }

    [Token(Token = "0x600D6CD")]
    [Address(RVA = "0xB82C90", Offset = "0xB81690", VA = "0x180B82C90")]
    private void UpdateFlashlightState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CD token=0x600D6CD RVA=0xB82C90");
    }

    [Token(Token = "0x600D6CE")]
    [Address(RVA = "0xB82D50", Offset = "0xB81750", VA = "0x180B82D50")]
    private bool FlashlightAvailable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CE token=0x600D6CE RVA=0xB82D50");
    }

    [Token(Token = "0x600D6CF")]
    [Address(RVA = "0xB82D70", Offset = "0xB81770", VA = "0x180B82D70")]
    private void HideSkinsForGym(bool hide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6CF token=0x600D6CF RVA=0xB82D70");
    }

    [Token(Token = "0x600D6D0")]
    [Address(RVA = "0xB83010", Offset = "0xB81A10", VA = "0x180B83010")]
    public void PrepareWorkout(
        RuntimeAnimatorController animatorController,
        Vector3 playerPosition,
        Vector3 playerRotation,
        Transform lDumbbell,
        Transform rDumbbell,
        QteHandleData.PropsData leftDumbbellData,
        QteHandleData.PropsData rightDumbbellData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D0 token=0x600D6D0 RVA=0xB83010");
    }

    [Token(Token = "0x600D6D1")]
    [Address(RVA = "0xB833E0", Offset = "0xB81DE0", VA = "0x180B833E0")]
    public void StopWorkout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D1 token=0x600D6D1 RVA=0xB833E0");
    }

    [Token(Token = "0x600D6D2")]
    [Address(RVA = "0xB83830", Offset = "0xB82230", VA = "0x180B83830")]
    public void ResetBackupPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D2 token=0x600D6D2 RVA=0xB83830");
    }

    [Token(Token = "0x600D6D3")]
    [Address(RVA = "0xB83B00", Offset = "0xB82500", VA = "0x180B83B00")]
    public void SetBackupPositionAndRotation(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D3 token=0x600D6D3 RVA=0xB83B00");
    }

    [Token(Token = "0x600D6D4")]
    [Address(RVA = "0xB83DC0", Offset = "0xB827C0", VA = "0x180B83DC0")]
    public (Vector3, Quaternion) GetBackupPositionAndRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D4 token=0x600D6D4 RVA=0xB83DC0");
    }

    [Token(Token = "0x600D6D5")]
    [Address(RVA = "0xB83E20", Offset = "0xB82820", VA = "0x180B83E20")]
    public void SetGuest(bool isGuest, string ownerAccountId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D5 token=0x600D6D5 RVA=0xB83E20");
    }

    [Token(Token = "0x600D6D6")]
    [Address(RVA = "0xB83E80", Offset = "0xB82880", VA = "0x180B83E80")]
    public HideoutPlayerOwner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D6 token=0x600D6D6 RVA=0xB83E80");
    }

    [Token(Token = "0x600D6D7")]
    [Address(RVA = "0xB83EF0", Offset = "0xB828F0", VA = "0x180B83EF0")]
    [CompilerGenerated]
    private void _003CTranslateInventoryScreenInput_003Eb__80_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D7 token=0x600D6D7 RVA=0xB83EF0");
    }

    [Token(Token = "0x600D6D8")]
    [Address(RVA = "0xB83F20", Offset = "0xB82920", VA = "0x180B83F20")]
    [CompilerGenerated]
    internal static void _003CPrepareWorkout_003Eg__SetupDumbbell_007C91_0(
        Transform dumbbell,
        Transform parent,
        QteHandleData.PropsData transformData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D6D8 token=0x600D6D8 RVA=0xB83F20");
    }
}
