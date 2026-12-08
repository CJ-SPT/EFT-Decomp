// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003755")]
[UsedImplicitly]
public sealed class LocalizedText : UIElement
{
    [Token(Token = "0x4011BF9")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private string localizationKey;

    [Token(Token = "0x4011BFA")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private List<TextMeshProUGUI> _labels;

    [Token(Token = "0x4011BFB")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private EStringCase _stringCase;

    [Token(Token = "0x4011BFC")]
    [FieldOffset(Offset = "0x88")]
    private string _formatTemplate;

    [Token(Token = "0x4011BFD")]
    [FieldOffset(Offset = "0x90")]
    private object[] _formatValues;

    [Token(Token = "0x4011BFE")]
    [FieldOffset(Offset = "0x98")]
    private Action _localeUnsubscriber;

    [Token(Token = "0x4011BFF")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private string FormattedText__BackingField;

    [Token(Token = "0x17003771")]
    public string FormattedText
    {
        [Token(Token = "0x6015356")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06015356 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FormattedText__BackingField;
        }
        [Token(Token = "0x6015357")]
        [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015357 token=0x6015357 RVA=0x722B00"); }
    }

    [Token(Token = "0x17003772")]
    public string LocalizationKey
    {
        [Token(Token = "0x6015358")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06015358 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.localizationKey;
        }
        [Token(Token = "0x6015359")]
        [Address(RVA = "0x148EF00", Offset = "0x148D900", VA = "0x18148EF00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015359 token=0x6015359 RVA=0x148EF00"); }
    }

    [Token(Token = "0x601535A")]
    [Address(RVA = "0x148EF60", Offset = "0x148D960", VA = "0x18148EF60")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535A token=0x601535A RVA=0x148EF60");
    }

    [Token(Token = "0x601535B")]
    [Address(RVA = "0x148F0A0", Offset = "0x148DAA0", VA = "0x18148F0A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535B token=0x601535B RVA=0x148F0A0");
    }

    [Token(Token = "0x601535C")]
    [Address(RVA = "0x148F130", Offset = "0x148DB30", VA = "0x18148F130")]
    private void GetTextFromObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535C token=0x601535C RVA=0x148F130");
    }

    [Token(Token = "0x601535D")]
    [Address(RVA = "0x148F3D0", Offset = "0x148DDD0", VA = "0x18148F3D0")]
    internal void UpdateLocale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535D token=0x601535D RVA=0x148F3D0");
    }

    [Token(Token = "0x601535E")]
    [Address(RVA = "0x148F490", Offset = "0x148DE90", VA = "0x18148F490")]
    private void SetLabelText(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535E token=0x601535E RVA=0x148F490");
    }

    [Token(Token = "0x601535F")]
    [Address(RVA = "0x148F740", Offset = "0x148E140", VA = "0x18148F740")]
    public void SetFormatValues(params object[] values)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601535F token=0x601535F RVA=0x148F740");
    }

    [Token(Token = "0x6015360")]
    [Address(RVA = "0xD7C1A0", Offset = "0xD7ABA0", VA = "0x180D7C1A0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015360 token=0x6015360 RVA=0xD7C1A0");
    }

    [Token(Token = "0x6015361")]
    [Address(RVA = "0x148F8E0", Offset = "0x148E2E0", VA = "0x18148F8E0")]
    public LocalizedText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015361 token=0x6015361 RVA=0x148F8E0");
    }
}
