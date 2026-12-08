// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using UnityEngine;

[Token(Token = "0x2000B51")]
public class HandPoser : Poser
{
    [Serializable]
    [Token(Token = "0x2000B52")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40043E1")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40043E2")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Transform, Quaternion> _003C_003E9__0_0;

        [Token(Token = "0x40043E3")]
        [FieldOffset(Offset = "0x10")]
        public static Func<Transform, Quaternion> _003C_003E9__1_0;

        [Token(Token = "0x600504D")]
        [Address(RVA = "0x1E859D0", Offset = "0x1E843D0", VA = "0x181E859D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504D token=0x600504D RVA=0x1E859D0");
        }

        [Token(Token = "0x600504E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504E token=0x600504E RVA=0x6C2000");
        }

        [Token(Token = "0x600504F")]
        [Address(RVA = "0x1CBDAC0", Offset = "0x1CBC4C0", VA = "0x181CBDAC0")]
        internal Quaternion _003CSaveRotationL_003Eb__0_0(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504F token=0x600504F RVA=0x1CBDAC0");
        }

        [Token(Token = "0x6005050")]
        [Address(RVA = "0x1CBDAC0", Offset = "0x1CBC4C0", VA = "0x181CBDAC0")]
        internal Quaternion _003CSaveRotationR_003Eb__1_0(Transform x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005050 token=0x6005050 RVA=0x1CBDAC0");
        }
    }

    [Token(Token = "0x2000B53")]
    [CompilerGenerated]
    private sealed class _003CLerp2TargetRoutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40043E4")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40043E5")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x40043E6")]
        [FieldOffset(Offset = "0x20")]
        public float t;

        [Token(Token = "0x40043E7")]
        [FieldOffset(Offset = "0x28")]
        public HandPoser _003C_003E4__this;

        [Token(Token = "0x40043E8")]
        [FieldOffset(Offset = "0x30")]
        public Quaternion[] qts;

        [Token(Token = "0x40043E9")]
        [FieldOffset(Offset = "0x38")]
        public float str;

        [Token(Token = "0x40043EA")]
        [FieldOffset(Offset = "0x3C")]
        private float _003CendTime_003E5__2;

        [Token(Token = "0x17000C60")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6005054")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005054 token=0x6005054 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000C61")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6005056")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005056 token=0x6005056 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6005051")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CLerp2TargetRoutine_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005051 token=0x6005051 RVA=0x6C2010");
        }

        [Token(Token = "0x6005052")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005052 token=0x6005052 RVA=0x6C2000");
        }

        [Token(Token = "0x6005053")]
        [Address(RVA = "0x1E85A70", Offset = "0x1E84470", VA = "0x181E85A70", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005053 token=0x6005053 RVA=0x1E85A70");
        }

        [Token(Token = "0x6005055")]
        [Address(RVA = "0x1E85DA0", Offset = "0x1E847A0", VA = "0x181E85DA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005055 token=0x6005055 RVA=0x1E85DA0");
        }
    }

    [Token(Token = "0x40043D9")]
    [FieldOffset(Offset = "0x38")]
    private Transform[] _children;

    [Token(Token = "0x40043DA")]
    [FieldOffset(Offset = "0x40")]
    private Transform[] _firstPersonPalm;

    [Token(Token = "0x40043DB")]
    [FieldOffset(Offset = "0x48")]
    private IWeaponGripPose _ikPalm;

    [Token(Token = "0x40043DC")]
    [FieldOffset(Offset = "0x50")]
    private IWeaponGripPose _currentGrip;

    [Token(Token = "0x40043DD")]
    [FieldOffset(Offset = "0x58")]
    private Transform[] _ikQuaternions;

    [Token(Token = "0x40043DE")]
    [FieldOffset(Offset = "0x60")]
    public float GripWeight;

    [Token(Token = "0x40043DF")]
    [FieldOffset(Offset = "0x64")]
    public float IKTresholdDistance;

    [Token(Token = "0x40043E0")]
    [FieldOffset(Offset = "0x68")]
    public bool IgnoreIndexFinger;

    [Token(Token = "0x17000C5F")]
    private Transform[] Children
    {
        [Token(Token = "0x600503B")]
        [Address(RVA = "0x1E84630", Offset = "0x1E83030", VA = "0x181E84630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503B token=0x600503B RVA=0x1E84630"); }
    }

    [Token(Token = "0x6005039")]
    [Address(RVA = "0x1E840D0", Offset = "0x1E82AD0", VA = "0x181E840D0")]
    [ContextMenu("Save as left")]
    private void SaveRotationL()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005039 token=0x6005039 RVA=0x1E840D0");
    }

    [Token(Token = "0x600503A")]
    [Address(RVA = "0x1E84380", Offset = "0x1E82D80", VA = "0x181E84380")]
    [ContextMenu("Save as right")]
    private void SaveRotationR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503A token=0x600503A RVA=0x1E84380");
    }

    [Token(Token = "0x600503C")]
    [Address(RVA = "0x1E84660", Offset = "0x1E83060", VA = "0x181E84660")]
    public void InitChildren()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503C token=0x600503C RVA=0x1E84660");
    }

    [Token(Token = "0x600503D")]
    [Address(RVA = "0x1E846F0", Offset = "0x1E830F0", VA = "0x181E846F0")]
    [IteratorStateMachine(typeof(_003CLerp2TargetRoutine_003Ed__13))]
    public IEnumerator Lerp2TargetRoutine(Quaternion[] qts, float t = 2f, float str = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503D token=0x600503D RVA=0x1E846F0");
    }

    [Token(Token = "0x600503E")]
    [Address(RVA = "0x1E84810", Offset = "0x1E83210", VA = "0x181E84810")]
    public void Lerp2Target(Quaternion[] qts, float t = 2f, float str = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503E token=0x600503E RVA=0x1E84810");
    }

    [Token(Token = "0x600503F")]
    [Address(RVA = "0x1E84940", Offset = "0x1E83340", VA = "0x181E84940")]
    public static int NumParents(Transform child, Transform parent, int index = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600503F token=0x600503F RVA=0x1E84940");
    }

    [Token(Token = "0x6005040")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public override void FixTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005040 token=0x6005040 RVA=0x6C2000");
    }

    [Token(Token = "0x6005041")]
    [Address(RVA = "0x1E84AF0", Offset = "0x1E834F0", VA = "0x181E84AF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005041 token=0x6005041 RVA=0x1E84AF0");
    }

    [Token(Token = "0x6005042")]
    [Address(RVA = "0x1E84B00", Offset = "0x1E83500", VA = "0x181E84B00")]
    public void MapGrip(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005042 token=0x6005042 RVA=0x1E84B00");
    }

    [Token(Token = "0x6005043")]
    [Address(RVA = "0x1E84BB0", Offset = "0x1E835B0", VA = "0x181E84BB0")]
    public void MapIkPalm(GripPose t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005043 token=0x6005043 RVA=0x1E84BB0");
    }

    [Token(Token = "0x6005044")]
    [Address(RVA = "0x1E84D60", Offset = "0x1E83760", VA = "0x181E84D60")]
    public void ClearMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005044 token=0x6005044 RVA=0x1E84D60");
    }

    [Token(Token = "0x6005045")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void SetGrip(IWeaponGripPose grip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005045 token=0x6005045 RVA=0x7226F0");
    }

    [Token(Token = "0x6005046")]
    [Address(RVA = "0x1E84DC0", Offset = "0x1E837C0", VA = "0x181E84DC0")]
    public void ManualUpdate(bool skip = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005046 token=0x6005046 RVA=0x1E84DC0");
    }

    [Token(Token = "0x6005047")]
    [Address(RVA = "0x1E84DE0", Offset = "0x1E837E0", VA = "0x181E84DE0")]
    public void SimpleGrip(bool skip = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005047 token=0x6005047 RVA=0x1E84DE0");
    }

    [Token(Token = "0x6005048")]
    [Address(RVA = "0x1E85560", Offset = "0x1E83F60", VA = "0x181E85560")]
    private Quaternion GetFingerRotation(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005048 token=0x6005048 RVA=0x1E85560");
    }

    [Token(Token = "0x6005049")]
    [Address(RVA = "0x1E858F0", Offset = "0x1E842F0", VA = "0x181E858F0", Slot = "4")]
    public override void AutoMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005049 token=0x6005049 RVA=0x1E858F0");
    }

    [Token(Token = "0x600504A")]
    [Address(RVA = "0x1E85930", Offset = "0x1E84330", VA = "0x181E85930", Slot = "5")]
    public override void StoreDefaultState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504A token=0x600504A RVA=0x1E85930");
    }

    [Token(Token = "0x600504B")]
    [Address(RVA = "0x1E84D60", Offset = "0x1E83760", VA = "0x181E84D60")]
    public void RemoveGripMapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504B token=0x600504B RVA=0x1E84D60");
    }

    [Token(Token = "0x600504C")]
    [Address(RVA = "0x1E85970", Offset = "0x1E84370", VA = "0x181E85970")]
    public HandPoser()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600504C token=0x600504C RVA=0x1E85970");
    }
}
