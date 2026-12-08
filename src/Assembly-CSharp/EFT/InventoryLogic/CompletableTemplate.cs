// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E6E")]
public class CompletableTemplate : ItemTemplate
{
    [Token(Token = "0x400F73D")]
    [FieldOffset(Offset = "0x148")]
    [CompilerGenerated]
    private float NotificationDuration__BackingField;

    [Token(Token = "0x400F73E")]
    [FieldOffset(Offset = "0x14C")]
    [CompilerGenerated]
    private int RequiredLevel__BackingField;

    [Token(Token = "0x400F73F")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private CompletableItem.QuestStatusCondition[] QuestConditions__BackingField;

    [Token(Token = "0x400F740")]
    [FieldOffset(Offset = "0x158")]
    [CompilerGenerated]
    private CompletableItem.CompletableCondition[] CompletableConditions__BackingField;

    [Token(Token = "0x400F741")]
    [FieldOffset(Offset = "0x160")]
    [CompilerGenerated]
    private bool AllowBear__BackingField;

    [Token(Token = "0x400F742")]
    [FieldOffset(Offset = "0x161")]
    [CompilerGenerated]
    private bool AllowUsec__BackingField;

    [Token(Token = "0x400F743")]
    [FieldOffset(Offset = "0x162")]
    [CompilerGenerated]
    private bool AllowSavage__BackingField;

    [Token(Token = "0x17002CA1")]
    [JsonProperty("NotificationDuration")]
    public float NotificationDuration
    {
        [Token(Token = "0x6011D2B")]
        [Address(RVA = "0x10BAD50", Offset = "0x10B9750", VA = "0x1810BAD50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D2B nativeRVA=0x10BAD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NotificationDuration__BackingField;
        }
        [Token(Token = "0x6011D2C")]
        [Address(RVA = "0x10BAD60", Offset = "0x10B9760", VA = "0x1810BAD60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06011D2C nativeRVA=0x10BAD60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.NotificationDuration__BackingField = value;
        }
    }

    [Token(Token = "0x17002CA2")]
    [JsonProperty("RequiredLevel")]
    public int RequiredLevel
    {
        [Token(Token = "0x6011D2D")]
        [Address(RVA = "0x10BAD70", Offset = "0x10B9770", VA = "0x1810BAD70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D2D nativeRVA=0x10BAD70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RequiredLevel__BackingField;
        }
        [Token(Token = "0x6011D2E")]
        [Address(RVA = "0x10BAD80", Offset = "0x10B9780", VA = "0x1810BAD80")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06011D2E nativeRVA=0x10BAD80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RequiredLevel__BackingField = value;
        }
    }

    [Token(Token = "0x17002CA3")]
    [JsonProperty("QuestConditions")]
    public CompletableItem.QuestStatusCondition[] QuestConditions
    {
        [Token(Token = "0x6011D2F")]
        [Address(RVA = "0x809620", Offset = "0x808020", VA = "0x180809620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D2F nativeRVA=0x809620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.QuestConditions__BackingField;
        }
        [Token(Token = "0x6011D30")]
        [Address(RVA = "0x809630", Offset = "0x808030", VA = "0x180809630")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D30 token=0x6011D30 RVA=0x809630"); }
    }

    [Token(Token = "0x17002CA4")]
    [JsonProperty("CompletableConditions")]
    public CompletableItem.CompletableCondition[] CompletableConditions
    {
        [Token(Token = "0x6011D31")]
        [Address(RVA = "0x809690", Offset = "0x808090", VA = "0x180809690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D31 nativeRVA=0x809690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CompletableConditions__BackingField;
        }
        [Token(Token = "0x6011D32")]
        [Address(RVA = "0x8096A0", Offset = "0x8080A0", VA = "0x1808096A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D32 token=0x6011D32 RVA=0x8096A0"); }
    }

    [Token(Token = "0x17002CA5")]
    [JsonProperty("AllowBear")]
    public bool AllowBear
    {
        [Token(Token = "0x6011D33")]
        [Address(RVA = "0xFD2410", Offset = "0xFD0E10", VA = "0x180FD2410")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D33 nativeRVA=0xFD2410.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowBear__BackingField;
        }
        [Token(Token = "0x6011D34")]
        [Address(RVA = "0xFD2420", Offset = "0xFD0E20", VA = "0x180FD2420")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06011D34 nativeRVA=0xFD2420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AllowBear__BackingField = value;
        }
    }

    [Token(Token = "0x17002CA6")]
    [JsonProperty("AllowUsec")]
    public bool AllowUsec
    {
        [Token(Token = "0x6011D35")]
        [Address(RVA = "0x10BAD90", Offset = "0x10B9790", VA = "0x1810BAD90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D35 nativeRVA=0x10BAD90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowUsec__BackingField;
        }
        [Token(Token = "0x6011D36")]
        [Address(RVA = "0x10BADA0", Offset = "0x10B97A0", VA = "0x1810BADA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06011D36 nativeRVA=0x10BADA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AllowUsec__BackingField = value;
        }
    }

    [Token(Token = "0x17002CA7")]
    [JsonProperty("AllowSavage")]
    public bool AllowSavage
    {
        [Token(Token = "0x6011D37")]
        [Address(RVA = "0x10BADB0", Offset = "0x10B97B0", VA = "0x1810BADB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011D37 nativeRVA=0x10BADB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllowSavage__BackingField;
        }
        [Token(Token = "0x6011D38")]
        [Address(RVA = "0x10BADC0", Offset = "0x10B97C0", VA = "0x1810BADC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06011D38 nativeRVA=0x10BADC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AllowSavage__BackingField = value;
        }
    }

    [Token(Token = "0x6011D39")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public CompletableTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D39 token=0x6011D39 RVA=0x10B9FC0");
    }
}
