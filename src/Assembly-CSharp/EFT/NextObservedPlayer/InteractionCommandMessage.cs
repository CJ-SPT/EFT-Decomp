// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D6")]
public class InteractionCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E78D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private bool ResetGesture__BackingField;

    [Token(Token = "0x400E78E")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private EInteraction Interaction__BackingField;

    [Token(Token = "0x17002790")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104F6")]
        [Address(RVA = "0xF0FB00", Offset = "0xF0E500", VA = "0x180F0FB00", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F6 token=0x60104F6 RVA=0xF0FB00"); }
    }

    [Token(Token = "0x17002791")]
    public bool ResetGesture
    {
        [Token(Token = "0x60104F7")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060104F7 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResetGesture__BackingField;
        }
        [Token(Token = "0x60104F8")]
        [Address(RVA = "0x805040", Offset = "0x803A40", VA = "0x180805040")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060104F8 nativeRVA=0x805040.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ResetGesture__BackingField = value;
        }
    }

    [Token(Token = "0x17002792")]
    public EInteraction Interaction
    {
        [Token(Token = "0x60104F9")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060104F9 nativeRVA=0xDBB600.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Interaction__BackingField;
        }
        [Token(Token = "0x60104FA")]
        [Address(RVA = "0xF0A6B0", Offset = "0xF090B0", VA = "0x180F0A6B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060104FA nativeRVA=0xF0A6B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Interaction__BackingField = value;
        }
    }

    [Token(Token = "0x60104FB")]
    [Address(RVA = "0xF0FB10", Offset = "0xF0E510", VA = "0x180F0FB10")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104FB token=0x60104FB RVA=0xF0FB10");
    }

    [Token(Token = "0x60104FC")]
    [Address(RVA = "0xF0FB50", Offset = "0xF0E550", VA = "0x180F0FB50", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104FC token=0x60104FC RVA=0xF0FB50");
    }

    [Token(Token = "0x60104FD")]
    [Address(RVA = "0xF0FBF0", Offset = "0xF0E5F0", VA = "0x180F0FBF0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104FD token=0x60104FD RVA=0xF0FBF0");
    }

    [Token(Token = "0x60104FE")]
    [Address(RVA = "0xF0FC90", Offset = "0xF0E690", VA = "0x180F0FC90", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104FE token=0x60104FE RVA=0xF0FC90");
    }

    [Token(Token = "0x60104FF")]
    [Address(RVA = "0xF0FCF0", Offset = "0xF0E6F0", VA = "0x180F0FCF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104FF token=0x60104FF RVA=0xF0FCF0");
    }

    [Token(Token = "0x6010500")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InteractionCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010500 token=0x6010500 RVA=0x6C2000");
    }
}
