// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationEventSystem;

[Serializable]
[Token(Token = "0x200147B")]
public sealed class AnimationEvent : ICloneable, ISerializationCallbackReceiver
{
    [Token(Token = "0x4007CB9")]
    public const float MAX_EVENT_TIME = 1f;

    [Token(Token = "0x4007CBA")]
    public const string FIRING_BULLET_EVENT_NAME = "FiringBullet";

    [Token(Token = "0x4007CBB")]
    [FieldOffset(Offset = "0x10")]
    public AnimationEventParameter Parameter;

    [Token(Token = "0x4007CBC")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool IsFiringBulletEvent__BackingField;

    [Token(Token = "0x4007CBD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private string _functionName;

    [Token(Token = "0x4007CBE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private int _functionNameHash;

    [Token(Token = "0x4007CBF")]
    [FieldOffset(Offset = "0x2C")]
    public bool Enabled;

    [Token(Token = "0x4007CC0")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _time;

    [Token(Token = "0x4007CC1")]
    [FieldOffset(Offset = "0x38")]
    public List<EventCondition> EventConditions;

    [Token(Token = "0x1700136E")]
    public bool IsFiringBulletEvent
    {
        [Token(Token = "0x60083E4")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060083E4 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFiringBulletEvent__BackingField;
        }
        [Token(Token = "0x60083E5")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060083E5 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFiringBulletEvent__BackingField = value;
        }
    }

    [Token(Token = "0x1700136F")]
    public string FunctionName
    {
        [Token(Token = "0x60083E6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060083E6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._functionName;
        }
        [Token(Token = "0x60083E7")]
        [Address(RVA = "0x2363EC0", Offset = "0x23628C0", VA = "0x182363EC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083E7 token=0x60083E7 RVA=0x2363EC0"); }
    }

    [Token(Token = "0x17001370")]
    public int FunctionNameHash
    {
        [Token(Token = "0x60083E8")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x060083E8 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._functionNameHash;
        }
    }

    [Token(Token = "0x17001371")]
    public float Time
    {
        [Token(Token = "0x60083E9")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x060083E9 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._time;
        }
        [Token(Token = "0x60083EA")]
        [Address(RVA = "0x201CD90", Offset = "0x201B790", VA = "0x18201CD90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083EA token=0x60083EA RVA=0x201CD90"); }
    }

    [Token(Token = "0x60083EB")]
    [Address(RVA = "0x2363FE0", Offset = "0x23629E0", VA = "0x182363FE0")]
    public AnimationEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083EB token=0x60083EB RVA=0x2363FE0");
    }

    [Token(Token = "0x60083EC")]
    [Address(RVA = "0x2364080", Offset = "0x2362A80", VA = "0x182364080")]
    public bool IsTimeToFire(float previousNormalizedTime, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083EC token=0x60083EC RVA=0x2364080");
    }

    [Token(Token = "0x60083ED")]
    [Address(RVA = "0x23640A0", Offset = "0x2362AA0", VA = "0x1823640A0")]
    public bool IsConditionsSucceed(IAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083ED token=0x60083ED RVA=0x23640A0");
    }

    [Token(Token = "0x60083EE")]
    [Address(RVA = "0x2364190", Offset = "0x2362B90", VA = "0x182364190", Slot = "4")]
    public object Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083EE token=0x60083EE RVA=0x2364190");
    }

    [Token(Token = "0x60083EF")]
    [Address(RVA = "0x2364690", Offset = "0x2363090", VA = "0x182364690")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083EF token=0x60083EF RVA=0x2364690");
    }

    [Token(Token = "0x60083F0")]
    [Address(RVA = "0x2364990", Offset = "0x2363390", VA = "0x182364990")]
    public void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F0 token=0x60083F0 RVA=0x2364990");
    }

    [Token(Token = "0x60083F1")]
    [Address(RVA = "0x2364E70", Offset = "0x2363870", VA = "0x182364E70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F1 token=0x60083F1 RVA=0x2364E70");
    }

    [Token(Token = "0x60083F2")]
    [Address(RVA = "0x2365070", Offset = "0x2363A70", VA = "0x182365070", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F2 token=0x60083F2 RVA=0x2365070");
    }

    [Token(Token = "0x60083F3")]
    [Address(RVA = "0x2365150", Offset = "0x2363B50", VA = "0x182365150")]
    protected bool Equals(AnimationEvent other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F3 token=0x60083F3 RVA=0x2365150");
    }

    [Token(Token = "0x60083F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F4 token=0x60083F4 RVA=0x6C2000");
    }

    [Token(Token = "0x60083F5")]
    [Address(RVA = "0x23652E0", Offset = "0x2363CE0", VA = "0x1823652E0", Slot = "6")]
    public void OnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083F5 token=0x60083F5 RVA=0x23652E0");
    }
}
