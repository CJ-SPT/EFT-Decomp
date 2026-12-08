// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001CF7")]
public sealed class VoipSettings
{
    [Token(Token = "0x400AA21")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool MicrophoneChecked__BackingField;

    [Token(Token = "0x400AA22")]
    [FieldOffset(Offset = "0x11")]
    public bool VoipEnabled;

    [Token(Token = "0x400AA23")]
    [FieldOffset(Offset = "0x18")]
    public VoipQualitySettings VoipQualitySettings;

    [Token(Token = "0x400AA24")]
    [FieldOffset(Offset = "0x20")]
    public PushToTalkSettings PushToTalkSettings;

    [Token(Token = "0x400AA25")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static readonly VoipSettings Default__BackingField;

    [Token(Token = "0x17001C9F")]
    public bool MicrophoneChecked
    {
        [Token(Token = "0x600BF3A")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600BF3A nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MicrophoneChecked__BackingField;
        }
        [Token(Token = "0x600BF3B")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600BF3B nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.MicrophoneChecked__BackingField = value;
        }
    }

    [Token(Token = "0x17001CA0")]
    public static VoipSettings Default
    {
        [Token(Token = "0x600BF3C")]
        [Address(RVA = "0x93B6E0", Offset = "0x93A0E0", VA = "0x18093B6E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF3C token=0x600BF3C RVA=0x93B6E0"); }
    }

    [Token(Token = "0x600BF3D")]
    [Address(RVA = "0x93B740", Offset = "0x93A140", VA = "0x18093B740", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF3D token=0x600BF3D RVA=0x93B740");
    }

    [Token(Token = "0x600BF3E")]
    [Address(RVA = "0x93B8F0", Offset = "0x93A2F0", VA = "0x18093B8F0")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF3E token=0x600BF3E RVA=0x93B8F0");
    }

    [Token(Token = "0x600BF3F")]
    [Address(RVA = "0x93BA20", Offset = "0x93A420", VA = "0x18093BA20")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF3F token=0x600BF3F RVA=0x93BA20");
    }

    [Token(Token = "0x600BF40")]
    [Address(RVA = "0x93BD00", Offset = "0x93A700", VA = "0x18093BD00")]
    public VoipSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF40 token=0x600BF40 RVA=0x93BD00");
    }

    [Token(Token = "0x600BF41")]
    [Address(RVA = "0x93BD10", Offset = "0x93A710", VA = "0x18093BD10")]
    static VoipSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BF41 token=0x600BF41 RVA=0x93BD10");
    }
}
