// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002697")]
public sealed class HideoutScreenRear : EftAsyncScreen<HideoutScreenRear.HideoutScreenController, HideoutScreenRear>
{
    [Token(Token = "0x2002698")]
    public sealed class HideoutScreenController : EftAsyncScreenController<HideoutScreenController, HideoutScreenRear>
    {
        [Token(Token = "0x2002699")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass34_0
        {
            [Token(Token = "0x400D84C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
            public EAreaType area;

            [Token(Token = "0x600F22A")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass34_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22A token=0x600F22A RVA=0x6C2000");
            }

            [Token(Token = "0x600F22B")]
            [Address(RVA = "0xD16AB0", Offset = "0xD154B0", VA = "0x180D16AB0")]
            internal bool _003CSelectArea_003Eb__0(AreaData x)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22B token=0x600F22B RVA=0xD16AB0");
            }
        }

        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200269A")]
        [CompilerGenerated]
        private struct _003CSelectArea_003Ed__34 : IAsyncStateMachine
        {
            [Token(Token = "0x400D84D")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x400D84E")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x400D84F")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public EAreaType area;

            [Token(Token = "0x400D850")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public HideoutScreenController _003C_003E4__this;

            [Token(Token = "0x400D851")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter _003C_003Eu__1;

            [Token(Token = "0x600F22C")]
            [Address(RVA = "0xDD55C0", Offset = "0xDD3FC0", VA = "0x180DD55C0", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22C token=0x600F22C RVA=0xDD55C0");
            }

            [Token(Token = "0x600F22D")]
            [Address(RVA = "0xDD5920", Offset = "0xDD4320", VA = "0x180DD5920", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22D token=0x600F22D RVA=0xDD5920");
            }
        }

        [Token(Token = "0x400D845")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        internal bool FirstPerson;

        [Token(Token = "0x400D846")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x59")]
        [CompilerGenerated]
        private bool MovedForward__BackingField;

        [Token(Token = "0x400D847")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly AreaData[] AreaDatas;

        [Token(Token = "0x400D848")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly HideoutPlayerOwner PlayerOwner;

        [Token(Token = "0x400D849")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public readonly IEftSession Session;

        [Token(Token = "0x400D84A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public readonly bool ResetCameraPosition;

        [Token(Token = "0x400D84B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly string OwnerName;

        [Token(Token = "0x17002321")]
        public bool MovedForward
        {
            [Token(Token = "0x600F218")]
            [Address(RVA = "0xBFC750", Offset = "0xBFB150", VA = "0x180BFC750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x0600F218 nativeRVA=0xBFC750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.MovedForward__BackingField;
            }
            [Token(Token = "0x600F219")]
            [Address(RVA = "0xC20930", Offset = "0xC1F330", VA = "0x180C20930")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x0600F219 nativeRVA=0xC20930.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.MovedForward__BackingField = value;
            }
        }

        [Token(Token = "0x17002322")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x600F21A")]
            [Address(RVA = "0xDD5100", Offset = "0xDD3B00", VA = "0x180DD5100", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F21A token=0x600F21A RVA=0xDD5100"); }
        }

        [Token(Token = "0x17002323")]
        public override bool KeyScreen
        {
            [Token(Token = "0x600F21B")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x0600F21B nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17002324")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x600F21C")]
            [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F21C token=0x600F21C RVA=0xDBAAC0"); }
        }

        [Token(Token = "0x17002325")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x600F21D")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F21D token=0x600F21D RVA=0xB5B000"); }
        }

        [Token(Token = "0x17002326")]
        protected override EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x600F21E")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "45")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F21E token=0x600F21E RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17002327")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x600F21F")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F21F token=0x600F21F RVA=0xB5B000"); }
        }

        [Token(Token = "0x17002328")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x600F220")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F220 token=0x600F220 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17002329")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x600F221")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F221 token=0x600F221 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700232A")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x600F222")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F222 token=0x600F222 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700232B")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x600F223")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F223 token=0x600F223 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700232C")]
        protected override EStateSwitcher CameraBlur
        {
            [Token(Token = "0x600F224")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "46")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F224 token=0x600F224 RVA=0x90B070"); }
        }

        [Token(Token = "0x600F225")]
        [Address(RVA = "0xDD5110", Offset = "0xDD3B10", VA = "0x180DD5110")]
        public HideoutScreenController(
            AreaData[] areaDatas,
            HideoutPlayerOwner playerOwner,
            IEftSession session,
            bool resetCameraPosition,
            string ownerName
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F225 token=0x600F225 RVA=0xDD5110");
        }

        [Token(Token = "0x600F226")]
        [Address(RVA = "0xDD52C0", Offset = "0xDD3CC0", VA = "0x180DD52C0")]
        public void UpdateEnvironmentSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F226 token=0x600F226 RVA=0xDD52C0");
        }

        [Token(Token = "0x600F227")]
        [Address(RVA = "0xDD52E0", Offset = "0xDD3CE0", VA = "0x180DD52E0")]
        [AsyncStateMachine(typeof(_003CSelectArea_003Ed__34))]
        public Task SelectArea(EAreaType area, bool wait)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F227 token=0x600F227 RVA=0xDD52E0");
        }

        [Token(Token = "0x600F228")]
        [Address(RVA = "0xDD54A0", Offset = "0xDD3EA0", VA = "0x180DD54A0", Slot = "32")]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F228 token=0x600F228 RVA=0xDD54A0");
        }

        [Token(Token = "0x600F229")]
        [Address(RVA = "0xDD54F0", Offset = "0xDD3EF0", VA = "0x180DD54F0", Slot = "36")]
        protected override void ShowAction(HideoutScreenRear screen)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F229 token=0x600F229 RVA=0xDD54F0");
        }
    }

    [Serializable]
    [Token(Token = "0x200269B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D852")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D853")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<AreaData, bool> _003C_003E9__30_2;

        [Token(Token = "0x400D854")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<AreaData, AreaWorldPanel>, bool> _003C_003E9__30_6;

        [Token(Token = "0x400D855")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Action _003C_003E9__36_0;

        [Token(Token = "0x400D856")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Requirement, bool> _003C_003E9__40_1;

        [Token(Token = "0x400D857")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<AreaData, bool> _003C_003E9__40_0;

        [Token(Token = "0x600F22E")]
        [Address(RVA = "0xDD5980", Offset = "0xDD4380", VA = "0x180DD5980")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22E token=0x600F22E RVA=0xDD5980");
        }

        [Token(Token = "0x600F22F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F22F token=0x600F22F RVA=0x6C2000");
        }

        [Token(Token = "0x600F230")]
        [Address(RVA = "0xB00E90", Offset = "0xAFF890", VA = "0x180B00E90")]
        internal bool _003CShow_003Eb__30_2(AreaData data)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F230 token=0x600F230 RVA=0xB00E90");
        }

        [Token(Token = "0x600F231")]
        [Address(RVA = "0xDD5A20", Offset = "0xDD4420", VA = "0x180DD5A20")]
        internal bool _003CShow_003Eb__30_6(KeyValuePair<AreaData, AreaWorldPanel> x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F231 token=0x600F231 RVA=0xDD5A20");
        }

        [Token(Token = "0x600F232")]
        [Address(RVA = "0xDD5A70", Offset = "0xDD4470", VA = "0x180DD5A70")]
        internal void _003CEnterSpecialAreaActionMode_003Eb__36_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F232 token=0x600F232 RVA=0xDD5A70");
        }

        [Token(Token = "0x600F233")]
        [Address(RVA = "0xDD5B10", Offset = "0xDD4510", VA = "0x180DD5B10")]
        internal bool _003CUpdateAreasData_003Eb__40_0(AreaData x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F233 token=0x600F233 RVA=0xDD5B10");
        }

        [Token(Token = "0x600F234")]
        [Address(RVA = "0xD240F0", Offset = "0xD22AF0", VA = "0x180D240F0")]
        internal bool _003CUpdateAreasData_003Eb__40_1(Requirement r)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F234 token=0x600F234 RVA=0xD240F0");
        }
    }

    [Token(Token = "0x200269C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x400D858")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutScreenRear _003C_003E4__this;

        [Token(Token = "0x400D859")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutPlayerOwner playerOwner;

        [Token(Token = "0x400D85A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<AreaPanel> _003C_003E9__7;

        [Token(Token = "0x600F235")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F235 token=0x600F235 RVA=0x6C2000");
        }

        [Token(Token = "0x600F236")]
        [Address(RVA = "0xDD5CB0", Offset = "0xDD46B0", VA = "0x180DD5CB0")]
        internal void _003CShow_003Eb__0(bool isEnabled)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F236 token=0x600F236 RVA=0xDD5CB0");
        }

        [Token(Token = "0x600F237")]
        [Address(RVA = "0xDD5CE0", Offset = "0xDD46E0", VA = "0x180DD5CE0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F237 token=0x600F237 RVA=0xDD5CE0");
        }

        [Token(Token = "0x600F238")]
        [Address(RVA = "0xDD5D80", Offset = "0xDD4780", VA = "0x180DD5D80")]
        internal AreaWorldPanel _003CShow_003Eb__3(AreaData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F238 token=0x600F238 RVA=0xDD5D80");
        }

        [Token(Token = "0x600F239")]
        [Address(RVA = "0xDD5DA0", Offset = "0xDD47A0", VA = "0x180DD5DA0")]
        internal Transform _003CShow_003Eb__4(AreaData arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F239 token=0x600F239 RVA=0xDD5DA0");
        }

        [Token(Token = "0x600F23A")]
        [Address(RVA = "0xDD5DC0", Offset = "0xDD47C0", VA = "0x180DD5DC0")]
        internal void _003CShow_003Eb__5(AreaData item, AreaWorldPanel view)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23A token=0x600F23A RVA=0xDD5DC0");
        }

        [Token(Token = "0x600F23B")]
        [Address(RVA = "0xDD6000", Offset = "0xDD4A00", VA = "0x180DD6000")]
        internal void _003CShow_003Eb__7(AreaPanel arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23B token=0x600F23B RVA=0xDD6000");
        }
    }

    [Token(Token = "0x200269D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass35_0
    {
        [Token(Token = "0x400D85B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutScreenRear _003C_003E4__this;

        [Token(Token = "0x400D85C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public AreaData selectedAreaData;

        [Token(Token = "0x600F23C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass35_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23C token=0x600F23C RVA=0x6C2000");
        }

        [Token(Token = "0x600F23D")]
        [Address(RVA = "0xDD60F0", Offset = "0xDD4AF0", VA = "0x180DD60F0")]
        internal void _003CExitSpecialAreaActionMode_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23D token=0x600F23D RVA=0xDD60F0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200269E")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x400D85D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D85E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D85F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutScreenRear _003C_003E4__this;

        [Token(Token = "0x400D860")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutPlayerOwner playerOwner;

        [Token(Token = "0x400D861")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public AreaData[] areaDatas;

        [Token(Token = "0x400D862")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public IEftSession session;

        [Token(Token = "0x400D863")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public bool firstPerson;

        [Token(Token = "0x400D864")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x41")]
        public bool resetCameraPosition;

        [Token(Token = "0x400D865")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string ownerName;

        [Token(Token = "0x400D866")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F23E")]
        [Address(RVA = "0xDD6280", Offset = "0xDD4C80", VA = "0x180DD6280", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23E token=0x600F23E RVA=0xDD6280");
        }

        [Token(Token = "0x600F23F")]
        [Address(RVA = "0xDD7B60", Offset = "0xDD6560", VA = "0x180DD7B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F23F token=0x600F23F RVA=0xDD7B60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200269F")]
    [CompilerGenerated]
    private struct _003CShowAsync_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x400D867")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D868")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D869")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutScreenRear _003C_003E4__this;

        [Token(Token = "0x400D86A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public HideoutScreenController controller;

        [Token(Token = "0x400D86B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F240")]
        [Address(RVA = "0xDD7BC0", Offset = "0xDD65C0", VA = "0x180DD7BC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F240 token=0x600F240 RVA=0xDD7BC0");
        }

        [Token(Token = "0x600F241")]
        [Address(RVA = "0xDD7E60", Offset = "0xDD6860", VA = "0x180DD7E60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F241 token=0x600F241 RVA=0xDD7E60");
        }
    }

    [Token(Token = "0x400D82E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AreaWorldPanel _areaPanelTemplate;

    [Token(Token = "0x400D82F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _areaIconsContainer;

    [Token(Token = "0x400D830")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _areaIconsContainerCanvasGroup;

    [Token(Token = "0x400D831")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private HideoutScreenOverlay _hideoutScreenOverlay;

    [Token(Token = "0x400D832")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private HideoutAreaQTEOverlay _hideoutAreaQTEScreen;

    [Token(Token = "0x400D833")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Dictionary<EHideoutAreaSpecialAction, IAreaSpecialActionScreen> _specialActionsScreens;

    [Token(Token = "0x400D834")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TMP_Text _hideoutText;

    [Token(Token = "0x400D835")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public HideoutCameraController HideoutCameraController;

    [Token(Token = "0x400D836")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private readonly List<AreaWorldPanel> _areaWorldPanels;

    [Token(Token = "0x400D837")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private bool _dataSelected;

    [Token(Token = "0x400D838")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private BindableAsyncViewList<AreaData, AreaWorldPanel> _viewList;

    [Token(Token = "0x400D839")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private bool _firstPersonIconsVisibility;

    [Token(Token = "0x400D83A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF9")]
    private bool _firstPerson;

    [Token(Token = "0x400D83B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private AreaData[] _areaDatas;

    [Token(Token = "0x400D83C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private HideoutPlayerOwner _playerOwner;

    [Token(Token = "0x400D83D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private IEftSession _session;

    [Token(Token = "0x400D83E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Vector3 _lastIconsCameraPosition;

    [Token(Token = "0x400D83F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    private Quaternion _lastIconsCameraRotation;

    [Token(Token = "0x400D840")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    private float _lastIconsCameraFov;

    [Token(Token = "0x400D841")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private int _lastIconsScreenWidth;

    [Token(Token = "0x400D842")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x13C")]
    private int _lastIconsScreenHeight;

    [Token(Token = "0x400D843")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _areaIconsNeedUpdate;

    [Token(Token = "0x400D844")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private TriggerColliderSearcher _triggerColliderSearcher;

    [Token(Token = "0x1700231F")]
    public bool FirstPerson
    {
        [Token(Token = "0x600F1FA")]
        [Address(RVA = "0x777510", Offset = "0x775F10", VA = "0x180777510")]
        get
        {
            // Reimplemented token=0x0600F1FA nativeRVA=0x777510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._firstPerson;
        }
        [Token(Token = "0x600F1FB")]
        [Address(RVA = "0xDD1680", Offset = "0xDD0080", VA = "0x180DD1680")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1FB token=0x600F1FB RVA=0xDD1680"); }
    }

    [Token(Token = "0x17002320")]
    public bool Closed
    {
        [Token(Token = "0x600F1FC")]
        [Address(RVA = "0xDD16D0", Offset = "0xDD00D0", VA = "0x180DD16D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1FC token=0x600F1FC RVA=0xDD16D0"); }
    }

    [Token(Token = "0x600F1FD")]
    [Address(RVA = "0xDD1720", Offset = "0xDD0120", VA = "0x180DD1720", Slot = "25")]
    public override void Show(HideoutScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1FD token=0x600F1FD RVA=0xDD1720");
    }

    [Token(Token = "0x600F1FE")]
    [Address(RVA = "0xDD1760", Offset = "0xDD0160", VA = "0x180DD1760", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowAsync_003Ed__29))]
    public override Task ShowAsync(HideoutScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1FE token=0x600F1FE RVA=0xDD1760");
    }

    [Token(Token = "0x600F1FF")]
    [Address(RVA = "0xDD1960", Offset = "0xDD0360", VA = "0x180DD1960")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__30))]
    private Task Show(
        AreaData[] areaDatas,
        HideoutPlayerOwner playerOwner,
        IEftSession session,
        bool firstPerson,
        bool resetCameraPosition = false,
        string ownerName = ""
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F1FF token=0x600F1FF RVA=0xDD1960");
    }

    [Token(Token = "0x600F200")]
    [Address(RVA = "0xDD1C90", Offset = "0xDD0690", VA = "0x180DD1C90")]
    private void InvalidateAreaIconsLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F200 token=0x600F200 RVA=0xDD1C90");
    }

    [Token(Token = "0x600F201")]
    [Address(RVA = "0xDD1CA0", Offset = "0xDD06A0", VA = "0x180DD1CA0")]
    private void RefreshAreaIconsLayout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F201 token=0x600F201 RVA=0xDD1CA0");
    }

    [Token(Token = "0x600F202")]
    [Address(RVA = "0xDD24B0", Offset = "0xDD0EB0", VA = "0x180DD24B0")]
    private void NightVisionChangeHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F202 token=0x600F202 RVA=0xDD24B0");
    }

    [Token(Token = "0x600F203")]
    [Address(RVA = "0xDD2500", Offset = "0xDD0F00", VA = "0x180DD2500")]
    private void AreaSelectedByPlayer(HideoutArea area)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F203 token=0x600F203 RVA=0xDD2500");
    }

    [Token(Token = "0x600F204")]
    [Address(RVA = "0xDD2680", Offset = "0xDD1080", VA = "0x180DD2680")]
    private void ExitSpecialAreaActionMode(EHideoutAreaSpecialAction specialAction, [CanBeNull] AreaData selectedAreaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F204 token=0x600F204 RVA=0xDD2680");
    }

    [Token(Token = "0x600F205")]
    [Address(RVA = "0xDD29C0", Offset = "0xDD13C0", VA = "0x180DD29C0")]
    private void EnterSpecialAreaActionMode(EHideoutAreaSpecialAction specialAction, [CanBeNull] AreaData selectedAreaData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F205 token=0x600F205 RVA=0xDD29C0");
    }

    [Token(Token = "0x600F206")]
    [Address(RVA = "0xDD2E90", Offset = "0xDD1890", VA = "0x180DD2E90")]
    private void FocusSpecialActionCamera(AreaData data, bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F206 token=0x600F206 RVA=0xDD2E90");
    }

    [Token(Token = "0x600F207")]
    [Address(RVA = "0xDD2EE0", Offset = "0xDD18E0", VA = "0x180DD2EE0")]
    public void ReturnToHideoutMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F207 token=0x600F207 RVA=0xDD2EE0");
    }

    [Token(Token = "0x600F208")]
    [Address(RVA = "0xDD3000", Offset = "0xDD1A00", VA = "0x180DD3000")]
    private void EnterHideoutMode(bool firstPerson, bool returnToFirstPerson, [Optional] AreaData selectedArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F208 token=0x600F208 RVA=0xDD3000");
    }

    [Token(Token = "0x600F209")]
    [Address(RVA = "0xDD3170", Offset = "0xDD1B70", VA = "0x180DD3170")]
    private void UpdateAreasData(bool _)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F209 token=0x600F209 RVA=0xDD3170");
    }

    [Token(Token = "0x600F20A")]
    [Address(RVA = "0xDD3450", Offset = "0xDD1E50", VA = "0x180DD3450")]
    public void SetPointOfView(bool firstPerson)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20A token=0x600F20A RVA=0xDD3450");
    }

    [Token(Token = "0x600F20B")]
    [Address(RVA = "0xDD34F0", Offset = "0xDD1EF0", VA = "0x180DD34F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20B token=0x600F20B RVA=0xDD34F0");
    }

    [Token(Token = "0x600F20C")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20C token=0x600F20C RVA=0x6C36F0");
    }

    [Token(Token = "0x600F20D")]
    [Address(RVA = "0xDD3500", Offset = "0xDD1F00", VA = "0x180DD3500", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20D token=0x600F20D RVA=0xDD3500");
    }

    [Token(Token = "0x600F20E")]
    [Address(RVA = "0xDD3560", Offset = "0xDD1F60", VA = "0x180DD3560")]
    private void FadeAreaIconsContainer(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20E token=0x600F20E RVA=0xDD3560");
    }

    [Token(Token = "0x600F20F")]
    [Address(RVA = "0xDD3570", Offset = "0xDD1F70", VA = "0x180DD3570")]
    private void UpdateAreaIconsVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F20F token=0x600F20F RVA=0xDD3570");
    }

    [Token(Token = "0x600F210")]
    [Address(RVA = "0xDD37C0", Offset = "0xDD21C0", VA = "0x180DD37C0")]
    private void SetAreaIconsVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F210 token=0x600F210 RVA=0xDD37C0");
    }

    [Token(Token = "0x600F211")]
    [Address(RVA = "0xDD3900", Offset = "0xDD2300", VA = "0x180DD3900")]
    private void ToggleInfoIcons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F211 token=0x600F211 RVA=0xDD3900");
    }

    [Token(Token = "0x600F212")]
    [Address(RVA = "0xDD3990", Offset = "0xDD2390", VA = "0x180DD3990")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F212 token=0x600F212 RVA=0xDD3990");
    }

    [Token(Token = "0x600F213")]
    [Address(RVA = "0xDD3ED0", Offset = "0xDD28D0", VA = "0x180DD3ED0")]
    public void CreateFakePlayerCollider(HideoutPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F213 token=0x600F213 RVA=0xDD3ED0");
    }

    [Token(Token = "0x600F214")]
    [Address(RVA = "0xDD42E0", Offset = "0xDD2CE0", VA = "0x180DD42E0")]
    public void UpdateFakePlayerCollider(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F214 token=0x600F214 RVA=0xDD42E0");
    }

    [Token(Token = "0x600F215")]
    [Address(RVA = "0xDD4400", Offset = "0xDD2E00", VA = "0x180DD4400")]
    public void DestroyFakePlayerCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F215 token=0x600F215 RVA=0xDD4400");
    }

    [Token(Token = "0x600F216")]
    [Address(RVA = "0xDD4510", Offset = "0xDD2F10", VA = "0x180DD4510", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F216 token=0x600F216 RVA=0xDD4510");
    }

    [Token(Token = "0x600F217")]
    [Address(RVA = "0xDD5010", Offset = "0xDD3A10", VA = "0x180DD5010")]
    public HideoutScreenRear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F217 token=0x600F217 RVA=0xDD5010");
    }
}
