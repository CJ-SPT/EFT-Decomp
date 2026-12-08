// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem;

[Token(Token = "0x20013DC")]
public static class AnimatorStatesManager
{
    [Serializable]
    [Token(Token = "0x20013DD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40078FC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40078FD")]
        [FieldOffset(Offset = "0x8")]
        public static Comparison<AbstractInnerStateMachine> _003C_003E9__4_0;

        [Token(Token = "0x40078FE")]
        [FieldOffset(Offset = "0x10")]
        public static Comparison<AbstractAnimatorControllerState> _003C_003E9__8_0;

        [Token(Token = "0x40078FF")]
        [FieldOffset(Offset = "0x18")]
        public static Comparison<AnimatorControllerTransition> _003C_003E9__11_0;

        [Token(Token = "0x60080BB")]
        [Address(RVA = "0x232ED70", Offset = "0x232D770", VA = "0x18232ED70")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BB token=0x60080BB RVA=0x232ED70");
        }

        [Token(Token = "0x60080BC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BC token=0x60080BC RVA=0x6C2000");
        }

        [Token(Token = "0x60080BD")]
        [Address(RVA = "0x232EE10", Offset = "0x232D810", VA = "0x18232EE10")]
        internal int _003CAddStateMachine_003Eb__4_0(AbstractInnerStateMachine m1, AbstractInnerStateMachine m2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BD token=0x60080BD RVA=0x232EE10");
        }

        [Token(Token = "0x60080BE")]
        [Address(RVA = "0x232EE10", Offset = "0x232D810", VA = "0x18232EE10")]
        internal int _003CSortStates_003Eb__8_0(AbstractAnimatorControllerState s1, AbstractAnimatorControllerState s2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BE token=0x60080BE RVA=0x232EE10");
        }

        [Token(Token = "0x60080BF")]
        [Address(RVA = "0x232EE90", Offset = "0x232D890", VA = "0x18232EE90")]
        internal int _003CSortTransitions_003Eb__11_0(AnimatorControllerTransition t1, AnimatorControllerTransition t2)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BF token=0x60080BF RVA=0x232EE90");
        }
    }

    [Token(Token = "0x60080AD")]
    [Address(RVA = "0x232DE40", Offset = "0x232C840", VA = "0x18232DE40")]
    public static void AddParameter(this FastAnimatorController controllerData, AnimatorParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AD token=0x60080AD RVA=0x232DE40");
    }

    [Token(Token = "0x60080AE")]
    [Address(RVA = "0x232DF40", Offset = "0x232C940", VA = "0x18232DF40")]
    public static void RemoveParameter(this FastAnimatorController controllerData, AnimatorParameter parameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AE token=0x60080AE RVA=0x232DF40");
    }

    [Token(Token = "0x60080AF")]
    [Address(RVA = "0x232E000", Offset = "0x232CA00", VA = "0x18232E000")]
    public static void AddLayer(this FastAnimatorController controllerData, LayerStateMachine layerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080AF token=0x60080AF RVA=0x232E000");
    }

    [Token(Token = "0x60080B0")]
    [Address(RVA = "0x232E100", Offset = "0x232CB00", VA = "0x18232E100")]
    public static void RemoveLayer(this FastAnimatorController controllerData, LayerStateMachine layerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B0 token=0x60080B0 RVA=0x232E100");
    }

    [Token(Token = "0x60080B1")]
    [Address(RVA = "0x232E1C0", Offset = "0x232CBC0", VA = "0x18232E1C0")]
    public static void AddStateMachine(this AbstractInnerStateMachine parentInnerStateMachine, StateMachine childInnerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B1 token=0x60080B1 RVA=0x232E1C0");
    }

    [Token(Token = "0x60080B2")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    private static bool CyclesCheck(AbstractInnerStateMachine parent, StateMachine child)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B2 token=0x60080B2 RVA=0x746A10");
    }

    [Token(Token = "0x60080B3")]
    [Address(RVA = "0x232E4B0", Offset = "0x232CEB0", VA = "0x18232E4B0")]
    public static void RemoveStateMachine(this AbstractInnerStateMachine innerStateMachine, StateMachine layerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B3 token=0x60080B3 RVA=0x232E4B0");
    }

    [Token(Token = "0x60080B4")]
    [Address(RVA = "0x232E570", Offset = "0x232CF70", VA = "0x18232E570")]
    public static void AddState(this AbstractInnerStateMachine stateMachine, AbstractAnimatorControllerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B4 token=0x60080B4 RVA=0x232E570");
    }

    [Token(Token = "0x60080B5")]
    [Address(RVA = "0x232E670", Offset = "0x232D070", VA = "0x18232E670")]
    public static void SortStates(this AbstractInnerStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B5 token=0x60080B5 RVA=0x232E670");
    }

    [Token(Token = "0x60080B6")]
    [Address(RVA = "0x232E870", Offset = "0x232D270", VA = "0x18232E870")]
    public static void RemoveState(this AbstractInnerStateMachine stateMachine, AbstractAnimatorControllerState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B6 token=0x60080B6 RVA=0x232E870");
    }

    [Token(Token = "0x60080B7")]
    [Address(RVA = "0x232E930", Offset = "0x232D330", VA = "0x18232E930")]
    public static void AddTransition(this AbstractAnimatorControllerState stateMachine, AnimatorControllerTransition transition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B7 token=0x60080B7 RVA=0x232E930");
    }

    [Token(Token = "0x60080B8")]
    [Address(RVA = "0x232EA30", Offset = "0x232D430", VA = "0x18232EA30")]
    public static void SortTransitions(this AbstractAnimatorControllerState stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B8 token=0x60080B8 RVA=0x232EA30");
    }

    [Token(Token = "0x60080B9")]
    [Address(RVA = "0x232EC30", Offset = "0x232D630", VA = "0x18232EC30")]
    public static void RemoveTransition(this AbstractAnimatorControllerState stateMachine, AnimatorControllerTransition transition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080B9 token=0x60080B9 RVA=0x232EC30");
    }

    [Token(Token = "0x60080BA")]
    [Address(RVA = "0x232ECC0", Offset = "0x232D6C0", VA = "0x18232ECC0")]
    public static void AddBehavior(this AbstractState abstractState, FastStateBehavior behavior)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060080BA token=0x60080BA RVA=0x232ECC0");
    }
}
