// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Dialogs;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x2004195")]
[Obfuscation(Exclude = true)]
public abstract class Condition : IUpdatable<Condition>
{
    [Serializable]
    [Token(Token = "0x2004196")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40154B5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40154B6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<object, int> _003C_003E9__61_0;

        [Token(Token = "0x40154B7")]
        [FieldOffset(Offset = "0x10")]
        public static Func<int, int, int> _003C_003E9__61_1;

        [Token(Token = "0x40154B8")]
        [FieldOffset(Offset = "0x18")]
        public static Func<object, int> _003C_003E9__62_0;

        [Token(Token = "0x40154B9")]
        [FieldOffset(Offset = "0x20")]
        public static Func<int, int, int> _003C_003E9__62_1;

        [Token(Token = "0x6018FEF")]
        [Address(RVA = "0x19D4D40", Offset = "0x19D3740", VA = "0x1819D4D40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FEF token=0x6018FEF RVA=0x19D4D40");
        }

        [Token(Token = "0x6018FF0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FF0 token=0x6018FF0 RVA=0x6C2000");
        }

        [Token(Token = "0x6018FF1")]
        [Address(RVA = "0x19D4DE0", Offset = "0x19D37E0", VA = "0x1819D4DE0")]
        internal int _003CCalculateIdentity_003Eb__61_0(object field)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FF1 token=0x6018FF1 RVA=0x19D4DE0");
        }

        [Token(Token = "0x6018FF2")]
        [Address(RVA = "0x19D4E10", Offset = "0x19D3810", VA = "0x1819D4E10")]
        internal int _003CCalculateIdentity_003Eb__61_1(int current, int hashCode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FF2 token=0x6018FF2 RVA=0x19D4E10");
        }

