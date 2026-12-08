// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002325")]
public abstract class InputCombination
{
    [Token(Token = "0x400CA4A")]
    public const int SIMULTANEOUS_FIRST_PRIORITY = -2;

    [Token(Token = "0x400CA4B")]
    public const int NO_SPECIAL_PRIORITY = -1;

    [Token(Token = "0x400CA4C")]
    [FieldOffset(Offset = "0x10")]
    public int Order;

    [Token(Token = "0x400CA4D")]
    [FieldOffset(Offset = "0x14")]
    public bool IsImportant;

    [Token(Token = "0x400CA4E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int Priority__BackingField;

    [Token(Token = "0x400CA4F")]
    [FieldOffset(Offset = "0x0")]
    public static EKeyPress[,] MergeMatrix;

    [Token(Token = "0x17001FFB")]
    public int Priority
    {
        [Token(Token = "0x600E096")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E096 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Priority__BackingField;
        }
        [Token(Token = "0x600E097")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600E097 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Priority__BackingField = value;
        }
    }

    [Token(Token = "0x600E098")]
    public abstract int GetInputCount();

    [Token(Token = "0x600E099")]
    public abstract ECommand UpdateCommand(float deltaTime);

    [Token(Token = "0x600E09A")]
    [Address(RVA = "0xC6DE00", Offset = "0xC6C800", VA = "0x180C6DE00", Slot = "6")]
    public virtual bool IsLowerPriority(InputCombination combination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E09A token=0x600E09A RVA=0xC6DE00");
    }

    [Token(Token = "0x600E09B")]
    [Address(RVA = "0xC6DE70", Offset = "0xC6C870", VA = "0x180C6DE70")]
    protected InputCombination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E09B token=0x600E09B RVA=0xC6DE70");
    }

    [Token(Token = "0x600E09C")]
    [Address(RVA = "0xC6DE80", Offset = "0xC6C880", VA = "0x180C6DE80")]
    static InputCombination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E09C token=0x600E09C RVA=0xC6DE80");
    }
}
