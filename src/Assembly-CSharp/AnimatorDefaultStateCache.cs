// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008D8")]
public class AnimatorDefaultStateCache : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x20008D9")]
    private struct AnimatorParameterDefaultValue
    {
        [Token(Token = "0x4003361")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private int _parameterNameHash;

        [Token(Token = "0x4003362")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private AnimatorControllerParameterType _type;

        [Token(Token = "0x4003363")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        private int _defaultIntValue;

        [Token(Token = "0x4003364")]
        [FieldOffset(Offset = "0xC")]
        [SerializeField]
        private float _defaultFloatValue;

        [Token(Token = "0x4003365")]
        [FieldOffset(Offset = "0x10")]
        [SerializeField]
        private bool _defaultBoolValue;

        [Token(Token = "0x6003E64")]
        [Address(RVA = "0x1D142B0", Offset = "0x1D12CB0", VA = "0x181D142B0")]
        public AnimatorParameterDefaultValue(AnimatorControllerParameter parameter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E64 token=0x6003E64 RVA=0x1D142B0");
        }

        [Token(Token = "0x6003E65")]
        [Address(RVA = "0x1D14310", Offset = "0x1D12D10", VA = "0x181D14310")]
        public static void SetDefaultParameter(AnimatorParameterDefaultValue defaultValue, Animator animator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E65 token=0x6003E65 RVA=0x1D14310");
        }
    }

    [Serializable]
    [Token(Token = "0x20008DA")]
    private struct DefaultLayerState
    {
        [Token(Token = "0x4003366")]
        [FieldOffset(Offset = "0x0")]
        [SerializeField]
        private int _layerIndex;

        [Token(Token = "0x4003367")]
        [FieldOffset(Offset = "0x4")]
        [SerializeField]
        private float _weight;

        [Token(Token = "0x4003368")]
        [FieldOffset(Offset = "0x8")]
        [SerializeField]
        private int _defaultStateHash;

        [Token(Token = "0x6003E66")]
        [Address(RVA = "0x1D143D0", Offset = "0x1D12DD0", VA = "0x181D143D0")]
        public DefaultLayerState(int layerIndex, float weight, int defaultStateHash)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E66 token=0x6003E66 RVA=0x1D143D0");
        }

        [Token(Token = "0x6003E67")]
        [Address(RVA = "0x1D143E0", Offset = "0x1D12DE0", VA = "0x181D143E0")]
        public static void SetDefaultState(DefaultLayerState layerState, Animator animator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E67 token=0x6003E67 RVA=0x1D143E0");
        }
    }

    [Token(Token = "0x400335E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimatorParameterDefaultValue[] _parameters;

    [Token(Token = "0x400335F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private DefaultLayerState[] _layersState;

    [Token(Token = "0x4003360")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x6003E62")]
    [Address(RVA = "0x1D140F0", Offset = "0x1D12AF0", VA = "0x181D140F0")]
    public void SetupDefaultParameter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E62 token=0x6003E62 RVA=0x1D140F0");
    }

    [Token(Token = "0x6003E63")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AnimatorDefaultStateCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003E63 token=0x6003E63 RVA=0x6C3700");
    }
}
