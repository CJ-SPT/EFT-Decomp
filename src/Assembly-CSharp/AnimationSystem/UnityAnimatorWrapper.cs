// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FastAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem;

[Token(Token = "0x2001478")]
public class UnityAnimatorWrapper : IAnimator, IAnimatorNotificator
{
    [Token(Token = "0x4007CA3")]
    [FieldOffset(Offset = "0x0")]
    private static AnimatorSystemLogger LOGGER;

    [Token(Token = "0x4007CA4")]
    [FieldOffset(Offset = "0x10")]
    protected Animator _animator;

    [Token(Token = "0x4007CA5")]
    [FieldOffset(Offset = "0x18")]
    private string _animatorName;

    [Token(Token = "0x4007CA6")]
    [FieldOffset(Offset = "0x20")]
    private AnimatorControllerParameter[] _parametersCache;

    [Token(Token = "0x4007CA7")]
    [FieldOffset(Offset = "0x28")]
    private HashSet<int> _parametersHashes;

    [Token(Token = "0x4007CA8")]
    [FieldOffset(Offset = "0x30")]
    private StateMachineBehaviour[] _allStateMachineBehaviours;

    [Token(Token = "0x4007CA9")]
    [FieldOffset(Offset = "0x38")]
    private RuntimeAnimatorController _cachedRuntimeAnimatorController;

