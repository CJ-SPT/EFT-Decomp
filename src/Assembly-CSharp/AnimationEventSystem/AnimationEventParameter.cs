// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x200147E")]
public sealed class AnimationEventParameter : ICloneable, IAnimatorEventParameter
{
    [Token(Token = "0x4007CC8")]
    [FieldOffset(Offset = "0x10")]
    public bool BoolParam;

    [Token(Token = "0x4007CC9")]
    [FieldOffset(Offset = "0x14")]
    public float FloatParam;

    [Token(Token = "0x4007CCA")]
    [FieldOffset(Offset = "0x18")]
    public int IntParam;

    [Token(Token = "0x4007CCB")]
    [FieldOffset(Offset = "0x20")]
    public string StringParam;

    [Token(Token = "0x4007CCC")]
    [FieldOffset(Offset = "0x28")]
    public EAnimationEventParamType ParamType;

    [Token(Token = "0x17001372")]
    private bool AnimationEventSystem_002EIAnimatorEventParameter_002EBoolParam
    {
        [Token(Token = "0x60083F7")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030", Slot = "5")]
        get
        {
            // Reimplemented token=0x060083F7 nativeRVA=0x805030.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BoolParam;
        }
    }

    [Token(Token = "0x17001373")]
    private float AnimationEventSystem_002EIAnimatorEventParameter_002EFloatParam
    {
        [Token(Token = "0x60083F8")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "6")]
        get
        {
            // Reimplemented token=0x060083F8 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FloatParam;
        }
    }

    [Token(Token = "0x17001374")]
    private int AnimationEventSystem_002EIAnimatorEventParameter_002EIntParam
    {
        [Token(Token = "0x60083F9")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "7")]
        get
        {
            // Reimplemented token=0x060083F9 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IntParam;
        }
    }

    [Token(Token = "0x17001375")]
    private string AnimationEventSystem_002EIAnimatorEventParameter_002EStringParam
    {
        [Token(Token = "0x60083FA")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x060083FA nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StringParam;
        }
    }

    [Token(Token = "0x17001376")]
    private EAnimationEventParamType AnimationEventSystem_002EIAnimatorEventParameter_002EParamType
    {
        [Token(Token = "0x60083FB")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "9")]
        get
        {
            // Reimplemented token=0x060083FB nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ParamType;
        }
    }

    [Token(Token = "0x60083FC")]
    [Address(RVA = "0x2365420", Offset = "0x2363E20", VA = "0x182365420", Slot = "4")]
    public object Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083FC token=0x60083FC RVA=0x2365420");
    }

    [Token(Token = "0x60083FD")]
    [Address(RVA = "0x23654E0", Offset = "0x2363EE0", VA = "0x1823654E0")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083FD token=0x60083FD RVA=0x23654E0");
    }

    [Token(Token = "0x60083FE")]
    [Address(RVA = "0x23655A0", Offset = "0x2363FA0", VA = "0x1823655A0")]
    public void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083FE token=0x60083FE RVA=0x23655A0");
    }

    [Token(Token = "0x60083FF")]
    [Address(RVA = "0x23656B0", Offset = "0x23640B0", VA = "0x1823656B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083FF token=0x60083FF RVA=0x23656B0");
    }

    [Token(Token = "0x6008400")]
    [Address(RVA = "0x23657C0", Offset = "0x23641C0", VA = "0x1823657C0")]
    public object GetParameter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008400 token=0x6008400 RVA=0x23657C0");
    }

    [Token(Token = "0x6008401")]
    [Address(RVA = "0x2365850", Offset = "0x2364250", VA = "0x182365850")]
    public string GetSelectedParameterFieldName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008401 token=0x6008401 RVA=0x2365850");
    }

    [Token(Token = "0x6008402")]
    [Address(RVA = "0x2365920", Offset = "0x2364320", VA = "0x182365920", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008402 token=0x6008402 RVA=0x2365920");
    }

    [Token(Token = "0x6008403")]
    [Address(RVA = "0x2365A90", Offset = "0x2364490", VA = "0x182365A90", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008403 token=0x6008403 RVA=0x2365A90");
    }

    [Token(Token = "0x6008404")]
    [Address(RVA = "0x2365B40", Offset = "0x2364540", VA = "0x182365B40")]
    protected bool Equals(AnimationEventParameter other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008404 token=0x6008404 RVA=0x2365B40");
    }

    [Token(Token = "0x6008405")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AnimationEventParameter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008405 token=0x6008405 RVA=0x6C2000");
    }
}
