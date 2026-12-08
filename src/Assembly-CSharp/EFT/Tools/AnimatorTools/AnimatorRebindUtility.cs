// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Tools.AnimatorTools;

[Token(Token = "0x20033C7")]
public static class AnimatorRebindUtility
{
    [Token(Token = "0x20033C8")]
    private struct AnimatorParamData
    {
        [Token(Token = "0x20033C9")]
        private enum EValueType
        {
            [Token(Token = "0x40109B9")]
            None = -1,

            [Token(Token = "0x40109BA")]
            Bool,

            [Token(Token = "0x40109BB")]
            Int,

            [Token(Token = "0x40109BC")]
            Float,

            [Token(Token = "0x40109BD")]
            Trigger,

            [Token(Token = "0x40109BE")]
            EValueTypeValuesCount,
        }

        [Token(Token = "0x20033CA")]
        private delegate void SetterDelegate(Animator animator, AnimatorParamData paramData);

        [Token(Token = "0x40109B2")]
        [FieldOffset(Offset = "0x0")]
        private static readonly SetterDelegate[] _SETTER_DELEGATES;

        [Token(Token = "0x40109B3")]
        [FieldOffset(Offset = "0x0")]
        private readonly int _hash;

        [Token(Token = "0x40109B4")]
        [FieldOffset(Offset = "0x4")]
        private readonly bool _bool;

        [Token(Token = "0x40109B5")]
        [FieldOffset(Offset = "0x8")]
        private readonly int _int;

        [Token(Token = "0x40109B6")]
        [FieldOffset(Offset = "0xC")]
        private readonly float _float;

        [Token(Token = "0x40109B7")]
        [FieldOffset(Offset = "0x10")]
        private readonly EValueType _valueType;

        [Token(Token = "0x6013A39")]
        [Address(RVA = "0x127EAA0", Offset = "0x127D4A0", VA = "0x18127EAA0")]
        private static void SetBool(Animator animator, AnimatorParamData paramData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A39 token=0x6013A39 RVA=0x127EAA0");
        }

        [Token(Token = "0x6013A3A")]
        [Address(RVA = "0x127EAD0", Offset = "0x127D4D0", VA = "0x18127EAD0")]
        private static void SetInt(Animator animator, AnimatorParamData paramData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3A token=0x6013A3A RVA=0x127EAD0");
        }

        [Token(Token = "0x6013A3B")]
        [Address(RVA = "0x127EB00", Offset = "0x127D500", VA = "0x18127EB00")]
        private static void SetFloat(Animator animator, AnimatorParamData paramData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3B token=0x6013A3B RVA=0x127EB00");
        }

        [Token(Token = "0x6013A3C")]
        [Address(RVA = "0x127EB30", Offset = "0x127D530", VA = "0x18127EB30")]
        private static void SetTrigger(Animator animator, AnimatorParamData paramData)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3C token=0x6013A3C RVA=0x127EB30");
        }

        [Token(Token = "0x6013A3D")]
        [Address(RVA = "0x127EB50", Offset = "0x127D550", VA = "0x18127EB50")]
        static AnimatorParamData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3D token=0x6013A3D RVA=0x127EB50");
        }

        [Token(Token = "0x6013A3E")]
        [Address(RVA = "0x127ED90", Offset = "0x127D790", VA = "0x18127ED90")]
        public AnimatorParamData(Animator animator, AnimatorControllerParameter parameter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3E token=0x6013A3E RVA=0x127ED90");
        }

        [Token(Token = "0x6013A3F")]
        [Address(RVA = "0x127EED0", Offset = "0x127D8D0", VA = "0x18127EED0")]
        public void SetParam(Animator animator)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A3F token=0x6013A3F RVA=0x127EED0");
        }
    }

    [Token(Token = "0x40109B0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<AnimatorStateInfo> AnimatorStateInfos;

    [Token(Token = "0x40109B1")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<AnimatorParamData> AnimatorParamDatas;

    [Token(Token = "0x6013A37")]
    [Address(RVA = "0x127E070", Offset = "0x127CA70", VA = "0x18127E070")]
    public static void RebindAnimatorWithStateRcovering(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A37 token=0x6013A37 RVA=0x127E070");
    }

    [Token(Token = "0x6013A38")]
    [Address(RVA = "0x127E840", Offset = "0x127D240", VA = "0x18127E840")]
    static AnimatorRebindUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013A38 token=0x6013A38 RVA=0x127E840");
    }
}
