// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI;
using Il2CppDummyDll;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Communications;

[Token(Token = "0x2002398")]
public abstract class Notification
{
    [Token(Token = "0x400CC10")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("type")]
    public ENotificationType Type;

    [Token(Token = "0x400CC11")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("time")]
    public float Time;

    [Token(Token = "0x400CC12")]
    [FieldOffset(Offset = "0x18")]
    [JsonIgnore]
    public ENotificationDurationType Duration;

    [Token(Token = "0x400CC13")]
    [FieldOffset(Offset = "0x1C")]
    [JsonIgnore]
    public EUISoundType? SoundType;

    [Token(Token = "0x400CC14")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool ShowImmediately__BackingField;

    [NonSerialized]
    [Token(Token = "0x400CC15")]
    [FieldOffset(Offset = "0x28")]
    public BindableEvent OnForceHide;

    [Token(Token = "0x17002034")]
    public abstract string Description
    {
        [Token(Token = "0x600E27E")]
        get;
    }

    [Token(Token = "0x17002035")]
    public virtual ENotificationIconType Icon
    {
        [Token(Token = "0x600E27F")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E27F token=0x600E27F RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17002036")]
    public virtual bool ShowNotification
    {
        [Token(Token = "0x600E280")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E280 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002037")]
    public virtual Color? TextColor
    {
        [Token(Token = "0x600E281")]
        [Address(RVA = "0xC92E70", Offset = "0xC91870", VA = "0x180C92E70", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E281 token=0x600E281 RVA=0xC92E70"); }
    }

    [Token(Token = "0x17002038")]
    public virtual Color? BackgroundColor
    {
        [Token(Token = "0x600E282")]
        [Address(RVA = "0xC92E70", Offset = "0xC91870", VA = "0x180C92E70", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E282 token=0x600E282 RVA=0xC92E70"); }
    }

    [Token(Token = "0x17002039")]
    public virtual bool ShowImmediately
    {
        [Token(Token = "0x600E283")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E283 nativeRVA=0x6C3560.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShowImmediately__BackingField;
        }
        [Token(Token = "0x600E284")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E284 nativeRVA=0x6C3570.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ShowImmediately__BackingField = value;
        }
    }

    [Token(Token = "0x600E285")]
    [Address(RVA = "0xC92E80", Offset = "0xC91880", VA = "0x180C92E80", Slot = "11")]
    public virtual BaseNotificationView CreateView(INotificationViewFactory viewFactory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E285 token=0x600E285 RVA=0xC92E80");
    }

    [Token(Token = "0x600E286")]
    [Address(RVA = "0xC92F50", Offset = "0xC91950", VA = "0x180C92F50", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E286 token=0x600E286 RVA=0xC92F50");
    }

    [Token(Token = "0x600E287")]
    [Address(RVA = "0xC93330", Offset = "0xC91D30", VA = "0x180C93330")]
    protected Notification()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E287 token=0x600E287 RVA=0xC93330");
    }
}
