// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002675")]
public class Stage
{
    [Serializable]
    [Token(Token = "0x2002676")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400D783")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400D784")]
        [FieldOffset(Offset = "0x8")]
        public static Func<RelatedData> _003C_003E9__2_0;

        [Token(Token = "0x400D785")]
        [FieldOffset(Offset = "0x10")]
        public static Func<RelatedData> _003C_003E9__2_8;

        [Token(Token = "0x600F11B")]
        [Address(RVA = "0xDC29A0", Offset = "0xDC13A0", VA = "0x180DC29A0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11B token=0x600F11B RVA=0xDC29A0");
        }

        [Token(Token = "0x600F11C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11C token=0x600F11C RVA=0x6C2000");
        }

        [Token(Token = "0x600F11D")]
        [Address(RVA = "0xDC2A40", Offset = "0xDC1440", VA = "0x180DC2A40")]
        internal RelatedData _003Cget_Data_003Eb__2_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11D token=0x600F11D RVA=0xDC2A40");
        }

        [Token(Token = "0x600F11E")]
        [Address(RVA = "0xDC2A80", Offset = "0xDC1480", VA = "0x180DC2A80")]
        internal RelatedData _003Cget_Data_003Eb__2_8()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11E token=0x600F11E RVA=0xDC2A80");
        }
    }

    [Token(Token = "0x400D76E")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<EPanelType, Func<RelatedData>> _data;

    [Token(Token = "0x400D76F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("requirements")]
    public RelatedRequirements Requirements;

    [Token(Token = "0x400D770")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("bonuses")]
    public RelatedBonuses Bonuses;

    [Token(Token = "0x400D771")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("constructionTime")]
    public RelatedConstructionTime ConstructionTime;

    [Token(Token = "0x400D772")]
    [FieldOffset(Offset = "0x30")]
    public RelatedBoost Boost;

    [Token(Token = "0x400D773")]
    [FieldOffset(Offset = "0x38")]
    public RelatedFuelSupply FuelSupply;

    [Token(Token = "0x400D774")]
    [FieldOffset(Offset = "0x40")]
    public RelatedProduction Production;

    [Token(Token = "0x400D775")]
    [FieldOffset(Offset = "0x48")]
    public RelatedImprovement Improvements;

    [Token(Token = "0x400D776")]
    [FieldOffset(Offset = "0x50")]
    public RelatedSounds Sounds;

    [Token(Token = "0x400D777")]
    [FieldOffset(Offset = "0x58")]
    public RelatedQteData QteData;

    [Token(Token = "0x400D778")]
    [FieldOffset(Offset = "0x60")]
    [HideInInspector]
    public RelatedInteractions Interactions;

    [Token(Token = "0x400D779")]
    [FieldOffset(Offset = "0x68")]
    [HideInInspector]
    public RelatedProduction Decryption;

    [Token(Token = "0x400D77A")]
    [FieldOffset(Offset = "0x70")]
    public RelatedCustomPrefabData CustomPrefab;

    [Token(Token = "0x400D77B")]
    [FieldOffset(Offset = "0x78")]
    [MinValue(0f)]
    public float HideoutProgress;

    [Token(Token = "0x400D77C")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private DateTime StartTime__BackingField;

    [Token(Token = "0x400D77D")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private int Level__BackingField;

    [Token(Token = "0x400D77E")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private bool ActionGoing__BackingField;

    [Token(Token = "0x400D77F")]
    [FieldOffset(Offset = "0x8D")]
    [CompilerGenerated]
    private bool Waiting__BackingField;

    [Token(Token = "0x400D780")]
    [FieldOffset(Offset = "0x8E")]
    [CompilerGenerated]
    private bool ActionReady__BackingField;

    [Token(Token = "0x400D781")]
    [FieldOffset(Offset = "0x8F")]
    [CompilerGenerated]
    private bool AutoUpgrade__BackingField;

    [Token(Token = "0x400D782")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool DisplayInterface__BackingField;

    [Token(Token = "0x17002302")]
    [JsonIgnore]
    public Dictionary<EPanelType, Func<RelatedData>> Data
    {
        [Token(Token = "0x600F100")]
        [Address(RVA = "0xDC1800", Offset = "0xDC0200", VA = "0x180DC1800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F100 token=0x600F100 RVA=0xDC1800"); }
    }

    [Token(Token = "0x17002303")]
    public DateTime StartTime
    {
        [Token(Token = "0x600F101")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F101 token=0x600F101 RVA=0x702D60"); }
        [Token(Token = "0x600F102")]
        [Address(RVA = "0xDC1F80", Offset = "0xDC0980", VA = "0x180DC1F80")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F102 token=0x600F102 RVA=0xDC1F80"); }
    }

    [Token(Token = "0x17002304")]
    public int Level
    {
        [Token(Token = "0x600F103")]
        [Address(RVA = "0xD02510", Offset = "0xD00F10", VA = "0x180D02510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F103 nativeRVA=0xD02510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Level__BackingField;
        }
        [Token(Token = "0x600F104")]
        [Address(RVA = "0xDC1F90", Offset = "0xDC0990", VA = "0x180DC1F90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F104 nativeRVA=0xDC1F90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Level__BackingField = value;
        }
    }

    [Token(Token = "0x17002305")]
    public bool ActionGoing
    {
        [Token(Token = "0x600F105")]
        [Address(RVA = "0x8958C0", Offset = "0x8942C0", VA = "0x1808958C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F105 nativeRVA=0x8958C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActionGoing__BackingField;
        }
        [Token(Token = "0x600F106")]
        [Address(RVA = "0x8958D0", Offset = "0x8942D0", VA = "0x1808958D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F106 nativeRVA=0x8958D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ActionGoing__BackingField = value;
        }
    }

    [Token(Token = "0x17002306")]
    public bool Waiting
    {
        [Token(Token = "0x600F107")]
        [Address(RVA = "0xBE75A0", Offset = "0xBE5FA0", VA = "0x180BE75A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F107 nativeRVA=0xBE75A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Waiting__BackingField;
        }
        [Token(Token = "0x600F108")]
        [Address(RVA = "0xBE75B0", Offset = "0xBE5FB0", VA = "0x180BE75B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F108 nativeRVA=0xBE75B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Waiting__BackingField = value;
        }
    }

    [Token(Token = "0x17002307")]
    public bool ActionReady
    {
        [Token(Token = "0x600F109")]
        [Address(RVA = "0xC20EE0", Offset = "0xC1F8E0", VA = "0x180C20EE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F109 nativeRVA=0xC20EE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ActionReady__BackingField;
        }
        [Token(Token = "0x600F10A")]
        [Address(RVA = "0xC20EF0", Offset = "0xC1F8F0", VA = "0x180C20EF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F10A nativeRVA=0xC20EF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ActionReady__BackingField = value;
        }
    }

    [Token(Token = "0x17002308")]
    public bool AutoUpgrade
    {
        [Token(Token = "0x600F10B")]
        [Address(RVA = "0xDC1FA0", Offset = "0xDC09A0", VA = "0x180DC1FA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F10B nativeRVA=0xDC1FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AutoUpgrade__BackingField;
        }
        [Token(Token = "0x600F10C")]
        [Address(RVA = "0xDC1FB0", Offset = "0xDC09B0", VA = "0x180DC1FB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F10C nativeRVA=0xDC1FB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.AutoUpgrade__BackingField = value;
        }
    }

    [Token(Token = "0x17002309")]
    public bool DisplayInterface
    {
        [Token(Token = "0x600F10D")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F10D nativeRVA=0xD53260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisplayInterface__BackingField;
        }
        [Token(Token = "0x600F10E")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F10E nativeRVA=0xDC1FC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DisplayInterface__BackingField = value;
        }
    }

    [Token(Token = "0x600F10F")]
    [Address(RVA = "0xDC1FD0", Offset = "0xDC09D0", VA = "0x180DC1FD0")]
    public void UpdateData(Stage stage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F10F token=0x600F10F RVA=0xDC1FD0");
    }

    [Token(Token = "0x600F110")]
    [Address(RVA = "0xDC2300", Offset = "0xDC0D00", VA = "0x180DC2300")]
    public Stage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F110 token=0x600F110 RVA=0xDC2300");
    }

    [Token(Token = "0x600F111")]
    [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F111 token=0x600F111 RVA=0x765DD0");
    }

    [Token(Token = "0x600F112")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F112 token=0x600F112 RVA=0x7246A0");
    }

    [Token(Token = "0x600F113")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F113 token=0x600F113 RVA=0x710A10");
    }

    [Token(Token = "0x600F114")]
    [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F114 token=0x600F114 RVA=0x78C440");
    }

    [Token(Token = "0x600F115")]
    [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_5()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F115 token=0x600F115 RVA=0x72C150");
    }

    [Token(Token = "0x600F116")]
    [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_6()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F116 token=0x600F116 RVA=0x7397A0");
    }

    [Token(Token = "0x600F117")]
    [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_7()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F117 token=0x600F117 RVA=0x718780");
    }

    [Token(Token = "0x600F118")]
    [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_9()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F118 token=0x600F118 RVA=0x6F3AD0");
    }

    [Token(Token = "0x600F119")]
    [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_10()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F119 token=0x600F119 RVA=0x7227C0");
    }

    [Token(Token = "0x600F11A")]
    [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
    [CompilerGenerated]
    private RelatedData _003Cget_Data_003Eb__2_11()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F11A token=0x600F11A RVA=0x722830");
    }
}
