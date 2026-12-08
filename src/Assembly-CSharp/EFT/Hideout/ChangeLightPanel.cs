// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002680")]
public sealed class ChangeLightPanel : UIElement
{
    [Token(Token = "0x2002681")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x400D7A0")]
        [FieldOffset(Offset = "0x10")]
        public ELightingLevel level;

        [Token(Token = "0x400D7A1")]
        [FieldOffset(Offset = "0x18")]
        public ComplementaryButton button;

        [Token(Token = "0x400D7A2")]
        [FieldOffset(Offset = "0x20")]
        public ChangeLightPanel _003C_003E4__this;

        [Token(Token = "0x600F15A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F15A token=0x600F15A RVA=0x6C2000");
        }

        [Token(Token = "0x600F15B")]
        [Address(RVA = "0xDC7070", Offset = "0xDC5A70", VA = "0x180DC7070")]
        internal void _003CShow_003Eb__0(bool arg)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F15B token=0x600F15B RVA=0xDC7070");
        }

        [Token(Token = "0x600F15C")]
        [Address(RVA = "0xDC70B0", Offset = "0xDC5AB0", VA = "0x180DC70B0")]
        internal string _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F15C token=0x600F15C RVA=0xDC70B0");
        }
    }

    [Token(Token = "0x400D793")]
    private const string DISABLE_LIGHT_BUTTON = "hideout/Disable all light";

    [Token(Token = "0x400D794")]
    private const string CANDLES_BUTTON = "hideout/Enable candles";

    [Token(Token = "0x400D795")]
    private const string LIGHT_BULBS_BUTTON = "hideout/Enable light bulbs";

    [Token(Token = "0x400D796")]
    private const string GAS_LAMPS_BUTTON = "hideout/Enable gas lamps";

    [Token(Token = "0x400D797")]
    private const string CHRISTMAS_LIGHTS = "hideout/Enable christmas lights";

    [Token(Token = "0x400D798")]
    private const string HALLOWEEN_LIGHTS = "hideout/Enable halloween lights";

    [Token(Token = "0x400D799")]
    private const string LIGHT_NOT_UNLOCKED = "This light level has not been unlocked yet";

    [Token(Token = "0x400D79A")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Dictionary<ELightingLevel, ComplementaryButton> _lightButtons;

    [Token(Token = "0x400D79B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Dictionary<ELightingLevel, AudioClip> _sounds;

    [Token(Token = "0x400D79C")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Action<Sprite> m_OnButtonSelected;

    [Token(Token = "0x400D79D")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<ELightingLevel> m_OnLightningSelected;

    [Token(Token = "0x400D79E")]
    [FieldOffset(Offset = "0x90")]
    private HashSet<ELightingLevel> _availableButtons;

    [Token(Token = "0x400D79F")]
    [FieldOffset(Offset = "0x98")]
    private ELightingLevel _selectedLevel;

    [Token(Token = "0x140002D4")]
    public event Action<Sprite> OnButtonSelected
    {
        [Token(Token = "0x600F14E")]
        [Address(RVA = "0xDC5670", Offset = "0xDC4070", VA = "0x180DC5670")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F14E token=0x600F14E RVA=0xDC5670"); }
        [Token(Token = "0x600F14F")]
        [Address(RVA = "0xDC5790", Offset = "0xDC4190", VA = "0x180DC5790")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F14F token=0x600F14F RVA=0xDC5790"); }
    }

    [Token(Token = "0x140002D5")]
    public event Action<ELightingLevel> OnLightningSelected
    {
        [Token(Token = "0x600F150")]
        [Address(RVA = "0xDC58B0", Offset = "0xDC42B0", VA = "0x180DC58B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F150 token=0x600F150 RVA=0xDC58B0"); }
        [Token(Token = "0x600F151")]
        [Address(RVA = "0xDC59D0", Offset = "0xDC43D0", VA = "0x180DC59D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F151 token=0x600F151 RVA=0xDC59D0"); }
    }

    [Token(Token = "0x600F152")]
    [Address(RVA = "0xDC5AF0", Offset = "0xDC44F0", VA = "0x180DC5AF0")]
    public void Show()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F152 token=0x600F152 RVA=0xDC5AF0");
    }

    [Token(Token = "0x600F153")]
    [Address(RVA = "0xBD95E0", Offset = "0xBD7FE0", VA = "0x180BD95E0")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F153 token=0x600F153 RVA=0xBD95E0");
    }

    [Token(Token = "0x600F154")]
    [Address(RVA = "0xDC6200", Offset = "0xDC4C00", VA = "0x180DC6200")]
    private string GetMessage(ELightingLevel level, ComplementaryButton button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F154 token=0x600F154 RVA=0xDC6200");
    }

    [Token(Token = "0x600F155")]
    [Address(RVA = "0xDC6370", Offset = "0xDC4D70", VA = "0x180DC6370")]
    private void LightLevelSelected(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F155 token=0x600F155 RVA=0xDC6370");
    }

    [Token(Token = "0x600F156")]
    [Address(RVA = "0xDC68D0", Offset = "0xDC52D0", VA = "0x180DC68D0")]
    public void SetCurrentLightingLevel(ELightingLevel level)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F156 token=0x600F156 RVA=0xDC68D0");
    }

    [Token(Token = "0x600F157")]
    [Address(RVA = "0xDC6BA0", Offset = "0xDC55A0", VA = "0x180DC6BA0")]
    public void AddLightingLevel(ELightingLevel level, bool switchToNewLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F157 token=0x600F157 RVA=0xDC6BA0");
    }

    [Token(Token = "0x600F158")]
    [Address(RVA = "0xDC6CA0", Offset = "0xDC56A0", VA = "0x180DC6CA0")]
    public void ClearLightLevels()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F158 token=0x600F158 RVA=0xDC6CA0");
    }

    [Token(Token = "0x600F159")]
    [Address(RVA = "0xDC6FA0", Offset = "0xDC59A0", VA = "0x180DC6FA0")]
    public ChangeLightPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F159 token=0x600F159 RVA=0xDC6FA0");
    }
}