        [Token(Token = "0x6018FF3")]
        [Address(RVA = "0x19D4DE0", Offset = "0x19D37E0", VA = "0x1819D4DE0")]
        internal int _003CCalculateIdentity_003Eb__62_0(object field)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FF3 token=0x6018FF3 RVA=0x19D4DE0");
        }

        [Token(Token = "0x6018FF4")]
        [Address(RVA = "0x19D4E10", Offset = "0x19D3810", VA = "0x1819D4E10")]
        internal int _003CCalculateIdentity_003Eb__62_1(int current, int hashCode)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FF4 token=0x6018FF4 RVA=0x19D4E10");
        }
    }

    [Token(Token = "0x40154A6")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private MongoID id__BackingField;

    [Token(Token = "0x40154A7")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float value__BackingField;

    [Token(Token = "0x40154A8")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private ECompareMethod compareMethod__BackingField;

    [Token(Token = "0x40154A9")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("visibilityConditions")]
    public Condition[] VisibilityConditions;

    [Token(Token = "0x40154AA")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int index__BackingField;

    [Token(Token = "0x40154AB")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private MongoID? ParentId__BackingField;

    [Token(Token = "0x40154AC")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private bool DynamicLocale__BackingField;

    [Token(Token = "0x40154AD")]
    [FieldOffset(Offset = "0x61")]
    [JsonProperty("isNecessary")]
    private bool _isNecessary;

    [Token(Token = "0x40154AE")]
    [FieldOffset(Offset = "0x64")]
    private int _identity;

    [Token(Token = "0x40154AF")]
    [FieldOffset(Offset = "0x68")]
    public readonly UpdatableBindableList<Condition> ChildConditions;

    [Token(Token = "0x40154B0")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private bool ResetOnSessionEnd__BackingField;

    [Token(Token = "0x40154B1")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private MongoID? QuestNoteId__BackingField;

    [Token(Token = "0x40154B2")]
    [FieldOffset(Offset = "0x98")]
    [JsonProperty("fromTraderId")]
    public MongoID? FromTraderId;

    [Token(Token = "0x40154B3")]
    [FieldOffset(Offset = "0xB8")]
    [JsonProperty("entryPoint")]
    public EDialogEntryPoint? EntryPointSource;

    [Token(Token = "0x40154B4")]
    [FieldOffset(Offset = "0xC0")]
    [JsonProperty("dialogId")]
    public MongoID? DialogId;

    [Token(Token = "0x17003E5A")]
    [JsonProperty]
    public MongoID id
    {
        [Token(Token = "0x6018FCC")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FCC token=0x6018FCC RVA=0x7FA000"); }
        [Token(Token = "0x6018FCD")]
        [Address(RVA = "0x7FA020", Offset = "0x7F8A20", VA = "0x1807FA020")]
        [CompilerGenerated]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FCD token=0x6018FCD RVA=0x7FA020"); }
    }

    [Token(Token = "0x17003E5B")]
    [DefaultValue(1)]
    [JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public virtual float value
    {
        [Token(Token = "0x6018FCE")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018FCE nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.value__BackingField;
        }
        [Token(Token = "0x6018FCF")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60", Slot = "7")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06018FCF nativeRVA=0x8BCB60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.value__BackingField = value;
        }
    }

    [Token(Token = "0x17003E5C")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(ECompareMethod.MoreOrEqual)]
    public ECompareMethod compareMethod
    {
        [Token(Token = "0x6018FD0")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018FD0 nativeRVA=0x871A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.compareMethod__BackingField;
        }
        [Token(Token = "0x6018FD1")]
        [Address(RVA = "0x871A60", Offset = "0x870460", VA = "0x180871A60")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06018FD1 nativeRVA=0x871A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.compareMethod__BackingField = value;
        }
    }

    [Token(Token = "0x17003E5D")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int index
    {
        [Token(Token = "0x6018FD2")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018FD2 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.index__BackingField;
        }
        [Token(Token = "0x6018FD3")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06018FD3 nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.index__BackingField = value;
        }
    }

    [Token(Token = "0x17003E5E")]
    [JsonProperty("parentId")]
    public MongoID? ParentId
    {
        [Token(Token = "0x6018FD4")]
        [Address(RVA = "0x1299B30", Offset = "0x1298530", VA = "0x181299B30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FD4 token=0x6018FD4 RVA=0x1299B30"); }
        [Token(Token = "0x6018FD5")]
        [Address(RVA = "0x1299B50", Offset = "0x1298550", VA = "0x181299B50")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FD5 token=0x6018FD5 RVA=0x1299B50"); }
    }

    [Token(Token = "0x17003E5F")]
    [JsonProperty("dynamicLocale")]
    public bool DynamicLocale
    {
        [Token(Token = "0x6018FD6")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018FD6 nativeRVA=0x8C8230.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DynamicLocale__BackingField;
        }
        [Token(Token = "0x6018FD7")]
        [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x06018FD7 nativeRVA=0x7A4C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DynamicLocale__BackingField = value;
        }
    }

    [Token(Token = "0x17003E60")]
    [JsonIgnore]
    public bool IsNecessary
    {
        [Token(Token = "0x6018FD8")]
        [Address(RVA = "0x19D3B30", Offset = "0x19D2530", VA = "0x1819D3B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FD8 token=0x6018FD8 RVA=0x19D3B30"); }
    }

    [Token(Token = "0x17003E61")]
    public bool FirstLevel
    {
        [Token(Token = "0x6018FD9")]
        [Address(RVA = "0x19D3B80", Offset = "0x19D2580", VA = "0x1819D3B80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FD9 token=0x6018FD9 RVA=0x19D3B80"); }
    }

    [Token(Token = "0x17003E62")]
    [JsonIgnore]
    public virtual bool Reversible
    {
        [Token(Token = "0x6018FDA")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "8")]
        get
        {
            // Reimplemented token=0x06018FDA nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003E63")]
    [JsonIgnore]
    public virtual string FormattedDescription
    {
        [Token(Token = "0x6018FDB")]
        [Address(RVA = "0x19D3BC0", Offset = "0x19D25C0", VA = "0x1819D3BC0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FDB token=0x6018FDB RVA=0x19D3BC0"); }
    }

    [Token(Token = "0x17003E64")]
    private string HintLocale
    {
        [Token(Token = "0x6018FDC")]
        [Address(RVA = "0x19D3CA0", Offset = "0x19D26A0", VA = "0x1819D3CA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FDC token=0x6018FDC RVA=0x19D3CA0"); }
    }

    [Token(Token = "0x17003E65")]
    [JsonIgnore]
    public string FormattedHint
    {
        [Token(Token = "0x6018FDD")]
        [Address(RVA = "0x19D3D50", Offset = "0x19D2750", VA = "0x1819D3D50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FDD token=0x6018FDD RVA=0x19D3D50"); }
    }

    [Token(Token = "0x17003E66")]
    [JsonIgnore]
    public bool HasHint
    {
        [Token(Token = "0x6018FDE")]
        [Address(RVA = "0x19D3E00", Offset = "0x19D2800", VA = "0x1819D3E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FDE token=0x6018FDE RVA=0x19D3E00"); }
    }

    [Token(Token = "0x17003E67")]
    [JsonIgnore]
    public virtual bool HiddenByDefault
    {
        [Token(Token = "0x6018FDF")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get
        {
            // Reimplemented token=0x06018FDF nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003E68")]
    [JsonProperty("oneSessionOnly")]
    public virtual bool ResetOnSessionEnd
    {
        [Token(Token = "0x6018FE0")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018FE0 nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResetOnSessionEnd__BackingField;
        }
        [Token(Token = "0x6018FE1")]
        [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990", Slot = "12")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018FE1 nativeRVA=0xE26990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ResetOnSessionEnd__BackingField = value;
        }
    }

    [Token(Token = "0x17003E69")]
    [JsonProperty("questNoteId")]
    public MongoID? QuestNoteId
    {
        [Token(Token = "0x6018FE2")]
        [Address(RVA = "0x19D3ED0", Offset = "0x19D28D0", VA = "0x1819D3ED0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE2 token=0x6018FE2 RVA=0x19D3ED0"); }
        [Token(Token = "0x6018FE3")]
        [Address(RVA = "0x19D3EF0", Offset = "0x19D28F0", VA = "0x1819D3EF0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE3 token=0x6018FE3 RVA=0x19D3EF0"); }
    }

    [Token(Token = "0x17003E6A")]
    [JsonIgnore]
    public bool IsHiddenValue
    {
        [Token(Token = "0x6018FE4")]
        [Address(RVA = "0x19D3F60", Offset = "0x19D2960", VA = "0x1819D3F60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE4 token=0x6018FE4 RVA=0x19D3F60"); }
    }

    [Token(Token = "0x17003E6B")]
    [JsonIgnore]
    public virtual bool SaveCompletionOnBacked
    {
        [Token(Token = "0x6018FE5")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x06018FE5 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6018FE6")]
    [Address(RVA = "0x19D3F90", Offset = "0x19D2990", VA = "0x1819D3F90", Slot = "14")]
    public virtual bool HasIdentity(int identity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE6 token=0x6018FE6 RVA=0x19D3F90");
    }

    [Token(Token = "0x6018FE7")]
    [Address(RVA = "0x19D3FE0", Offset = "0x19D29E0", VA = "0x1819D3FE0", Slot = "15")]
    protected virtual List<object> IdentityFields()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE7 token=0x6018FE7 RVA=0x19D3FE0");
    }

    [Token(Token = "0x6018FE8")]
    [Address(RVA = "0x19D4080", Offset = "0x19D2A80", VA = "0x1819D4080")]
    public static int CalculateIdentity(object[] fields)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE8 token=0x6018FE8 RVA=0x19D4080");
    }

    [Token(Token = "0x6018FE9")]
    [Address(RVA = "0x19D43E0", Offset = "0x19D2DE0", VA = "0x1819D43E0")]
    protected static int CalculateIdentity(List<object> fields)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FE9 token=0x6018FE9 RVA=0x19D43E0");
    }

    [Token(Token = "0x6018FEA")]
    [Address(RVA = "0x19D4740", Offset = "0x19D3140", VA = "0x1819D4740", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FEA token=0x6018FEA RVA=0x19D4740");
    }

    [Token(Token = "0x6018FEB")]
    [Address(RVA = "0x19D49A0", Offset = "0x19D33A0", VA = "0x1819D49A0", Slot = "4")]
    public bool Compare(Condition other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FEB token=0x6018FEB RVA=0x19D49A0");
    }

    [Token(Token = "0x6018FEC")]
    [Address(RVA = "0x19D4A90", Offset = "0x19D3490", VA = "0x1819D4A90", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FEC token=0x6018FEC RVA=0x19D4A90");
    }

    [Token(Token = "0x6018FED")]
    [Address(RVA = "0x19D4B00", Offset = "0x19D3500", VA = "0x1819D4B00", Slot = "5")]
    public void UpdateFromAnotherItem(Condition other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FED token=0x6018FED RVA=0x19D4B00");
    }

    [Token(Token = "0x6018FEE")]
    [Address(RVA = "0x19D4BC0", Offset = "0x19D35C0", VA = "0x1819D4BC0")]
    protected Condition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018FEE token=0x6018FEE RVA=0x19D4BC0");
    }
}
