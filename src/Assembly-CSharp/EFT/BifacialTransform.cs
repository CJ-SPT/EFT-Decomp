// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Serializable]
[Token(Token = "0x2001C01")]
public class BifacialTransform
{
    [Token(Token = "0x400A391")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    public Transform Original;

    [Token(Token = "0x400A392")]
    [FieldOffset(Offset = "0x18")]
    private Func<Vector3> _positionImitator;

    [Token(Token = "0x400A393")]
    [FieldOffset(Offset = "0x20")]
    private Action<Vector3> _positionSetImitator;

    [Token(Token = "0x400A394")]
    [FieldOffset(Offset = "0x28")]
    private Func<Quaternion> _rotationImitator;

    [Token(Token = "0x400A395")]
    [FieldOffset(Offset = "0x30")]
    private Action<Quaternion> _rotationSetImitator;

    [Token(Token = "0x400A396")]
    [FieldOffset(Offset = "0x38")]
    private Action<Vector3, Quaternion> _positionAndRotationSetImitator;

    [Token(Token = "0x400A397")]
    [FieldOffset(Offset = "0x40")]
    private Func<Vector3> _localPositionImitator;

    [Token(Token = "0x400A398")]
    [FieldOffset(Offset = "0x48")]
    private Action<Vector3> _localPositionSetImitator;

    [Token(Token = "0x400A399")]
    [FieldOffset(Offset = "0x50")]
    private Func<Quaternion> _localRotationImitator;

    [Token(Token = "0x400A39A")]
    [FieldOffset(Offset = "0x58")]
    private Action<Quaternion> _localRotationSetImitator;

    [Token(Token = "0x400A39B")]
    [FieldOffset(Offset = "0x60")]
    private Func<Vector3> _forwardImitator;

    [Token(Token = "0x400A39C")]
    [FieldOffset(Offset = "0x68")]
    private Func<Vector3> _upImitator;

    [Token(Token = "0x400A39D")]
    [FieldOffset(Offset = "0x70")]
    private Func<Vector3> _rightImitator;

    [Token(Token = "0x400A39E")]
    [FieldOffset(Offset = "0x78")]
    private Func<Vector3> _eulerAnglesImitator;

    [Token(Token = "0x400A39F")]
    [FieldOffset(Offset = "0x80")]
    private Func<Vector3, Vector3> _transformPointImitator;

    [Token(Token = "0x400A3A0")]
    [FieldOffset(Offset = "0x88")]
    private Func<Vector3, Vector3> _inverseTransformVectorImitator;

    [Token(Token = "0x400A3A1")]
    [FieldOffset(Offset = "0x90")]
    private Func<Vector3, Vector3> _transformVectorImitator;

    [Token(Token = "0x400A3A2")]
    [FieldOffset(Offset = "0x98")]
    private Func<Vector3, Vector3> _inverseTransformPointImitator;

    [Token(Token = "0x400A3A3")]
    [FieldOffset(Offset = "0xA0")]
    private Action<Vector3, Vector3> _lookAtImitator;

    [Token(Token = "0x400A3A4")]
    [FieldOffset(Offset = "0xA8")]
    private bool _useImitation;

    [Token(Token = "0x400A3A5")]
    [FieldOffset(Offset = "0xA9")]
    private bool _accumulatePositionAndRotation;

    [Token(Token = "0x400A3A6")]
    [FieldOffset(Offset = "0xAC")]
    private Vector3 _accumulatedPosition;

    [Token(Token = "0x400A3A7")]
    [FieldOffset(Offset = "0xB8")]
    private Quaternion _accumulatedRotation;

    [Token(Token = "0x17001BF3")]
    public bool UseImitation
    {
        [Token(Token = "0x600B9FE")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        get
        {
            // Reimplemented token=0x0600B9FE nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._useImitation;
        }
        [Token(Token = "0x600B9FF")]
        [Address(RVA = "0x8C3F20", Offset = "0x8C2920", VA = "0x1808C3F20")]
        set
        {
            // Reimplemented token=0x0600B9FF nativeRVA=0x8C3F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._useImitation = value;
        }
    }

    [Token(Token = "0x17001BF4")]
    public bool AccumulatePositionAndRotation
    {
        [Token(Token = "0x600BA00")]
        [Address(RVA = "0x8D4310", Offset = "0x8D2D10", VA = "0x1808D4310")]
        get
        {
            // Reimplemented token=0x0600BA00 nativeRVA=0x8D4310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._accumulatePositionAndRotation;
        }
        [Token(Token = "0x600BA01")]
        [Address(RVA = "0x8D4320", Offset = "0x8D2D20", VA = "0x1808D4320")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA01 token=0x600BA01 RVA=0x8D4320"); }
    }

    [Token(Token = "0x17001BF5")]
    public Vector3 position
    {
        [Token(Token = "0x600BA03")]
        [Address(RVA = "0x8D49B0", Offset = "0x8D33B0", VA = "0x1808D49B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA03 token=0x600BA03 RVA=0x8D49B0"); }
        [Token(Token = "0x600BA04")]
        [Address(RVA = "0x8D4B00", Offset = "0x8D3500", VA = "0x1808D4B00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA04 token=0x600BA04 RVA=0x8D4B00"); }
    }

    [Token(Token = "0x17001BF6")]
    public Quaternion rotation
    {
        [Token(Token = "0x600BA05")]
        [Address(RVA = "0x8D4C30", Offset = "0x8D3630", VA = "0x1808D4C30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA05 token=0x600BA05 RVA=0x8D4C30"); }
        [Token(Token = "0x600BA06")]
        [Address(RVA = "0x8D4D60", Offset = "0x8D3760", VA = "0x1808D4D60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA06 token=0x600BA06 RVA=0x8D4D60"); }
    }

    [Token(Token = "0x17001BF7")]
    public Vector3 localPosition
    {
        [Token(Token = "0x600BA0A")]
        [Address(RVA = "0x8D5030", Offset = "0x8D3A30", VA = "0x1808D5030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0A token=0x600BA0A RVA=0x8D5030"); }
        [Token(Token = "0x600BA0B")]
        [Address(RVA = "0x8D5150", Offset = "0x8D3B50", VA = "0x1808D5150")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0B token=0x600BA0B RVA=0x8D5150"); }
    }

    [Token(Token = "0x17001BF8")]
    public Quaternion localRotation
    {
        [Token(Token = "0x600BA0C")]
        [Address(RVA = "0x8D5260", Offset = "0x8D3C60", VA = "0x1808D5260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0C token=0x600BA0C RVA=0x8D5260"); }
        [Token(Token = "0x600BA0D")]
        [Address(RVA = "0x8D5370", Offset = "0x8D3D70", VA = "0x1808D5370")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0D token=0x600BA0D RVA=0x8D5370"); }
    }

    [Token(Token = "0x17001BF9")]
    public Vector3 forward
    {
        [Token(Token = "0x600BA0E")]
        [Address(RVA = "0x8D5470", Offset = "0x8D3E70", VA = "0x1808D5470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0E token=0x600BA0E RVA=0x8D5470"); }
    }

    [Token(Token = "0x17001BFA")]
    public Vector3 up
    {
        [Token(Token = "0x600BA0F")]
        [Address(RVA = "0x8D54E0", Offset = "0x8D3EE0", VA = "0x1808D54E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA0F token=0x600BA0F RVA=0x8D54E0"); }
    }

    [Token(Token = "0x17001BFB")]
    public Vector3 right
    {
        [Token(Token = "0x600BA10")]
        [Address(RVA = "0x8D5550", Offset = "0x8D3F50", VA = "0x1808D5550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA10 token=0x600BA10 RVA=0x8D5550"); }
    }

    [Token(Token = "0x17001BFC")]
    public Vector3 eulerAngles
    {
        [Token(Token = "0x600BA11")]
        [Address(RVA = "0x8D55C0", Offset = "0x8D3FC0", VA = "0x1808D55C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA11 token=0x600BA11 RVA=0x8D55C0"); }
    }

    [Token(Token = "0x600BA02")]
    [Address(RVA = "0x8D4380", Offset = "0x8D2D80", VA = "0x1808D4380")]
    public void SetImitators(
        Func<Vector3> positionImitator,
        Action<Vector3> positionSetImitator,
        Func<Quaternion> rotationImitator,
        Action<Quaternion> rotationSetImitator,
        Action<Vector3, Quaternion> positionAndRotationSetImitator,
        Func<Vector3> localPositionImitator,
        Action<Vector3> localPositionSetImitator,
        Func<Quaternion> localRotationImitator,
        Action<Quaternion> localRotationSetImitator,
        Func<Vector3> forwardImitator,
        Func<Vector3> upImitator,
        Func<Vector3> rightImitator,
        Func<Vector3> eulerAnglesImitator,
        Func<Vector3, Vector3> transformPointImitator,
        Func<Vector3, Vector3> inverseTransformPointImitator,
        Func<Vector3, Vector3> transformVectorImitator,
        Func<Vector3, Vector3> inverseTransformVectorImitator,
        Action<Vector3, Vector3> lookAtImitator
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA02 token=0x600BA02 RVA=0x8D4380");
    }

    [Token(Token = "0x600BA07")]
    [Address(RVA = "0x8D4E70", Offset = "0x8D3870", VA = "0x1808D4E70")]
    public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA07 token=0x600BA07 RVA=0x8D4E70");
    }

    [Token(Token = "0x600BA08")]
    [Address(RVA = "0x8D4ED0", Offset = "0x8D38D0", VA = "0x1808D4ED0")]
    private void SetPositionAndRotationInternal(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA08 token=0x600BA08 RVA=0x8D4ED0");
    }

    [Token(Token = "0x600BA09")]
    [Address(RVA = "0x8D4FF0", Offset = "0x8D39F0", VA = "0x1808D4FF0")]
    public void ApplyAccumulatedPositionAndRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA09 token=0x600BA09 RVA=0x8D4FF0");
    }

    [Token(Token = "0x600BA12")]
    [Address(RVA = "0x8D5640", Offset = "0x8D4040", VA = "0x1808D5640")]
    public Vector3 TransformPoint(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA12 token=0x600BA12 RVA=0x8D5640");
    }

    [Token(Token = "0x600BA13")]
    [Address(RVA = "0x8D5790", Offset = "0x8D4190", VA = "0x1808D5790")]
    public Vector3 InverseTransformPoint(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA13 token=0x600BA13 RVA=0x8D5790");
    }

    [Token(Token = "0x600BA14")]
    [Address(RVA = "0x8D58E0", Offset = "0x8D42E0", VA = "0x1808D58E0")]
    public Vector3 InverseTransformVector(Vector3 vector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA14 token=0x600BA14 RVA=0x8D58E0");
    }

    [Token(Token = "0x600BA15")]
    [Address(RVA = "0x8D5A30", Offset = "0x8D4430", VA = "0x1808D5A30")]
    public Vector3 TransformVector(Vector3 vector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA15 token=0x600BA15 RVA=0x8D5A30");
    }

    [Token(Token = "0x600BA16")]
    [Address(RVA = "0x8D5B80", Offset = "0x8D4580", VA = "0x1808D5B80")]
    public void LookAt(Vector3 worldPosition, Vector3 worldUp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA16 token=0x600BA16 RVA=0x8D5B80");
    }

    [Token(Token = "0x600BA17")]
    [Address(RVA = "0x8D5CB0", Offset = "0x8D46B0", VA = "0x1808D5CB0")]
    public void CopyImitators(BifacialTransform donor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA17 token=0x600BA17 RVA=0x8D5CB0");
    }

    [Token(Token = "0x600BA18")]
    [Address(RVA = "0x8D62E0", Offset = "0x8D4CE0", VA = "0x1808D62E0")]
    public void SyncOriginal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA18 token=0x600BA18 RVA=0x8D62E0");
    }

    [Token(Token = "0x600BA19")]
    [Address(RVA = "0x8D64A0", Offset = "0x8D4EA0", VA = "0x1808D64A0")]
    public void SyncImitators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA19 token=0x600BA19 RVA=0x8D64A0");
    }

    [Token(Token = "0x600BA1A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BifacialTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BA1A token=0x600BA1A RVA=0x6C2000");
    }
}
