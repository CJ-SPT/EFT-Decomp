// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001524")]
public class GenericPoser : Poser
{
    [Serializable]
    [Token(Token = "0x2001525")]
    public class Map
    {
        [Token(Token = "0x40080F0")]
        [FieldOffset(Offset = "0x10")]
        public Transform bone;

        [Token(Token = "0x40080F1")]
        [FieldOffset(Offset = "0x18")]
        public Transform target;

        [Token(Token = "0x40080F2")]
        [FieldOffset(Offset = "0x20")]
        private Vector3 defaultLocalPosition;

        [Token(Token = "0x40080F3")]
        [FieldOffset(Offset = "0x2C")]
        private Quaternion defaultLocalRotation;

        [Token(Token = "0x600893D")]
        [Address(RVA = "0x23FF790", Offset = "0x23FE190", VA = "0x1823FF790")]
        public Map(Transform bone, Transform target)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893D token=0x600893D RVA=0x23FF790");
        }

        [Token(Token = "0x600893E")]
        [Address(RVA = "0x23BF0B0", Offset = "0x23BDAB0", VA = "0x1823BF0B0")]
        public void StoreDefaultState()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893E token=0x600893E RVA=0x23BF0B0");
        }

        [Token(Token = "0x600893F")]
        [Address(RVA = "0x23FF850", Offset = "0x23FE250", VA = "0x1823FF850")]
        public void FixTransform()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893F token=0x600893F RVA=0x23FF850");
        }

        [Token(Token = "0x6008940")]
        [Address(RVA = "0x23FF9B0", Offset = "0x23FE3B0", VA = "0x1823FF9B0")]
        public void Update(float localRotationWeight, float localPositionWeight)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008940 token=0x6008940 RVA=0x23FF9B0");
        }
    }

    [Token(Token = "0x40080EF")]
    [FieldOffset(Offset = "0x38")]
    public Map[] maps;

    [Token(Token = "0x6008937")]
    [Address(RVA = "0x23FEC50", Offset = "0x23FD650", VA = "0x1823FEC50", Slot = "4")]
    [ContextMenu("Auto-Mapping")]
    public override void AutoMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008937 token=0x6008937 RVA=0x23FEC50");
    }

    [Token(Token = "0x6008938")]
    [Address(RVA = "0x23FF110", Offset = "0x23FDB10", VA = "0x1823FF110", Slot = "5")]
    public override void StoreDefaultState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008938 token=0x6008938 RVA=0x23FF110");
    }

    [Token(Token = "0x6008939")]
    [Address(RVA = "0x23FF300", Offset = "0x23FDD00", VA = "0x1823FF300", Slot = "6")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008939 token=0x6008939 RVA=0x23FF300");
    }

    [Token(Token = "0x600893A")]
    [Address(RVA = "0x23FF4E0", Offset = "0x23FDEE0", VA = "0x1823FF4E0")]
    private Transform GetTargetNamed(string tName, Transform[] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893A token=0x600893A RVA=0x23FF4E0");
    }

    [Token(Token = "0x600893B")]
    [Address(RVA = "0x23FF5A0", Offset = "0x23FDFA0", VA = "0x1823FF5A0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893B token=0x600893B RVA=0x23FF5A0");
    }

    [Token(Token = "0x600893C")]
    [Address(RVA = "0x23FF730", Offset = "0x23FE130", VA = "0x1823FF730")]
    public GenericPoser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600893C token=0x600893C RVA=0x23FF730");
    }
}
