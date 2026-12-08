// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x2001697")]
public abstract class ItemLabelsBase : ChartSettingItemBase, ISerializationCallbackReceiver
{
    [Token(Token = "0x4008746")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Tooltip("This prefab will be used to create all the text associated with the chart. If the prefab is null no labels will be shown")]
    private Text textPrefab;

    [Token(Token = "0x4008747")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Tooltip(
        " determine the formatting of the label data. when the values are available , you can use the predefined macros : '\\n' for newline , '<?category>' for the current category and '<?group>' for the current group"
    )]
    private TextFormatting textFormat;

    [Token(Token = "0x4008748")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Tooltip("the font size for the labels")]
    private int fontSize;

    [Token(Token = "0x4008749")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Range(1f, 3f)]
    [Tooltip("adjusts the sharpness of the font")]
    private float fontSharpness;

    [Token(Token = "0x400874A")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Tooltip("the seperation of each label from it's origin")]
    private float seperation;

    [Token(Token = "0x400874B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Tooltip("the location of the label relative to the item")]
    private ChartOrientedSize location;

    [Token(Token = "0x17001594")]
    public Text TextPrefab
    {
        [Token(Token = "0x600928E")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600928E nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textPrefab;
        }
        [Token(Token = "0x600928F")]
        [Address(RVA = "0x24CB950", Offset = "0x24CA350", VA = "0x1824CB950")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600928F token=0x600928F RVA=0x24CB950"); }
    }

    [Token(Token = "0x17001595")]
    public TextFormatting TextFormat
    {
        [Token(Token = "0x6009292")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06009292 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.textFormat;
        }
        [Token(Token = "0x6009293")]
        [Address(RVA = "0x24CBC40", Offset = "0x24CA640", VA = "0x1824CBC40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009293 token=0x6009293 RVA=0x24CBC40"); }
    }

    [Token(Token = "0x17001596")]
    public int FontSize
    {
        [Token(Token = "0x6009294")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x06009294 nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fontSize;
        }
        [Token(Token = "0x6009295")]
        [Address(RVA = "0x24CBCB0", Offset = "0x24CA6B0", VA = "0x1824CBCB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009295 token=0x6009295 RVA=0x24CBCB0"); }
    }

    [Token(Token = "0x17001597")]
    public float FontSharpness
    {
        [Token(Token = "0x6009296")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06009296 nativeRVA=0xE486D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fontSharpness;
        }
        [Token(Token = "0x6009297")]
        [Address(RVA = "0x24CBCD0", Offset = "0x24CA6D0", VA = "0x1824CBCD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009297 token=0x6009297 RVA=0x24CBCD0"); }
    }

    [Token(Token = "0x17001598")]
    public float Seperation
    {
        [Token(Token = "0x6009298")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06009298 nativeRVA=0x8613C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.seperation;
        }
        [Token(Token = "0x6009299")]
        [Address(RVA = "0x24CBCF0", Offset = "0x24CA6F0", VA = "0x1824CBCF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009299 token=0x6009299 RVA=0x24CBCF0"); }
    }

    [Token(Token = "0x17001599")]
    public ChartOrientedSize Location
    {
        [Token(Token = "0x600929B")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0600929B nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.location;
        }
        [Token(Token = "0x600929C")]
        [Address(RVA = "0x24CBD50", Offset = "0x24CA750", VA = "0x1824CBD50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600929C token=0x600929C RVA=0x24CBD50"); }
    }

    [Token(Token = "0x6009290")]
    [Address(RVA = "0x24CB9C0", Offset = "0x24CA3C0", VA = "0x1824CB9C0")]
    protected ItemLabelsBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009290 token=0x6009290 RVA=0x24CB9C0");
    }

    [Token(Token = "0x6009291")]
    [Address(RVA = "0x24CBC20", Offset = "0x24CA620", VA = "0x1824CBC20")]
    private void AddChildObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009291 token=0x6009291 RVA=0x24CBC20");
    }

    [Token(Token = "0x600929A")]
    [Address(RVA = "0x24CBD10", Offset = "0x24CA710", VA = "0x1824CBD10", Slot = "18")]
    public virtual void ValidateProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600929A token=0x600929A RVA=0x24CBD10");
    }

    [Token(Token = "0x600929D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600929D token=0x600929D RVA=0x6C2000");
    }

    [Token(Token = "0x600929E")]
    [Address(RVA = "0x24CBC20", Offset = "0x24CA620", VA = "0x1824CBC20", Slot = "17")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600929E token=0x600929E RVA=0x24CBC20");
    }
}
