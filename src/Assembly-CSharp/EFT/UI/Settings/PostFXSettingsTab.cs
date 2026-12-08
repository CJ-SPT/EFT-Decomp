// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Settings;
using EFT.Settings.PostFx;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D77")]
public class PostFXSettingsTab : SettingsTab
{
    [Serializable]
    [Token(Token = "0x2003D78")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013D83")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013D84")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<bool, bool> _003C_003E9__14_0;

        [Token(Token = "0x4013D85")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<CC_Vintage.Filter, string> _003C_003E9__21_0;

        [Token(Token = "0x4013D86")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<GradingPostFX.ColorBlindMode, string> _003C_003E9__23_0;

        [Token(Token = "0x60175C6")]
        [Address(RVA = "0x17B4DF0", Offset = "0x17B37F0", VA = "0x1817B4DF0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C6 token=0x60175C6 RVA=0x17B4DF0");
        }

        [Token(Token = "0x60175C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C7 token=0x60175C7 RVA=0x6C2000");
        }

        [Token(Token = "0x60175C8")]
        [Address(RVA = "0x926740", Offset = "0x925140", VA = "0x180926740")]
        internal bool _003CCreateBlockers_003Eb__14_0(bool value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C8 token=0x60175C8 RVA=0x926740");
        }

        [Token(Token = "0x60175C9")]
        [Address(RVA = "0x17B4E90", Offset = "0x17B3890", VA = "0x1817B4E90")]
        internal string _003CShowColorGrading_003Eb__21_0(CC_Vintage.Filter x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C9 token=0x60175C9 RVA=0x17B4E90");
        }

        [Token(Token = "0x60175CA")]
        [Address(RVA = "0x17B4FA0", Offset = "0x17B39A0", VA = "0x1817B4FA0")]
        internal string _003CShowColorBlindness_003Eb__23_0(GradingPostFX.ColorBlindMode x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CA token=0x60175CA RVA=0x17B4FA0");
        }
    }

    [Token(Token = "0x2003D79")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass25_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003D7A")]
        private struct _003C_003CShowVisualizeButton_003Eg__Visualize_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x4013D88")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x4013D89")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x4013D8A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public _003C_003Ec__DisplayClass25_0 _003C_003E4__this;

            [Token(Token = "0x4013D8B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x60175CD")]
            [Address(RVA = "0x17B5270", Offset = "0x17B3C70", VA = "0x1817B5270", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CD token=0x60175CD RVA=0x17B5270");
            }

            [Token(Token = "0x60175CE")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CE token=0x60175CE RVA=0x9C8840");
            }
        }

        [Token(Token = "0x4013D87")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SettingsScreen.SettingsScreenController screenController;

        [Token(Token = "0x60175CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass25_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CB token=0x60175CB RVA=0x6C2000");
        }

        [Token(Token = "0x60175CC")]
        [Address(RVA = "0x17B50B0", Offset = "0x17B3AB0", VA = "0x1817B50B0")]
        [AsyncStateMachine(typeof(_003C_003CShowVisualizeButton_003Eg__Visualize_007C0_003Ed))]
        internal void _003CShowVisualizeButton_003Eg__Visualize_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175CC token=0x60175CC RVA=0x17B50B0");
        }
    }