    [Token(Token = "0x4007CAA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action<int, bool> m_OnBoolValueChanged;

    [Token(Token = "0x4007CAB")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<int, int> m_OnIntegerValueChanged;

    [Token(Token = "0x4007CAC")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<int, float> m_OnFloatValueChanged;

    [Token(Token = "0x4007CAD")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<int, bool> m_OnTriggerChanged;

    [Token(Token = "0x17001361")]
    public Animator Animator
    {
        [Token(Token = "0x6008399")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06008399 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animator;
        }
    }

    [Token(Token = "0x17001362")]
    public string name
    {
        [Token(Token = "0x60083AC")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060083AC nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._animatorName;
        }
    }

    [Token(Token = "0x17001363")]
    public RuntimeAnimatorController runtimeAnimatorController
    {
        [Token(Token = "0x60083AD")]
        [Address(RVA = "0x2361CB0", Offset = "0x23606B0", VA = "0x182361CB0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083AD token=0x60083AD RVA=0x2361CB0"); }
        [Token(Token = "0x60083AE")]
        [Address(RVA = "0x2361CD0", Offset = "0x23606D0", VA = "0x182361CD0", Slot = "8")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083AE token=0x60083AE RVA=0x2361CD0"); }
    }

    [Token(Token = "0x17001364")]
    public bool enabled
    {
        [Token(Token = "0x60083B2")]
        [Address(RVA = "0x2362230", Offset = "0x2360C30", VA = "0x182362230", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B2 token=0x60083B2 RVA=0x2362230"); }
        [Token(Token = "0x60083B3")]
        [Address(RVA = "0x23622D0", Offset = "0x2360CD0", VA = "0x1823622D0", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B3 token=0x60083B3 RVA=0x23622D0"); }
    }

    [Token(Token = "0x17001365")]
    public AnimatorUpdateMode updateMode
    {
        [Token(Token = "0x60083B4")]
        [Address(RVA = "0x23622F0", Offset = "0x2360CF0", VA = "0x1823622F0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B4 token=0x60083B4 RVA=0x23622F0"); }
        [Token(Token = "0x60083B5")]
        [Address(RVA = "0x2362390", Offset = "0x2360D90", VA = "0x182362390", Slot = "10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B5 token=0x60083B5 RVA=0x2362390"); }
    }

    [Token(Token = "0x17001366")]
    public AnimatorCullingMode cullingMode
    {
        [Token(Token = "0x60083B6")]
        [Address(RVA = "0x23623B0", Offset = "0x2360DB0", VA = "0x1823623B0", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B6 token=0x60083B6 RVA=0x23623B0"); }
        [Token(Token = "0x60083B7")]
        [Address(RVA = "0x2362450", Offset = "0x2360E50", VA = "0x182362450", Slot = "12")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B7 token=0x60083B7 RVA=0x2362450"); }
    }

    [Token(Token = "0x17001367")]
    public int parameterCount
    {
        [Token(Token = "0x60083B9")]
        [Address(RVA = "0x2362520", Offset = "0x2360F20", VA = "0x182362520", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B9 token=0x60083B9 RVA=0x2362520"); }
    }

    [Token(Token = "0x17001368")]
    public Vector3 deltaPosition
    {
        [Token(Token = "0x60083BA")]
        [Address(RVA = "0x23625C0", Offset = "0x2360FC0", VA = "0x1823625C0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BA token=0x60083BA RVA=0x23625C0"); }
    }

    [Token(Token = "0x17001369")]
    public Quaternion deltaRotation
    {
        [Token(Token = "0x60083BB")]
        [Address(RVA = "0x2362690", Offset = "0x2361090", VA = "0x182362690", Slot = "18")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BB token=0x60083BB RVA=0x2362690"); }
    }

    [Token(Token = "0x1700136A")]
    public Avatar avatar
    {
        [Token(Token = "0x60083BC")]
        [Address(RVA = "0x2362760", Offset = "0x2361160", VA = "0x182362760", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BC token=0x60083BC RVA=0x2362760"); }
        [Token(Token = "0x60083BD")]
        [Address(RVA = "0x2362780", Offset = "0x2361180", VA = "0x182362780", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BD token=0x60083BD RVA=0x2362780"); }
    }

    [Token(Token = "0x1700136B")]
    public int layerCount
    {
        [Token(Token = "0x60083BF")]
        [Address(RVA = "0x2362920", Offset = "0x2361320", VA = "0x182362920", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BF token=0x60083BF RVA=0x2362920"); }
    }

    [Token(Token = "0x1700136C")]
    public float speed
    {
        [Token(Token = "0x60083C0")]
        [Address(RVA = "0x23629C0", Offset = "0x23613C0", VA = "0x1823629C0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C0 token=0x60083C0 RVA=0x23629C0"); }
        [Token(Token = "0x60083C1")]
        [Address(RVA = "0x2362A60", Offset = "0x2361460", VA = "0x182362A60", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C1 token=0x60083C1 RVA=0x2362A60"); }
    }

    [Token(Token = "0x1700136D")]
    public bool keepAnimatorControllerStateOnDisable
    {
        [Token(Token = "0x60083E1")]
        [Address(RVA = "0x2363E00", Offset = "0x2362800", VA = "0x182363E00", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083E1 token=0x60083E1 RVA=0x2363E00"); }
        [Token(Token = "0x60083E2")]
        [Address(RVA = "0x2363EA0", Offset = "0x23628A0", VA = "0x182363EA0", Slot = "25")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083E2 token=0x60083E2 RVA=0x2363EA0"); }
    }

    [Token(Token = "0x1400015A")]
    public event Action<int, bool> OnBoolValueChanged
    {
        [Token(Token = "0x60083C2")]
        [Address(RVA = "0x2362A80", Offset = "0x2361480", VA = "0x182362A80", Slot = "63")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C2 token=0x60083C2 RVA=0x2362A80"); }
        [Token(Token = "0x60083C3")]
        [Address(RVA = "0x2362B90", Offset = "0x2361590", VA = "0x182362B90", Slot = "64")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C3 token=0x60083C3 RVA=0x2362B90"); }
    }

    [Token(Token = "0x1400015B")]
    public event Action<int, int> OnIntegerValueChanged
    {
        [Token(Token = "0x60083C4")]
        [Address(RVA = "0x2362CA0", Offset = "0x23616A0", VA = "0x182362CA0", Slot = "65")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C4 token=0x60083C4 RVA=0x2362CA0"); }
        [Token(Token = "0x60083C5")]
        [Address(RVA = "0x2362DB0", Offset = "0x23617B0", VA = "0x182362DB0", Slot = "66")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C5 token=0x60083C5 RVA=0x2362DB0"); }
    }

    [Token(Token = "0x1400015C")]
    public event Action<int, float> OnFloatValueChanged
    {
        [Token(Token = "0x60083C6")]
        [Address(RVA = "0x2362EC0", Offset = "0x23618C0", VA = "0x182362EC0", Slot = "67")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C6 token=0x60083C6 RVA=0x2362EC0"); }
        [Token(Token = "0x60083C7")]
        [Address(RVA = "0x2362FD0", Offset = "0x23619D0", VA = "0x182362FD0", Slot = "68")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C7 token=0x60083C7 RVA=0x2362FD0"); }
    }

    [Token(Token = "0x1400015D")]
    public event Action<int, bool> OnTriggerChanged
    {
        [Token(Token = "0x60083C8")]
        [Address(RVA = "0x23630E0", Offset = "0x2361AE0", VA = "0x1823630E0", Slot = "69")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C8 token=0x60083C8 RVA=0x23630E0"); }
        [Token(Token = "0x60083C9")]
        [Address(RVA = "0x23631F0", Offset = "0x2361BF0", VA = "0x1823631F0", Slot = "70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083C9 token=0x60083C9 RVA=0x23631F0"); }
    }

    [Token(Token = "0x6008395")]
    [Address(RVA = "0x2361200", Offset = "0x235FC00", VA = "0x182361200")]
    public static UnityAnimatorWrapper Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008395 token=0x6008395 RVA=0x2361200");
    }

    [Token(Token = "0x6008396")]
    [Address(RVA = "0x2361120", Offset = "0x235FB20", VA = "0x182361120")]
    public static UnityAnimatorWrapper Create(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008396 token=0x6008396 RVA=0x2361120");
    }

    [Token(Token = "0x6008397")]
    [Address(RVA = "0x23612F0", Offset = "0x235FCF0", VA = "0x1823612F0")]
    protected UnityAnimatorWrapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008397 token=0x6008397 RVA=0x23612F0");
    }

    [Token(Token = "0x6008398")]
    [Address(RVA = "0x23613B0", Offset = "0x235FDB0", VA = "0x1823613B0")]
    public void SetAnimator(Animator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008398 token=0x6008398 RVA=0x23613B0");
    }

    [Token(Token = "0x600839A")]
    [Address(RVA = "0x2361540", Offset = "0x235FF40", VA = "0x182361540", Slot = "36")]
    public float GetLayerWeight(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839A token=0x600839A RVA=0x2361540");
    }

    [Token(Token = "0x600839B")]
    [Address(RVA = "0x23616D0", Offset = "0x23600D0", VA = "0x1823616D0", Slot = "39")]
    public float GetCurrentTransitionStartOffset(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839B token=0x600839B RVA=0x23616D0");
    }

    [Token(Token = "0x600839C")]
    [Address(RVA = "0x2361710", Offset = "0x2360110", VA = "0x182361710", Slot = "40")]
    public float GetTransitionNormalizedTime(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839C token=0x600839C RVA=0x2361710");
    }

    [Token(Token = "0x600839D")]
    [Address(RVA = "0x2361750", Offset = "0x2360150", VA = "0x182361750", Slot = "41")]
    public float GetFloat(int conditionCachedNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839D token=0x600839D RVA=0x2361750");
    }

    [Token(Token = "0x600839E")]
    [Address(RVA = "0x2361770", Offset = "0x2360170", VA = "0x182361770", Slot = "43")]
    public int GetInteger(int conditionCachedNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839E token=0x600839E RVA=0x2361770");
    }

    [Token(Token = "0x600839F")]
    [Address(RVA = "0x2361790", Offset = "0x2360190", VA = "0x182361790", Slot = "45")]
    public bool GetBool(int conditionCachedNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600839F token=0x600839F RVA=0x2361790");
    }

    [Token(Token = "0x60083A0")]
    [Address(RVA = "0x23617B0", Offset = "0x23601B0", VA = "0x1823617B0", Slot = "42")]
    public float GetFloat(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A0 token=0x60083A0 RVA=0x23617B0");
    }

    [Token(Token = "0x60083A1")]
    [Address(RVA = "0x23617D0", Offset = "0x23601D0", VA = "0x1823617D0", Slot = "44")]
    public int GetInteger(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A1 token=0x60083A1 RVA=0x23617D0");
    }

    [Token(Token = "0x60083A2")]
    [Address(RVA = "0x23617F0", Offset = "0x23601F0", VA = "0x1823617F0", Slot = "46")]
    public bool GetBool(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A2 token=0x60083A2 RVA=0x23617F0");
    }

    [Token(Token = "0x60083A3")]
    [Address(RVA = "0x233A710", Offset = "0x2339110", VA = "0x18233A710", Slot = "26")]
    public int StringToHash(string parameterName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A3 token=0x60083A3 RVA=0x233A710");
    }

    [Token(Token = "0x60083A4")]
    [Address(RVA = "0x2361810", Offset = "0x2360210", VA = "0x182361810", Slot = "28")]
    public string GetParameterName(int hash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A4 token=0x60083A4 RVA=0x2361810");
    }

    [Token(Token = "0x60083A5")]
    [Address(RVA = "0x2361940", Offset = "0x2360340", VA = "0x182361940")]
    public string GetStateName(in AnimatorStateInfoWrapper stateInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A5 token=0x60083A5 RVA=0x2361940");
    }

    [Token(Token = "0x60083A6")]
    [Address(RVA = "0x23619A0", Offset = "0x23603A0", VA = "0x1823619A0", Slot = "30")]
    public bool IsInTransition(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A6 token=0x60083A6 RVA=0x23619A0");
    }

    [Token(Token = "0x60083A7")]
    [Address(RVA = "0x23619C0", Offset = "0x23603C0", VA = "0x1823619C0", Slot = "31")]
    public AnimatorStateInfoWrapper GetNextAnimatorStateInfo(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A7 token=0x60083A7 RVA=0x23619C0");
    }

    [Token(Token = "0x60083A8")]
    [Address(RVA = "0x2361B20", Offset = "0x2360520", VA = "0x182361B20")]
    public static AnimatorStateInfoWrapper CreateAnimatorStateInfoWrapper(AnimatorStateInfo stateInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A8 token=0x60083A8 RVA=0x2361B20");
    }

    [Token(Token = "0x60083A9")]
    [Address(RVA = "0x2361B60", Offset = "0x2360560", VA = "0x182361B60", Slot = "71")]
    public virtual AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083A9 token=0x60083A9 RVA=0x2361B60");
    }

    [Token(Token = "0x60083AA")]
    public T[] GetBehaviours<T>()
        where T : IStateBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083AA token=0x60083AA RVA=unavailable");
    }

    [Token(Token = "0x60083AB")]
    public void GetBehavioursNonAlloc<T>(List<T> resultsList)
        where T : IStateBehaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083AB token=0x60083AB RVA=unavailable");
    }

    [Token(Token = "0x60083AF")]
    [Address(RVA = "0x2361D10", Offset = "0x2360710", VA = "0x182361D10")]
    private void CacheParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083AF token=0x60083AF RVA=0x2361D10");
    }

    [Token(Token = "0x60083B0")]
    [Address(RVA = "0x2361FA0", Offset = "0x23609A0", VA = "0x182361FA0")]
    private void InvalidateBehavioursCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B0 token=0x60083B0 RVA=0x2361FA0");
    }

    [Token(Token = "0x60083B1")]
    [Address(RVA = "0x2362050", Offset = "0x2360A50", VA = "0x182362050")]
    private void EnsureBehavioursCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B1 token=0x60083B1 RVA=0x2362050");
    }

    [Token(Token = "0x60083B8")]
    [Address(RVA = "0x2362500", Offset = "0x2360F00", VA = "0x182362500", Slot = "47")]
    public void SetBool(string valueName, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083B8 token=0x60083B8 RVA=0x2362500");
    }

    [Token(Token = "0x60083BE")]
    [Address(RVA = "0x2362860", Offset = "0x2361260", VA = "0x182362860", Slot = "35")]
    public void SetLayerWeight(int layerIndex, float weight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083BE token=0x60083BE RVA=0x2362860");
    }

    [Token(Token = "0x60083CA")]
    [Address(RVA = "0x2363300", Offset = "0x2361D00", VA = "0x182363300", Slot = "49")]
    public void SetInteger(int valueNameHash, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CA token=0x60083CA RVA=0x2363300");
    }

    [Token(Token = "0x60083CB")]
    [Address(RVA = "0x2363360", Offset = "0x2361D60", VA = "0x182363360", Slot = "48")]
    public void SetBool(int valueNameHash, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CB token=0x60083CB RVA=0x2363360");
    }

    [Token(Token = "0x60083CC")]
    [Address(RVA = "0x23633C0", Offset = "0x2361DC0", VA = "0x1823633C0", Slot = "51")]
    public void SetFloat(int valueNameHash, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CC token=0x60083CC RVA=0x23633C0");
    }

    [Token(Token = "0x60083CD")]
    [Address(RVA = "0x2363420", Offset = "0x2361E20", VA = "0x182363420", Slot = "53")]
    public void SetTrigger(int triggerNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CD token=0x60083CD RVA=0x2363420");
    }

    [Token(Token = "0x60083CE")]
    [Address(RVA = "0x2363470", Offset = "0x2361E70", VA = "0x182363470", Slot = "55")]
    public void ResetTrigger(int triggerNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CE token=0x60083CE RVA=0x2363470");
    }

    [Token(Token = "0x60083CF")]
    [Address(RVA = "0x23634C0", Offset = "0x2361EC0", VA = "0x1823634C0", Slot = "50")]
    public void SetInteger(string valueName, int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083CF token=0x60083CF RVA=0x23634C0");
    }

    [Token(Token = "0x60083D0")]
    [Address(RVA = "0x23634E0", Offset = "0x2361EE0", VA = "0x1823634E0", Slot = "52")]
    public void SetFloat(string floatValueHash, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D0 token=0x60083D0 RVA=0x23634E0");
    }

    [Token(Token = "0x60083D1")]
    [Address(RVA = "0x2363500", Offset = "0x2361F00", VA = "0x182363500", Slot = "54")]
    public void SetTrigger(string triggerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D1 token=0x60083D1 RVA=0x2363500");
    }

    [Token(Token = "0x60083D2")]
    [Address(RVA = "0x2363520", Offset = "0x2361F20", VA = "0x182363520", Slot = "56")]
    public void ResetTrigger(string triggerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D2 token=0x60083D2 RVA=0x2363520");
    }

    [Token(Token = "0x60083D3")]
    [Address(RVA = "0x2363540", Offset = "0x2361F40", VA = "0x182363540", Slot = "62")]
    public bool HasParameter(int parameterHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D3 token=0x60083D3 RVA=0x2363540");
    }

    [Token(Token = "0x60083D4")]
    [Address(RVA = "0x23635A0", Offset = "0x2361FA0", VA = "0x1823635A0", Slot = "72")]
    public virtual void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D4 token=0x60083D4 RVA=0x23635A0");
    }

    [Token(Token = "0x60083D5")]
    [Address(RVA = "0x23637C0", Offset = "0x23621C0", VA = "0x1823637C0")]
    public void Play(string stateName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D5 token=0x60083D5 RVA=0x23637C0");
    }

    [Token(Token = "0x60083D6")]
    [Address(RVA = "0x2363810", Offset = "0x2362210", VA = "0x182363810", Slot = "37")]
    public int GetLayerIndex(string layerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D6 token=0x60083D6 RVA=0x2363810");
    }

    [Token(Token = "0x60083D7")]
    [Address(RVA = "0x23638B0", Offset = "0x23622B0", VA = "0x1823638B0", Slot = "38")]
    public string GetLayerName(int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D7 token=0x60083D7 RVA=0x23638B0");
    }

    [Token(Token = "0x60083D8")]
    [Address(RVA = "0x2363940", Offset = "0x2362340", VA = "0x182363940", Slot = "27")]
    public bool IsParameterControlledByCurve(int parameterNameHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D8 token=0x60083D8 RVA=0x2363940");
    }

    [Token(Token = "0x60083D9")]
    [Address(RVA = "0x2363960", Offset = "0x2362360", VA = "0x182363960", Slot = "59")]
    public void Play(int stateNameHash, int layer, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083D9 token=0x60083D9 RVA=0x2363960");
    }

    [Token(Token = "0x60083DA")]
    [Address(RVA = "0x2363990", Offset = "0x2362390", VA = "0x182363990", Slot = "60")]
    public void RebindBones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DA token=0x60083DA RVA=0x2363990");
    }

    [Token(Token = "0x60083DB")]
    [Address(RVA = "0x23639F0", Offset = "0x23623F0", VA = "0x1823639F0", Slot = "58")]
    public void Play(string stateName, int layer, float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DB token=0x60083DB RVA=0x23639F0");
    }

    [Token(Token = "0x60083DC")]
    [Address(RVA = "0x2363A50", Offset = "0x2362450", VA = "0x182363A50", Slot = "21")]
    public AnimatorParameterInfo GetParameter(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DC token=0x60083DC RVA=0x2363A50");
    }

    [Token(Token = "0x60083DD")]
    [Address(RVA = "0x2363AC0", Offset = "0x23624C0", VA = "0x182363AC0", Slot = "22")]
    public int GetParameterNameHash(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DD token=0x60083DD RVA=0x2363AC0");
    }

    [Token(Token = "0x60083DE")]
    [Address(RVA = "0x2363B20", Offset = "0x2362520", VA = "0x182363B20", Slot = "23")]
    public AnimatorControllerParameterType GetParameterType(int parameterIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DE token=0x60083DE RVA=0x2363B20");
    }

    [Token(Token = "0x60083DF")]
    [Address(RVA = "0x2363B70", Offset = "0x2362570", VA = "0x182363B70", Slot = "61")]
    public bool Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083DF token=0x60083DF RVA=0x2363B70");
    }

    [Token(Token = "0x60083E0")]
    [Address(RVA = "0x2363B80", Offset = "0x2362580", VA = "0x182363B80")]
    private bool ResetParameterToDefaultValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083E0 token=0x60083E0 RVA=0x2363B80");
    }

    [Token(Token = "0x60083E3")]
    [Address(RVA = "0x2361940", Offset = "0x2360340", VA = "0x182361940", Slot = "29")]
    private string IAnimator_002EGetStateName(in AnimatorStateInfoWrapper stateInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060083E3 token=0x60083E3 RVA=0x2361940");
    }
}
