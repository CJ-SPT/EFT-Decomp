// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Serializable]
[Token(Token = "0x200118D")]
public sealed class AudioTriggerArea : ServerRoomColliderArea
{
    [Token(Token = "0x4006BD0")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x170011B2")]
    public override string Description
    {
        [Token(Token = "0x6007471")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007471 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x6007472")]
    [Address(RVA = "0x220C6D0", Offset = "0x220B0D0", VA = "0x18220C6D0")]
    public AudioTriggerArea()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007472 token=0x6007472 RVA=0x220C6D0");
    }
}
