// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x20041BF")]
[Obfuscation(Exclude = true)]
public class ConditionItem : ConditionMultipleTargets
{
    [Token(Token = "0x4015518")]
    [FieldOffset(Offset = "0xE8")]
    public int minDurability;

    [Token(Token = "0x4015519")]
    [FieldOffset(Offset = "0xEC")]
    public int maxDurability;

    [Token(Token = "0x401551A")]
    [FieldOffset(Offset = "0xF0")]
    public int dogtagLevel;

    [Token(Token = "0x401551B")]
    [FieldOffset(Offset = "0xF4")]
    public bool onlyFoundInRaid;

    [Token(Token = "0x401551C")]
    [FieldOffset(Offset = "0xF5")]
    public bool isEncoded;

    [Token(Token = "0x401551D")]
    [FieldOffset(Offset = "0xF6")]
    [CompilerGenerated]
    private bool IncludeEquipment__BackingField;

    [Token(Token = "0x17003E8A")]
    [JsonProperty("includeEquipment")]
    public bool IncludeEquipment
    {
        [Token(Token = "0x6019073")]
        [Address(RVA = "0x19DC9C0", Offset = "0x19DB3C0", VA = "0x1819DC9C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06019073 nativeRVA=0x19DC9C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IncludeEquipment__BackingField;
        }
        [Token(Token = "0x6019074")]
        [Address(RVA = "0x19DC9D0", Offset = "0x19DB3D0", VA = "0x1819DC9D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06019074 nativeRVA=0x19DC9D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IncludeEquipment__BackingField = value;
        }
    }

    [Token(Token = "0x17003E8B")]
    public override string FormattedDescription
    {
        [Token(Token = "0x6019075")]
        [Address(RVA = "0x19DC9E0", Offset = "0x19DB3E0", VA = "0x1819DC9E0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019075 token=0x6019075 RVA=0x19DC9E0"); }
    }

    [Token(Token = "0x6019076")]
    [Address(RVA = "0x19DCD90", Offset = "0x19DB790", VA = "0x1819DCD90")]
    public IReadOnlyCollection<ItemsCount> ConvertToHandoverItems(Quest quest, Item[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019076 token=0x6019076 RVA=0x19DCD90");
    }

    [Token(Token = "0x6019077")]
    [Address(RVA = "0x19D0F40", Offset = "0x19CF940", VA = "0x1819D0F40")]
    public ConditionItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06019077 token=0x6019077 RVA=0x19D0F40");
    }
}
