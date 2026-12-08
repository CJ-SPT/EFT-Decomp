// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Dissonance.Audio.Capture;
using EFT.Settings;
using EFT.Settings.Sound;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D7D")]
public sealed class SoundSettingsTab : SettingsTab
{
    [Serializable]
    [Token(Token = "0x2003D7E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013DA8")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013DA9")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, string> _003C_003E9__31_0;

        [Token(Token = "0x4013DAA")]
        [FieldOffset(Offset = "0x10")]
        public static Func<int, string> _003C_003E9__33_0;

        [Token(Token = "0x60175FA")]
        [Address(RVA = "0x17B8070", Offset = "0x17B6A70", VA = "0x1817B8070")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FA token=0x60175FA RVA=0x17B8070");
        }

        [Token(Token = "0x60175FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FB token=0x60175FB RVA=0x6C2000");
        }

        [Token(Token = "0x60175FC")]
        [Address(RVA = "0x17B8110", Offset = "0x17B6B10", VA = "0x1817B8110")]
        internal string _003CBindDeviceDropDown_003Eb__31_0(string x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FC token=0x60175FC RVA=0x17B8110");
        }

        [Token(Token = "0x60175FD")]
        [Address(RVA = "0x127DF70", Offset = "0x127C970", VA = "0x18127DF70")]
        internal string _003CShowSettingSelectSlider_003Eb__33_0(int x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FD token=0x60175FD RVA=0x127DF70");
        }
    }

