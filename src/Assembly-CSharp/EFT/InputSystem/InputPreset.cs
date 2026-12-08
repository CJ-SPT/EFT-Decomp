// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002347")]
public class InputPreset
{
    [Serializable]
    [Token(Token = "0x2002348")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CA99")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CA9A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AxisGroup.AxisPair, bool> _003C_003E9__8_0;

        [Token(Token = "0x600E125")]
        [Address(RVA = "0xC79960", Offset = "0xC78360", VA = "0x180C79960")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E125 token=0x600E125 RVA=0xC79960");
        }

        [Token(Token = "0x600E126")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E126 token=0x600E126 RVA=0x6C2000");
        }

        [Token(Token = "0x600E127")]
        [Address(RVA = "0xC79A00", Offset = "0xC78400", VA = "0x180C79A00")]
        internal bool _003CUpdateBindings_003Eb__8_0(AxisGroup.AxisPair axisPair)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E127 token=0x600E127 RVA=0xC79A00");
        }
    }

    [Token(Token = "0x2002349")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x400CA9B")]
        [FieldOffset(Offset = "0x10")]
        public InputAxisCombination axisCombination;

        [Token(Token = "0x400CA9C")]
        [FieldOffset(Offset = "0x18")]
        public Func<InputKeyCombination, bool> _003C_003E9__1;

        [Token(Token = "0x600E128")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E128 token=0x600E128 RVA=0x6C2000");
        }

        [Token(Token = "0x600E129")]
        [Address(RVA = "0xC79AD0", Offset = "0xC784D0", VA = "0x180C79AD0")]
        internal bool _003CUpdateBindings_003Eb__1(InputKeyCombination keyCombination)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E129 token=0x600E129 RVA=0xC79AD0");
        }
    }

    [Token(Token = "0x400CA93")]
    [FieldOffset(Offset = "0x10")]
    private InputKeyCombination[] _inputKeyCombinations;

    [Token(Token = "0x400CA94")]
    [FieldOffset(Offset = "0x18")]
    private InputAxisCombination[] _inputAxisCombinations;

    [Token(Token = "0x400CA95")]
    [FieldOffset(Offset = "0x20")]
    private InputCombination[] _workingKeyCombinations;

    [Token(Token = "0x400CA96")]
    [FieldOffset(Offset = "0x28")]
    private InputAxisCombination[] _workingAxisCombinations;

    [Token(Token = "0x400CA97")]
    [FieldOffset(Offset = "0x30")]
    private IInputUpdater[] _updateInputs;

    [Token(Token = "0x400CA98")]
    [FieldOffset(Offset = "0x38")]
    private IInputUpdater[] _laterUpdateInputs;

    [Token(Token = "0x600E120")]
    [Address(RVA = "0xC77290", Offset = "0xC75C90", VA = "0x180C77290")]
    public void SetAxis(params InputAxisCombination[] axisCombinations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E120 token=0x600E120 RVA=0xC77290");
    }

    [Token(Token = "0x600E121")]
    [Address(RVA = "0xC775A0", Offset = "0xC75FA0", VA = "0x180C775A0")]
    public void SetCombinations(float doubleClickTimeout, params InputKeyCombination[] combinations)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E121 token=0x600E121 RVA=0xC775A0");
    }

    [Token(Token = "0x600E122")]
    [Address(RVA = "0xC778B0", Offset = "0xC762B0", VA = "0x180C778B0")]
    public void UpdateBindings(KeyGroup[] keyGroups, AxisGroup[] axisGroups, float doubleClickTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E122 token=0x600E122 RVA=0xC778B0");
    }

    [Token(Token = "0x600E123")]
    [Address(RVA = "0xC795D0", Offset = "0xC77FD0", VA = "0x180C795D0")]
    public void UpdateInput(List<ECommand> commands, float[] axis, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E123 token=0x600E123 RVA=0xC795D0");
    }

    [Token(Token = "0x600E124")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InputPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E124 token=0x600E124 RVA=0x6C2000");
    }
}
