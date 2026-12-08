// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI.Settings;

[Serializable]
[Token(Token = "0x2003D5A")]
public sealed class SettingsTooltipData
{
    [Token(Token = "0x4013CD3")]
    public const string TITLE_FORMAT = "Ui/Settings/Hint/Usage/{0}Title";

    [Token(Token = "0x4013CD4")]
    public const string TEXT_FORMAT = "Ui/Settings/Hint/{0}";

    [Token(Token = "0x4013CD5")]
    public const string HIGH_INCREASE = "Ui/Settings/Hint/Usage/HighIncrease";

    [Token(Token = "0x4013CD6")]
    public const string AVG_INCREASE = "Ui/Settings/Hint/Usage/AvgIncrease";

    [Token(Token = "0x4013CD7")]
    public const string LOW_INCREASE = "Ui/Settings/Hint/Usage/LowIncrease";

    [Token(Token = "0x4013CD8")]
    public const string HIGH_DECREASE = "Ui/Settings/Hint/Usage/HighDecrease";

    [Token(Token = "0x4013CD9")]
    public const string AVG_DECREASE = "Ui/Settings/Hint/Usage/AvgDecrease";

    [Token(Token = "0x4013CDA")]
    public const string LOW_DECREASE = "Ui/Settings/Hint/Usage/LowDecrease";

    [Token(Token = "0x4013CDB")]
    [FieldOffset(Offset = "0x10")]
    public ESettingsOption Key;

    [Token(Token = "0x4013CDC")]
    [FieldOffset(Offset = "0x18")]
    public string Title;

    [Token(Token = "0x4013CDD")]
    [FieldOffset(Offset = "0x20")]
    public string Text;

    [Token(Token = "0x4013CDE")]
    [FieldOffset(Offset = "0x28")]
    public EUsageStyle UsageStyle;

    [Token(Token = "0x4013CDF")]
    [FieldOffset(Offset = "0x2C")]
    public EUsageProperty UsageProperty;

    [Token(Token = "0x4013CE0")]
    [FieldOffset(Offset = "0x30")]
    public string UsageText;

    [Token(Token = "0x17003B07")]
    public static SettingsTooltipData Empty
    {
        [Token(Token = "0x60174DE")]
        [Address(RVA = "0x179C1D0", Offset = "0x179ABD0", VA = "0x18179C1D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DE token=0x60174DE RVA=0x179C1D0"); }
    }

    [Token(Token = "0x17003B08")]
    public bool IsEmpty
    {
        [Token(Token = "0x60174DF")]
        [Address(RVA = "0x179C210", Offset = "0x179AC10", VA = "0x18179C210")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174DF token=0x60174DF RVA=0x179C210"); }
    }

    [Token(Token = "0x60174E0")]
    [Address(RVA = "0x179C2B0", Offset = "0x179ACB0", VA = "0x18179C2B0")]
    public SettingsTooltipData(ESettingsOption key, string title, EUsageStyle usageStyle, EUsageProperty usageProperty, string usageText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E0 token=0x60174E0 RVA=0x179C2B0");
    }

    [Token(Token = "0x60174E1")]
    [Address(RVA = "0x179C340", Offset = "0x179AD40", VA = "0x18179C340")]
    public SettingsTooltipData(ESettingsOption key, EUsageStyle usageStyle, EUsageProperty usageProperty, string usageText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E1 token=0x60174E1 RVA=0x179C340");
    }

    [Token(Token = "0x60174E2")]
    [Address(RVA = "0x179C3D0", Offset = "0x179ADD0", VA = "0x18179C3D0")]
    public SettingsTooltipData(ESettingsOption key, string title)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E2 token=0x60174E2 RVA=0x179C3D0");
    }

    [Token(Token = "0x60174E3")]
    [Address(RVA = "0x179C440", Offset = "0x179AE40", VA = "0x18179C440")]
    public SettingsTooltipData(ESettingsOption key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E3 token=0x60174E3 RVA=0x179C440");
    }

    [Token(Token = "0x60174E4")]
    [Address(RVA = "0x179C550", Offset = "0x179AF50", VA = "0x18179C550")]
    public static SettingsTooltipData CustomText(ESettingsOption key, string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E4 token=0x60174E4 RVA=0x179C550");
    }

    [Token(Token = "0x60174E5")]
    [Address(RVA = "0x179C610", Offset = "0x179B010", VA = "0x18179C610")]
    public SettingsTooltipData Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060174E5 token=0x60174E5 RVA=0x179C610");
    }
}