    [Token(Token = "0x2003D7F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass32_0
    {
        [Token(Token = "0x4013DAB")]
        [FieldOffset(Offset = "0x10")]
        public SettingDropDown deviceDropDown;

        [Token(Token = "0x60175FE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass32_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FE token=0x60175FE RVA=0x6C2000");
        }

        [Token(Token = "0x60175FF")]
        [Address(RVA = "0x17B8240", Offset = "0x17B6C40", VA = "0x1817B8240")]
        internal void _003CShowDenoiseAmountDropDown_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175FF token=0x60175FF RVA=0x17B8240");
        }
    }

    [Token(Token = "0x4013D91")]
    [FieldOffset(Offset = "0x98")]
    private readonly ReadOnlyCollection<int> _variants;

    [Token(Token = "0x4013D92")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Transform _slidersSection;

    [Token(Token = "0x4013D93")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Transform _togglesSection;

    [Token(Token = "0x4013D94")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    [Space]
    private SettingSelectSlider _selectSliderPrefab;

    [Token(Token = "0x4013D95")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private SettingFloatSlider _floatSliderPrefab;

    [Token(Token = "0x4013D96")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SettingDropDown _dropDownPrefab;

    [Token(Token = "0x4013D97")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private SettingToggle _togglePrefab;

    [Token(Token = "0x4013D98")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    [Space]
    private UiElementBlocker _voipEnableBlocker;

    [Token(Token = "0x4013D99")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private UiElementBlocker _voipBanBlocker;

    [Token(Token = "0x4013D9A")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CustomTextMeshProUGUI _voipBanMessageText;

    [Token(Token = "0x4013D9B")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private GameObject _voipBanMessage;

    [Token(Token = "0x4013D9C")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    [Space]
    private Transform _voipDropDownsSection;

    [Token(Token = "0x4013D9D")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Transform _voipSlidersSection;

    [Token(Token = "0x4013D9E")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private SettingsTooltip _tooltip;

    [Token(Token = "0x4013D9F")]
    [FieldOffset(Offset = "0x108")]
    private SoundSettingsGroup _soundSettings;

    [Token(Token = "0x4013DA0")]
    [FieldOffset(Offset = "0x110")]
    private SoundSettingsController _controller;

    [Token(Token = "0x4013DA1")]
    [FieldOffset(Offset = "0x118")]
    private ProfileInfo _profileInfo;

    [Token(Token = "0x4013DA2")]
    [FieldOffset(Offset = "0x120")]
    private ProfileBan _voipBan;

    [Token(Token = "0x4013DA3")]
    [FieldOffset(Offset = "0x128")]
    private int _cachedSeconds;

    [Token(Token = "0x4013DA4")]
    [FieldOffset(Offset = "0x130")]
    private SettingDropDown _deviceEnumDropDown;

    [Token(Token = "0x4013DA5")]
    [FieldOffset(Offset = "0x138")]
    private SettingDropDown _deviceCollectionDropDown;

    [Token(Token = "0x4013DA6")]
    [FieldOffset(Offset = "0x140")]
    private SettingToggle _voipEnabledToggle;

    [Token(Token = "0x4013DA7")]
    [FieldOffset(Offset = "0x148")]
    private bool _audioConfigurationSubscribed;

    [Token(Token = "0x60175E3")]
    [Address(RVA = "0x17B5B30", Offset = "0x17B4530", VA = "0x1817B5B30")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E3 token=0x60175E3 RVA=0x17B5B30");
    }

    [Token(Token = "0x60175E4")]
    [Address(RVA = "0x17B5B40", Offset = "0x17B4540", VA = "0x1817B5B40")]
    public void Show(SoundSettingsGroup soundSettings, ProfileInfo profileInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E4 token=0x60175E4 RVA=0x17B5B40");
    }

    [Token(Token = "0x60175E5")]
    [Address(RVA = "0x17B5D50", Offset = "0x17B4750", VA = "0x1817B5D50", Slot = "24")]
    public override Task TakeSettingsFrom(SettingsManager settingsManager)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E5 token=0x60175E5 RVA=0x17B5D50");
    }

    [Token(Token = "0x60175E6")]
    [Address(RVA = "0x17B5E40", Offset = "0x17B4840", VA = "0x1817B5E40", Slot = "25")]
    protected override void OnFirstSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E6 token=0x60175E6 RVA=0x17B5E40");
    }

    [Token(Token = "0x60175E7")]
    [Address(RVA = "0x17B5F80", Offset = "0x17B4980", VA = "0x1817B5F80", Slot = "26")]
    protected override void OnSelect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E7 token=0x60175E7 RVA=0x17B5F80");
    }

    [Token(Token = "0x60175E8")]
    [Address(RVA = "0x17B6020", Offset = "0x17B4A20", VA = "0x1817B6020")]
    private void RefreshVoipSection(bool isDeviceChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E8 token=0x60175E8 RVA=0x17B6020");
    }

    [Token(Token = "0x60175E9")]
    [Address(RVA = "0x17B64C0", Offset = "0x17B4EC0", VA = "0x1817B64C0")]
    private void ShowDeviceDropDown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175E9 token=0x60175E9 RVA=0x17B64C0");
    }

    [Token(Token = "0x60175EA")]
    [Address(RVA = "0x17B6650", Offset = "0x17B5050", VA = "0x1817B6650")]
    private void ShowDeviceDropDown(GameSetting<string> setting, Transform container, ReadOnlyCollection<string> devices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175EA token=0x60175EA RVA=0x17B6650");
    }

    [Token(Token = "0x60175EB")]
    [Address(RVA = "0x17B6790", Offset = "0x17B5190", VA = "0x1817B6790")]
    private void BindDeviceDropDown(GameSetting<string> setting, ReadOnlyCollection<string> devices)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175EB token=0x60175EB RVA=0x17B6790");
    }

    [Token(Token = "0x60175EC")]
    [Address(RVA = "0x17B6940", Offset = "0x17B5340", VA = "0x1817B6940")]
    private void ShowDenoiseAmountDropDown(GameSetting<NoiseSuppressionLevels> setting, Transform container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175EC token=0x60175EC RVA=0x17B6940");
    }

    [Token(Token = "0x60175ED")]
    [Address(RVA = "0x17B6AD0", Offset = "0x17B54D0", VA = "0x1817B6AD0")]
    private void ShowSettingSelectSlider(GameSetting<int> setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175ED token=0x60175ED RVA=0x17B6AD0");
    }

    [Token(Token = "0x60175EE")]
    [Address(RVA = "0x17B6CC0", Offset = "0x17B56C0", VA = "0x1817B6CC0")]
    private void ShowSettingToggle(GameSetting<bool> setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175EE token=0x60175EE RVA=0x17B6CC0");
    }

    [Token(Token = "0x60175EF")]
    [Address(RVA = "0x17B6D40", Offset = "0x17B5740", VA = "0x1817B6D40")]
    private void ShowVoipEnabledToggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175EF token=0x60175EF RVA=0x17B6D40");
    }

    [Token(Token = "0x60175F0")]
    [Address(RVA = "0x17B6FC0", Offset = "0x17B59C0", VA = "0x1817B6FC0")]
    private void ShowVoipSection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F0 token=0x60175F0 RVA=0x17B6FC0");
    }

    [Token(Token = "0x60175F1")]
    [Address(RVA = "0x17B7680", Offset = "0x17B6080", VA = "0x1817B7680")]
    private void BanChangedHandler(EBanType banType = EBanType.Voip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F1 token=0x60175F1 RVA=0x17B7680");
    }

    [Token(Token = "0x60175F2")]
    [Address(RVA = "0x17B7910", Offset = "0x17B6310", VA = "0x1817B7910")]
    private void RefreshVoipBanMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F2 token=0x60175F2 RVA=0x17B7910");
    }

    [Token(Token = "0x60175F3")]
    [Address(RVA = "0x17B7B70", Offset = "0x17B6570", VA = "0x1817B7B70")]
    private void ShowWarningMessage(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F3 token=0x60175F3 RVA=0x17B7B70");
    }

    [Token(Token = "0x60175F4")]
    [Address(RVA = "0x17B7BC0", Offset = "0x17B65C0", VA = "0x1817B7BC0")]
    private void CloseWarningMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F4 token=0x60175F4 RVA=0x17B7BC0");
    }

    [Token(Token = "0x60175F5")]
    [Address(RVA = "0x17B7C20", Offset = "0x17B6620", VA = "0x1817B7C20")]
    private void UpdateVoipEnabledBlocker(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F5 token=0x60175F5 RVA=0x17B7C20");
    }

    [Token(Token = "0x60175F6")]
    [Address(RVA = "0x17B7CA0", Offset = "0x17B66A0", VA = "0x1817B7CA0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F6 token=0x60175F6 RVA=0x17B7CA0");
    }

    [Token(Token = "0x60175F7")]
    [Address(RVA = "0x17B7EB0", Offset = "0x17B68B0", VA = "0x1817B7EB0")]
    public SoundSettingsTab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F7 token=0x60175F7 RVA=0x17B7EB0");
    }

    [Token(Token = "0x60175F8")]
    [Address(RVA = "0x17B7FA0", Offset = "0x17B69A0", VA = "0x1817B7FA0")]
    [CompilerGenerated]
    private void _003CShowDeviceDropDown_003Eb__30_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F8 token=0x60175F8 RVA=0x17B7FA0");
    }

    [Token(Token = "0x60175F9")]
    [Address(RVA = "0x17B7FD0", Offset = "0x17B69D0", VA = "0x1817B7FD0")]
    [CompilerGenerated]
    private void _003CShowVoipSection_003Eb__36_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060175F9 token=0x60175F9 RVA=0x17B7FD0");
    }
}
