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
using Comfort.Common;
using EFT.SeasonalPerks;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E82")]
public abstract class CreateProfileOperation : Operation
{
    [Token(Token = "0x2001E83")]
    public sealed class PreliminaryProfileData
    {
        [Token(Token = "0x400B2BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string Nickname;

        [Token(Token = "0x400B2BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string HeadId;

        [Token(Token = "0x400B2BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public string VoiceId;

        [Token(Token = "0x400B2BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public readonly HashSet<MongoID> SelectedPerkIds;

        [Token(Token = "0x400B2C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private EPlayerSide _side;

        [Token(Token = "0x400B2C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        [CompilerGenerated]
        private bool HasSide__BackingField;

        [Token(Token = "0x17001D01")]
        public EPlayerSide Side
        {
            [Token(Token = "0x600C5BA")]
            [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
            get
            {
                // Reimplemented token=0x0600C5BA nativeRVA=0x7C63F0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._side;
            }
            [Token(Token = "0x600C5BB")]
            [Address(RVA = "0xA1E630", Offset = "0xA1D030", VA = "0x180A1E630")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5BB token=0x600C5BB RVA=0xA1E630"); }
        }

        [Token(Token = "0x17001D02")]
        public bool HasSide
        {
            [Token(Token = "0x600C5BC")]
            [Address(RVA = "0xA1E640", Offset = "0xA1D040", VA = "0x180A1E640")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600C5BC nativeRVA=0xA1E640.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HasSide__BackingField;
            }
            [Token(Token = "0x600C5BD")]
            [Address(RVA = "0xA1E650", Offset = "0xA1D050", VA = "0x180A1E650")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600C5BD nativeRVA=0xA1E650.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.HasSide__BackingField = value;
            }
        }

        [Token(Token = "0x600C5BE")]
        [Address(RVA = "0xA1E660", Offset = "0xA1D060", VA = "0x180A1E660")]
        public void SetSelectedPerks(IEnumerable<PersonalPerk> perks)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5BE token=0x600C5BE RVA=0xA1E660");
        }

        [Token(Token = "0x600C5BF")]
        [Address(RVA = "0xA1E910", Offset = "0xA1D310", VA = "0x180A1E910")]
        public PreliminaryProfileData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5BF token=0x600C5BF RVA=0xA1E910");
        }
    }

    [Token(Token = "0x2001E84")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x400B2C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Task<string> reservedNicknameTask;

        [Token(Token = "0x600C5C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C0 token=0x600C5C0 RVA=0x6C2000");
        }

        [Token(Token = "0x600C5C1")]
        [Address(RVA = "0xA1E9D0", Offset = "0xA1D3D0", VA = "0x180A1E9D0")]
        internal void _003CPrepareCharacterCreationScreenAsync_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C1 token=0x600C5C1 RVA=0xA1E9D0");
        }
    }

    [Token(Token = "0x2001E85")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x400B2C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ISideSelectionScreenController sideSelectionScreenController;

        [Token(Token = "0x400B2C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public bool cancelledByBack;

        [Token(Token = "0x600C5C2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C2 token=0x600C5C2 RVA=0x6C2000");
        }

        [Token(Token = "0x600C5C3")]
        [Address(RVA = "0xA1EA50", Offset = "0xA1D450", VA = "0x180A1EA50")]
        internal void _003CShowSideSelectionScreen_003Eg__ShowNextScreen_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C3 token=0x600C5C3 RVA=0xA1EA50");
        }

        [Token(Token = "0x600C5C4")]
        [Address(RVA = "0xA1EB40", Offset = "0xA1D540", VA = "0x180A1EB40")]
        internal void _003CShowSideSelectionScreen_003Eg__NicknameChanged_007C1(string nickname)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C4 token=0x600C5C4 RVA=0xA1EB40");
        }

        [Token(Token = "0x600C5C5")]
        [Address(RVA = "0xA1EC80", Offset = "0xA1D680", VA = "0x180A1EC80")]
        internal void _003CShowSideSelectionScreen_003Eg__BackRequested_007C2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C5 token=0x600C5C5 RVA=0xA1EC80");
        }

        [Token(Token = "0x600C5C6")]
        [Address(RVA = "0xA1EC90", Offset = "0xA1D690", VA = "0x180A1EC90")]
        internal void _003CShowSideSelectionScreen_003Eg__Closed_007C3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C6 token=0x600C5C6 RVA=0xA1EC90");
        }
    }

    [Token(Token = "0x2001E86")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x400B2C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x600C5C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C7 token=0x600C5C7 RVA=0x6C2000");
        }

        [Token(Token = "0x600C5C8")]
        [Address(RVA = "0xA1EEB0", Offset = "0xA1D8B0", VA = "0x180A1EEB0")]
        internal Task _003CReloadProfiles_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C8 token=0x600C5C8 RVA=0xA1EEB0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E87")]
    [CompilerGenerated]
    private struct _003CCompleteCreation_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IResult result;

        [Token(Token = "0x400B2CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C5C9")]
        [Address(RVA = "0xA1EF00", Offset = "0xA1D900", VA = "0x180A1EF00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5C9 token=0x600C5C9 RVA=0xA1EF00");
        }

        [Token(Token = "0x600C5CA")]
        [Address(RVA = "0xA1F3F0", Offset = "0xA1DDF0", VA = "0x180A1F3F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CA token=0x600C5CA RVA=0xA1F3F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E88")]
    [CompilerGenerated]
    private struct _003CCreateProfile_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PreliminaryProfileData preliminaryProfile;

        [Token(Token = "0x400B2D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x400B2D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C5CB")]
        [Address(RVA = "0xA1F450", Offset = "0xA1DE50", VA = "0x180A1F450", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CB token=0x600C5CB RVA=0xA1F450");
        }

        [Token(Token = "0x600C5CC")]
        [Address(RVA = "0xA1FB40", Offset = "0xA1E540", VA = "0x180A1FB40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CC token=0x600C5CC RVA=0xA1FB40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E89")]
    [CompilerGenerated]
    private struct _003CObtainNewCustomizations_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CustomizationSolver _003CcustomizationSolver_003E5__2;

        [Token(Token = "0x400B2D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<AvailableCustomizationsResponse> _003C_003Eu__1;

        [Token(Token = "0x600C5CD")]
        [Address(RVA = "0xA1FBA0", Offset = "0xA1E5A0", VA = "0x180A1FBA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CD token=0x600C5CD RVA=0xA1FBA0");
        }

        [Token(Token = "0x600C5CE")]
        [Address(RVA = "0xA1FF70", Offset = "0xA1E970", VA = "0x180A1FF70", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CE token=0x600C5CE RVA=0xA1FF70");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E8A")]
    [CompilerGenerated]
    private struct _003CPrepareCharacterCreationScreenAsync_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

        [Token(Token = "0x400B2DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool allowCancellation;

        [Token(Token = "0x400B2DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x600C5CF")]
        [Address(RVA = "0xA1FFD0", Offset = "0xA1E9D0", VA = "0x180A1FFD0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5CF token=0x600C5CF RVA=0xA1FFD0");
        }

        [Token(Token = "0x600C5D0")]
        [Address(RVA = "0xA206B0", Offset = "0xA1F0B0", VA = "0x180A206B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D0 token=0x600C5D0 RVA=0xA206B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E8B")]
    [CompilerGenerated]
    private struct _003CRecoverProfile_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B2E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x400B2E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600C5D1")]
        [Address(RVA = "0xA20710", Offset = "0xA1F110", VA = "0x180A20710", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D1 token=0x600C5D1 RVA=0xA20710");
        }

        [Token(Token = "0x600C5D2")]
        [Address(RVA = "0xA20BF0", Offset = "0xA1F5F0", VA = "0x180A20BF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D2 token=0x600C5D2 RVA=0xA20BF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E8C")]
    [CompilerGenerated]
    private struct _003CReloadProfiles_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B2E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

        [Token(Token = "0x400B2EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int generation;

        [Token(Token = "0x400B2EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C5D3")]
        [Address(RVA = "0xA20C50", Offset = "0xA1F650", VA = "0x180A20C50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D3 token=0x600C5D3 RVA=0xA20C50");
        }

        [Token(Token = "0x600C5D4")]
        [Address(RVA = "0xA211F0", Offset = "0xA1FBF0", VA = "0x180A211F0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D4 token=0x600C5D4 RVA=0xA211F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E8D")]
    [CompilerGenerated]
    private struct _003CValidateNicknameAsync_003Ed__17 : IAsyncStateMachine
    {
        [Token(Token = "0x400B2EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B2ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B2EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreateProfileOperation _003C_003E4__this;

        [Token(Token = "0x400B2EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string nickname;

        [Token(Token = "0x400B2F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public ISideSelectionScreenController screenController;

        [Token(Token = "0x400B2F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<ENicknameError> _003C_003Eu__1;

        [Token(Token = "0x600C5D5")]
        [Address(RVA = "0xA21250", Offset = "0xA1FC50", VA = "0x180A21250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D5 token=0x600C5D5 RVA=0xA21250");
        }

        [Token(Token = "0x600C5D6")]
        [Address(RVA = "0xA215E0", Offset = "0xA1FFE0", VA = "0x180A215E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5D6 token=0x600C5D6 RVA=0xA215E0");
        }
    }

    [Token(Token = "0x400B2B3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected static Profile _bearProfile;

    [Token(Token = "0x400B2B4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    protected static Profile _usecProfile;

    [Token(Token = "0x400B2B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly PreliminaryProfileData _preliminaryProfile;

    [Token(Token = "0x400B2B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    protected IEftSession _session;

    [Token(Token = "0x400B2B7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    protected readonly AFKMonitor _afkMonitor;

    [Token(Token = "0x400B2B8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _allowCancellation;

    [Token(Token = "0x400B2B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private string _reservedNickname;

    [Token(Token = "0x400B2BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private bool _creationResultUnknown;

    [Token(Token = "0x400B2BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x61")]
    [CompilerGenerated]
    private bool Cancelled__BackingField;

    [Token(Token = "0x17001D00")]
    public bool Cancelled
    {
        [Token(Token = "0x600C5AA")]
        [Address(RVA = "0xA1CEE0", Offset = "0xA1B8E0", VA = "0x180A1CEE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600C5AA nativeRVA=0xA1CEE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cancelled__BackingField;
        }
        [Token(Token = "0x600C5AB")]
        [Address(RVA = "0xA1CEF0", Offset = "0xA1B8F0", VA = "0x180A1CEF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600C5AB nativeRVA=0xA1CEF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Cancelled__BackingField = value;
        }
    }

    [Token(Token = "0x600C5AC")]
    [Address(RVA = "0xA1CF00", Offset = "0xA1B900", VA = "0x180A1CF00")]
    private void PrepareCharacterCreationScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5AC token=0x600C5AC RVA=0xA1CF00");
    }

    [Token(Token = "0x600C5AD")]
    [Address(RVA = "0xA1CF10", Offset = "0xA1B910", VA = "0x180A1CF10")]
    protected void PrepareCharacterCreationScreen(bool allowCancellation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5AD token=0x600C5AD RVA=0xA1CF10");
    }

    [Token(Token = "0x600C5AE")]
    [Address(RVA = "0xA1D170", Offset = "0xA1BB70", VA = "0x180A1D170")]
    [AsyncStateMachine(typeof(_003CPrepareCharacterCreationScreenAsync_003Ed__15))]
    private Task PrepareCharacterCreationScreenAsync(bool allowCancellation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5AE token=0x600C5AE RVA=0xA1D170");
    }

    [Token(Token = "0x600C5AF")]
    [Address(RVA = "0xA1D340", Offset = "0xA1BD40", VA = "0x180A1D340")]
    private void OnNicknameValidate(string nickname, ISideSelectionScreenController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5AF token=0x600C5AF RVA=0xA1D340");
    }

    [Token(Token = "0x600C5B0")]
    [Address(RVA = "0xA1D470", Offset = "0xA1BE70", VA = "0x180A1D470")]
    [AsyncStateMachine(typeof(_003CValidateNicknameAsync_003Ed__17))]
    private Task ValidateNicknameAsync(string nickname, ISideSelectionScreenController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B0 token=0x600C5B0 RVA=0xA1D470");
    }

    [Token(Token = "0x600C5B1")]
    [Address(RVA = "0xA1D6E0", Offset = "0xA1C0E0", VA = "0x180A1D6E0")]
    protected void ShowSideSelectionScreen(bool allowCancellation, string reservedNickname)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B1 token=0x600C5B1 RVA=0xA1D6E0");
    }

    [Token(Token = "0x600C5B2")]
    protected abstract ISideSelectionScreenController GetSideSelectionScreenController(
        Profile bearProfile,
        Profile usecProfile,
        PreliminaryProfileData profileData,
        IClientSession session,
        bool canCancel,
        string reservedNickname
    );

    [Token(Token = "0x600C5B3")]
    protected abstract ISetNicknameScreenController GetSetNicknameScreenController(string reservedNickname);

    [Token(Token = "0x600C5B4")]
    [Address(RVA = "0xA1DA70", Offset = "0xA1C470", VA = "0x180A1DA70")]
    [AsyncStateMachine(typeof(_003CCreateProfile_003Ed__21))]
    private Task CreateProfile(PreliminaryProfileData preliminaryProfile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B4 token=0x600C5B4 RVA=0xA1DA70");
    }

    [Token(Token = "0x600C5B5")]
    [Address(RVA = "0xA1DC80", Offset = "0xA1C680", VA = "0x180A1DC80")]
    [AsyncStateMachine(typeof(_003CRecoverProfile_003Ed__22))]
    public Task RecoverProfile(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B5 token=0x600C5B5 RVA=0xA1DC80");
    }

    [Token(Token = "0x600C5B6")]
    [Address(RVA = "0xA1DE90", Offset = "0xA1C890", VA = "0x180A1DE90")]
    [AsyncStateMachine(typeof(_003CReloadProfiles_003Ed__23))]
    private Task ReloadProfiles(int generation, CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B6 token=0x600C5B6 RVA=0xA1DE90");
    }

    [Token(Token = "0x600C5B7")]
    [Address(RVA = "0xA1E0C0", Offset = "0xA1CAC0", VA = "0x180A1E0C0")]
    [AsyncStateMachine(typeof(_003CCompleteCreation_003Ed__24))]
    private Task CompleteCreation(IResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B7 token=0x600C5B7 RVA=0xA1E0C0");
    }

    [Token(Token = "0x600C5B8")]
    [Address(RVA = "0xA1E2C0", Offset = "0xA1CCC0", VA = "0x180A1E2C0")]
    [AsyncStateMachine(typeof(_003CObtainNewCustomizations_003Ed__25))]
    private Task ObtainNewCustomizations()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B8 token=0x600C5B8 RVA=0xA1E2C0");
    }

    [Token(Token = "0x600C5B9")]
    [Address(RVA = "0xA1E470", Offset = "0xA1CE70", VA = "0x180A1E470")]
    protected CreateProfileOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C5B9 token=0x600C5B9 RVA=0xA1E470");
    }
}
