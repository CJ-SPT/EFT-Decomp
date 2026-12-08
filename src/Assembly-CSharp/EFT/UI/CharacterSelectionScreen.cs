// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.SeasonalPerks;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003710")]
public sealed class CharacterSelectionScreen
    : EftScreen<CharacterSelectionScreen.CharacterSelectionScreenController, CharacterSelectionScreen>
{
    [Token(Token = "0x2003711")]
    public readonly struct CharacterSelectionResult
    {
        [Token(Token = "0x4011A22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly EGameMode GameMode;

        [Token(Token = "0x4011A23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly CharacterSelectionProfileData ProfileData;

        [Token(Token = "0x4011A24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public readonly bool Cancelled;

        [Token(Token = "0x601519E")]
        [Address(RVA = "0x146E400", Offset = "0x146CE00", VA = "0x18146E400")]
        public CharacterSelectionResult(EGameMode gameMode, CharacterSelectionProfileData profileData, bool cancelled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601519E token=0x601519E RVA=0x146E400");
        }
    }

    [Token(Token = "0x2003712")]
    public sealed class CharacterSelectionScreenController
        : EftScreenManager.EftScreenController<CharacterSelectionScreenController, CharacterSelectionScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003713")]
        [CompilerGenerated]
        private struct _003CBackAsync_003Ed__51 : IAsyncStateMachine
        {
            [Token(Token = "0x4011A2E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011A2F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4011A30")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CharacterSelectionScreenController _003C_003E4__this;

            [Token(Token = "0x4011A31")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x60151BF")]
            [Address(RVA = "0x146F5B0", Offset = "0x146DFB0", VA = "0x18146F5B0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BF token=0x60151BF RVA=0x146F5B0");
            }

            [Token(Token = "0x60151C0")]
            [Address(RVA = "0x146FAF0", Offset = "0x146E4F0", VA = "0x18146FAF0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C0 token=0x60151C0 RVA=0x146FAF0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003714")]
        [CompilerGenerated]
        private struct _003CSubmitAsync_003Ed__53 : IAsyncStateMachine
        {
            [Token(Token = "0x4011A32")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4011A33")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4011A34")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public CharacterSelectionProfileData profileData;

            [Token(Token = "0x4011A35")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public CharacterSelectionScreenController _003C_003E4__this;

            [Token(Token = "0x4011A36")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public EGameMode gameMode;

            [Token(Token = "0x4011A37")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x60151C1")]
            [Address(RVA = "0x146FB50", Offset = "0x146E550", VA = "0x18146FB50", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C1 token=0x60151C1 RVA=0x146FB50");
            }

            [Token(Token = "0x60151C2")]
            [Address(RVA = "0x146FF10", Offset = "0x146E910", VA = "0x18146FF10", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C2 token=0x60151C2 RVA=0x146FF10");
            }
        }

        [Token(Token = "0x4011A25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly bool StartupFlow__BackingField;

        [Token(Token = "0x4011A26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
        [CompilerGenerated]
        private readonly bool CanGoBack__BackingField;

        [Token(Token = "0x4011A27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private readonly string ProfileId__BackingField;

        [Token(Token = "0x4011A28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private readonly EGameMode? CurrentGameMode__BackingField;

        [Token(Token = "0x4011A29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        private readonly TaskCompletionSource<CharacterSelectionResult> _completion;

        [Token(Token = "0x4011A2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        [CompilerGenerated]
        private CharacterSelectionDataResponse Data__BackingField;

        [Token(Token = "0x4011A2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        [CompilerGenerated]
        private readonly SeasonalPerksData SeasonalPerks__BackingField;

        [Token(Token = "0x4011A2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        [CompilerGenerated]
        private readonly ExtensionsSettings ExpansionsSettings__BackingField;

        [Token(Token = "0x4011A2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        [CompilerGenerated]
        private bool Reloading__BackingField;

        [Token(Token = "0x17003741")]
        public bool StartupFlow
        {
            [Token(Token = "0x601519F")]
            [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0601519F nativeRVA=0xC20910.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.StartupFlow__BackingField;
            }
        }

        [Token(Token = "0x17003742")]
        public bool CanGoBack
        {
            [Token(Token = "0x60151A0")]
            [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151A0 nativeRVA=0xBFC750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.CanGoBack__BackingField;
            }
        }

        [Token(Token = "0x17003743")]
        public string ProfileId
        {
            [Token(Token = "0x60151A1")]
            [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151A1 nativeRVA=0x7227C0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ProfileId__BackingField;
            }
        }

        [Token(Token = "0x17003744")]
        public EGameMode? CurrentGameMode
        {
            [Token(Token = "0x60151A2")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            [CompilerGenerated]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A2 token=0x60151A2 RVA=0x722830"); }
        }

        [Token(Token = "0x17003745")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60151A3")]
            [Address(RVA = "0xB5BCB0", Offset = "0xB5A6B0", VA = "0x180B5BCB0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A3 token=0x60151A3 RVA=0xB5BCB0"); }
        }

        [Token(Token = "0x17003746")]
        public override bool KeyScreen
        {
            [Token(Token = "0x60151A4")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x060151A4 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003747")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x60151A5")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "40")]
            get
            {
                // Reimplemented token=0x060151A5 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003748")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x60151A6")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A6 token=0x60151A6 RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17003749")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60151A7")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A7 token=0x60151A7 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700374A")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60151A8")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A8 token=0x60151A8 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700374B")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x60151A9")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151A9 token=0x60151A9 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700374C")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x60151AA")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151AA token=0x60151AA RVA=0x90B070"); }
        }

        [Token(Token = "0x1700374D")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x60151AB")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151AB token=0x60151AB RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700374E")]
        public CharacterSelectionDataResponse Data
        {
            [Token(Token = "0x60151AC")]
            [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151AC nativeRVA=0x722900.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Data__BackingField;
            }
            [Token(Token = "0x60151AD")]
            [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
            [CompilerGenerated]
            private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151AD token=0x60151AD RVA=0x722910"); }
        }

        [Token(Token = "0x1700374F")]
        public SeasonalPerksData SeasonalPerks
        {
            [Token(Token = "0x60151AE")]
            [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151AE nativeRVA=0x702D60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.SeasonalPerks__BackingField;
            }
        }

        [Token(Token = "0x17003750")]
        public ExtensionsSettings ExpansionsSettings
        {
            [Token(Token = "0x60151AF")]
            [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151AF nativeRVA=0x7229D0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.ExpansionsSettings__BackingField;
            }
        }

        [Token(Token = "0x17003751")]
        public Task<CharacterSelectionResult> CompletionTask
        {
            [Token(Token = "0x60151B0")]
            [Address(RVA = "0x146E460", Offset = "0x146CE60", VA = "0x18146E460")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B0 token=0x60151B0 RVA=0x146E460"); }
        }

        [Token(Token = "0x17003752")]
        public bool Reloading
        {
            [Token(Token = "0x60151B1")]
            [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x060151B1 nativeRVA=0xD53260.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Reloading__BackingField;
            }
            [Token(Token = "0x60151B2")]
            [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x060151B2 nativeRVA=0xDC1FC0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.Reloading__BackingField = value;
            }
        }

        [Token(Token = "0x17003753")]
        public bool AwaitingSelection
        {
            [Token(Token = "0x60151B3")]
            [Address(RVA = "0x146E4B0", Offset = "0x146CEB0", VA = "0x18146E4B0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B3 token=0x60151B3 RVA=0x146E4B0"); }
        }

        [Token(Token = "0x60151B4")]
        [Address(RVA = "0x146E560", Offset = "0x146CF60", VA = "0x18146E560")]
        public CharacterSelectionScreenController(
            CharacterSelectionDataResponse data,
            bool startupFlow,
            string profileId,
            EGameMode? currentGameMode,
            [Optional] SeasonalPerksData seasonalPerks,
            [Optional] ExtensionsSettings expansionsSettings,
            bool canGoBack = false
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B4 token=0x60151B4 RVA=0x146E560");
        }

        [Token(Token = "0x60151B5")]
        [Address(RVA = "0x146E900", Offset = "0x146D300", VA = "0x18146E900")]
        public void Back()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B5 token=0x60151B5 RVA=0x146E900");
        }

        [Token(Token = "0x60151B6")]
        [Address(RVA = "0x146EB40", Offset = "0x146D540", VA = "0x18146EB40")]
        [AsyncStateMachine(typeof(_003CBackAsync_003Ed__51))]
        private Task BackAsync()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B6 token=0x60151B6 RVA=0x146EB40");
        }

        [Token(Token = "0x60151B7")]
        [Address(RVA = "0x146ECF0", Offset = "0x146D6F0", VA = "0x18146ECF0")]
        public void Submit(EGameMode gameMode, CharacterSelectionProfileData profileData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B7 token=0x60151B7 RVA=0x146ECF0");
        }

        [Token(Token = "0x60151B8")]
        [Address(RVA = "0x146EDC0", Offset = "0x146D7C0", VA = "0x18146EDC0")]
        [AsyncStateMachine(typeof(_003CSubmitAsync_003Ed__53))]
        private Task SubmitAsync(EGameMode gameMode, CharacterSelectionProfileData profileData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B8 token=0x60151B8 RVA=0x146EDC0");
        }

        [Token(Token = "0x60151B9")]
        [Address(RVA = "0x146EFE0", Offset = "0x146D9E0", VA = "0x18146EFE0")]
        public void OpenSeasonIntro()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151B9 token=0x60151B9 RVA=0x146EFE0");
        }

        [Token(Token = "0x60151BA")]
        [Address(RVA = "0x146F080", Offset = "0x146DA80", VA = "0x18146F080")]
        public void OpenShop(EGameMode gameMode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BA token=0x60151BA RVA=0x146F080");
        }

        [Token(Token = "0x60151BB")]
        [Address(RVA = "0x146F270", Offset = "0x146DC70", VA = "0x18146F270")]
        public void SetReloading(bool reloading)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BB token=0x60151BB RVA=0x146F270");
        }

        [Token(Token = "0x60151BC")]
        [Address(RVA = "0x146F2E0", Offset = "0x146DCE0", VA = "0x18146F2E0")]
        public void RefreshData(CharacterSelectionDataResponse data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BC token=0x60151BC RVA=0x146F2E0");
        }

        [Token(Token = "0x60151BD")]
        [Address(RVA = "0x146F430", Offset = "0x146DE30", VA = "0x18146F430")]
        public void CancelForReload()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BD token=0x60151BD RVA=0x146F430");
        }

        [Token(Token = "0x60151BE")]
        [Address(RVA = "0x146F570", Offset = "0x146DF70", VA = "0x18146F570")]
        private static string GetPurchaseUrl(ExtensionsSettings extensionsSettings, EGameMode gameMode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151BE token=0x60151BE RVA=0x146F570");
        }
    }

    [Token(Token = "0x2003715")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4011A38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CharacterSelectionSlotViewBase slotView;

        [Token(Token = "0x4011A39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CharacterSelectionScreenController controller;

        [Token(Token = "0x4011A3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CharacterSelectionSlotViewSeason seasonSlotView;

        [Token(Token = "0x60151C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C3 token=0x60151C3 RVA=0x6C2000");
        }

        [Token(Token = "0x60151C4")]
        [Address(RVA = "0x146FF70", Offset = "0x146E970", VA = "0x18146FF70")]
        internal void _003CShowSlot_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C4 token=0x60151C4 RVA=0x146FF70");
        }

        [Token(Token = "0x60151C5")]
        [Address(RVA = "0x14700F0", Offset = "0x146EAF0", VA = "0x1814700F0")]
        internal void _003CShowSlot_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C5 token=0x60151C5 RVA=0x14700F0");
        }

        [Token(Token = "0x60151C6")]
        [Address(RVA = "0x1470270", Offset = "0x146EC70", VA = "0x181470270")]
        internal void _003CShowSlot_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060151C6 token=0x60151C6 RVA=0x1470270");
        }
    }

    [Token(Token = "0x4011A1C")]
    private const string TITLE_KEY = "CharacterSelectionScreen/Title";

    [Token(Token = "0x4011A1D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private TextMeshProUGUI _title;

    [Token(Token = "0x4011A1E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CharacterSelectionSlotViewBase _pveSlotView;

    [Token(Token = "0x4011A1F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CharacterSelectionSlotViewBase _pvpSlotView;

    [Token(Token = "0x4011A20")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CharacterSelectionSlotViewBase _seasonSlotView;

    [Token(Token = "0x4011A21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x6015195")]
    [Address(RVA = "0x146D260", Offset = "0x146BC60", VA = "0x18146D260", Slot = "25")]
    public override void Show(CharacterSelectionScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015195 token=0x6015195 RVA=0x146D260");
    }

    [Token(Token = "0x6015196")]
    [Address(RVA = "0x146D6B0", Offset = "0x146C0B0", VA = "0x18146D6B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015196 token=0x6015196 RVA=0x146D6B0");
    }

    [Token(Token = "0x6015197")]
    [Address(RVA = "0x146D710", Offset = "0x146C110", VA = "0x18146D710")]
    public void Redraw(CharacterSelectionScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015197 token=0x6015197 RVA=0x146D710");
    }

    [Token(Token = "0x6015198")]
    [Address(RVA = "0x146D750", Offset = "0x146C150", VA = "0x18146D750")]
    public void SetSlotsInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015198 token=0x6015198 RVA=0x146D750");
    }

    [Token(Token = "0x6015199")]
    [Address(RVA = "0x146D7B0", Offset = "0x146C1B0", VA = "0x18146D7B0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015199 token=0x6015199 RVA=0x146D7B0");
    }

    [Token(Token = "0x601519A")]
    [Address(RVA = "0x146D890", Offset = "0x146C290", VA = "0x18146D890")]
    private void ShowSlot(
        CharacterSelectionSlotViewBase slotView,
        EGameMode gameMode,
        CharacterSelectionProfileData profileData,
        CharacterSelectionScreenController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601519A token=0x601519A RVA=0x146D890");
    }

    [Token(Token = "0x601519B")]
    [Address(RVA = "0x146E210", Offset = "0x146CC10", VA = "0x18146E210")]
    private void CloseSlots()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601519B token=0x601519B RVA=0x146E210");
    }

    [Token(Token = "0x601519C")]
    [Address(RVA = "0x146E290", Offset = "0x146CC90", VA = "0x18146E290")]
    private static bool IsCurrentProfile(
        EGameMode gameMode,
        CharacterSelectionProfileData profileData,
        CharacterSelectionScreenController controller
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601519C token=0x601519C RVA=0x146E290");
    }

    [Token(Token = "0x601519D")]
    [Address(RVA = "0x146E3C0", Offset = "0x146CDC0", VA = "0x18146E3C0")]
    public CharacterSelectionScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601519D token=0x601519D RVA=0x146E3C0");
    }
}
