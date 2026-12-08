// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using EFT.InputSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.Settings;

[Token(Token = "0x2003D40")]
public abstract class SettingControl : UIInputNode
{
    [Token(Token = "0x2003D41")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4013C59")]
        [FieldOffset(Offset = "0x10")]
        public SettingControl _003C_003E4__this;

        [Token(Token = "0x4013C5A")]
        [FieldOffset(Offset = "0x18")]
        public Action action;

        [Token(Token = "0x6017480")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass15_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017480 token=0x6017480 RVA=0x6C2000");
        }

        [Token(Token = "0x6017481")]
        [Address(RVA = "0x179A840", Offset = "0x1799240", VA = "0x18179A840")]
        internal void _003CSetChangeAction_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017481 token=0x6017481 RVA=0x179A840");
        }
    }

    [Token(Token = "0x4013C54")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private LocalizedText Text;

    [Token(Token = "0x4013C55")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private UiElementBlocker _blocker;

    [Token(Token = "0x4013C56")]
    [FieldOffset(Offset = "0x90")]
    protected Action NotifyUserChanged;

    [Token(Token = "0x4013C57")]
    [FieldOffset(Offset = "0x98")]
    private SettingsHoverTooltipArea _tooltipSettingsHover;

    [Token(Token = "0x4013C58")]
    [FieldOffset(Offset = "0xA0")]
    private UiElementBlocker _elementBlocker;

    [Token(Token = "0x17003AFD")]
    public UiElementBlocker Blocker
    {
        [Token(Token = "0x6017472")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06017472 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blocker;
        }
    }

    [Token(Token = "0x17003AFE")]
    protected abstract Component TargetComponent
    {
        [Token(Token = "0x6017473")]
        get;
    }

    [Token(Token = "0x6017474")]
    [Address(RVA = "0x1799F10", Offset = "0x1798910", VA = "0x181799F10")]
    protected void InitSetting(IGameSetting setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017474 token=0x6017474 RVA=0x1799F10");
    }

    [Token(Token = "0x6017475")]
    [Address(RVA = "0x1799FE0", Offset = "0x17989E0", VA = "0x181799FE0")]
    public SettingControl SetText(string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017475 token=0x6017475 RVA=0x1799FE0");
    }

    [Token(Token = "0x6017476")]
    [Address(RVA = "0x179A060", Offset = "0x1798A60", VA = "0x18179A060")]
    public SettingControl SetSiblingIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017476 token=0x6017476 RVA=0x179A060");
    }

    [Token(Token = "0x6017477")]
    [Address(RVA = "0x179A0A0", Offset = "0x1798AA0", VA = "0x18179A0A0")]
    public SettingControl SetName(string newName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017477 token=0x6017477 RVA=0x179A0A0");
    }

    [Token(Token = "0x6017478")]
    [Address(RVA = "0x179A0E0", Offset = "0x1798AE0", VA = "0x18179A0E0")]
    public SettingsHoverTooltipArea GetOrCreateTooltip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017478 token=0x6017478 RVA=0x179A0E0");
    }

    [Token(Token = "0x6017479")]
    [Address(RVA = "0x179A250", Offset = "0x1798C50", VA = "0x18179A250")]
    public SettingControl SetTooltip(SettingsTooltipData tooltipData, SettingsTooltip tooltipView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017479 token=0x6017479 RVA=0x179A250");
    }

    [Token(Token = "0x601747A")]
    [Address(RVA = "0x179A5E0", Offset = "0x1798FE0", VA = "0x18179A5E0")]
    public SettingControl SetChangeAction(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747A token=0x601747A RVA=0x179A5E0");
    }

    [Token(Token = "0x601747B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "25")]
    public virtual void SetValueText(string value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747B token=0x601747B RVA=0x6C2000");
    }

    [Token(Token = "0x601747C")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747C token=0x601747C RVA=0x6C36F0");
    }

    [Token(Token = "0x601747D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747D token=0x601747D RVA=0x6C2000");
    }

    [Token(Token = "0x601747E")]
    [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747E token=0x601747E RVA=0x6C36F0");
    }

    [Token(Token = "0x601747F")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    protected SettingControl()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601747F token=0x601747F RVA=0xDC8C00");
    }
}