    [Token(Token = "0x4013D78")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [SerializeField]
    private RectTransform _mainToggleRoot;

    [Token(Token = "0x4013D79")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _settingsRoot;

    [Token(Token = "0x4013D7A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private SettingsTooltip _tooltip;

    [Token(Token = "0x4013D7B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SettingFloatSlider _selectFloatSliderTemplate;

    [Token(Token = "0x4013D7C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SettingDropDown _dropDownTemplate;

    [Token(Token = "0x4013D7D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SettingToggle _toggleLeftTemplate;

    [Token(Token = "0x4013D7E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private DefaultUIButton _visualizeButton;

    [Token(Token = "0x4013D7F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private BlockBySettingController<bool> _postFxBlockController;

    [Token(Token = "0x4013D80")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private PostFxSettingsGroup _postFXSettingsGroup;

    [Token(Token = "0x4013D81")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private SettingsScreen.SettingsScreenController _screenController;

    [Token(Token = "0x4013D82")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private int _currentControlIndex;

    [Token(Token = "0x60175B4")]
    [Address(RVA = "0x17B2F80", Offset = "0x17B1980", VA = "0x1817B2F80")]
    public void Show(PostFxSettingsGroup settings, [Optional] SettingsScreen.SettingsScreenController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B4 token=0x60175B4 RVA=0x17B2F80");
    }

    [Token(Token = "0x60175B5")]
    [Address(RVA = "0x17B3050", Offset = "0x17B1A50", VA = "0x1817B3050", Slot = "25")]
    protected override void OnFirstSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B5 token=0x60175B5 RVA=0x17B3050");
    }

    [Token(Token = "0x60175B6")]
    [Address(RVA = "0x17B3060", Offset = "0x17B1A60", VA = "0x1817B3060")]
    private void ShowContent(SettingsScreen.SettingsScreenController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B6 token=0x60175B6 RVA=0x17B3060");
    }

    [Token(Token = "0x60175B7")]
    [Address(RVA = "0x17B3100", Offset = "0x17B1B00", VA = "0x1817B3100")]
    private void CreateBlockers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B7 token=0x60175B7 RVA=0x17B3100");
    }

    [Token(Token = "0x60175B8")]
    [Address(RVA = "0x17B3350", Offset = "0x17B1D50", VA = "0x1817B3350")]
    private void CreateControls()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B8 token=0x60175B8 RVA=0x17B3350");
    }

    [Token(Token = "0x60175B9")]
    [Address(RVA = "0x17B33D0", Offset = "0x17B1DD0", VA = "0x1817B33D0")]
    private void ShowEnablePostFx()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175B9 token=0x60175B9 RVA=0x17B33D0");
    }

    [Token(Token = "0x60175BA")]
    [Address(RVA = "0x17B3620", Offset = "0x17B2020", VA = "0x1817B3620")]
    private void ShowBrightness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BA token=0x60175BA RVA=0x17B3620");
    }

    [Token(Token = "0x60175BB")]
    [Address(RVA = "0x17B3840", Offset = "0x17B2240", VA = "0x1817B3840")]
    private void ShowClarity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BB token=0x60175BB RVA=0x17B3840");
    }

    [Token(Token = "0x60175BC")]
    [Address(RVA = "0x17B3A60", Offset = "0x17B2460", VA = "0x1817B3A60")]
    private void ShowLumaSharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BC token=0x60175BC RVA=0x17B3A60");
    }

    [Token(Token = "0x60175BD")]
    [Address(RVA = "0x17B3CE0", Offset = "0x17B26E0", VA = "0x1817B3CE0")]
    private void ShowAdaptiveSharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BD token=0x60175BD RVA=0x17B3CE0");
    }

    [Token(Token = "0x60175BE")]
    [Address(RVA = "0x17B3F00", Offset = "0x17B2900", VA = "0x1817B3F00")]
    private void ShowColorGrading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BE token=0x60175BE RVA=0x17B3F00");
    }

    [Token(Token = "0x60175BF")]
    [Address(RVA = "0x17B4260", Offset = "0x17B2C60", VA = "0x1817B4260")]
    private void ShowColorGradingIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175BF token=0x60175BF RVA=0x17B4260");
    }

    [Token(Token = "0x60175C0")]
    [Address(RVA = "0x17B4480", Offset = "0x17B2E80", VA = "0x1817B4480")]
    private void ShowColorBlindness()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C0 token=0x60175C0 RVA=0x17B4480");
    }

    [Token(Token = "0x60175C1")]
    [Address(RVA = "0x17B47E0", Offset = "0x17B31E0", VA = "0x1817B47E0")]
    private void ShowColorBlindnessIntensity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C1 token=0x60175C1 RVA=0x17B47E0");
    }

    [Token(Token = "0x60175C2")]
    [Address(RVA = "0x17B4A00", Offset = "0x17B3400", VA = "0x1817B4A00")]
    private void ShowVisualizeButton(SettingsScreen.SettingsScreenController screenController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C2 token=0x60175C2 RVA=0x17B4A00");
    }

    [Token(Token = "0x60175C3")]
    [Address(RVA = "0x17B4C50", Offset = "0x17B3650", VA = "0x1817B4C50", Slot = "24")]
    public override Task TakeSettingsFrom(SettingsManager settingsManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C3 token=0x60175C3 RVA=0x17B4C50");
    }

    [Token(Token = "0x60175C4")]
    [Address(RVA = "0x17B4D40", Offset = "0x17B3740", VA = "0x1817B4D40", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C4 token=0x60175C4 RVA=0x17B4D40");
    }

    [Token(Token = "0x60175C5")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public PostFXSettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175C5 token=0x60175C5 RVA=0xDC8C00");
    }
}
