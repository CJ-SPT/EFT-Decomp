// Reconstructed from original AnimationSystem.Types metadata and native bytes.
// Evidence: evidence/animation-types-contract.json. Unity APIs remain DLL dependencies.

using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000007")]
public interface IAnimator : IAnimatorNotificator
{
    [Token(Token = "0x17000001")]
    string name
    {
        [Token(Token = "0x6000006")]
        get;
    }

    [Token(Token = "0x17000002")]
    bool enabled
    {
        [Token(Token = "0x6000007")]
        get;
        [Token(Token = "0x6000008")]
        set;
    }

    [Token(Token = "0x17000003")]
    RuntimeAnimatorController runtimeAnimatorController
    {
        [Token(Token = "0x6000009")]
        get;
        [Token(Token = "0x600000A")]
        set;
    }

    [Token(Token = "0x17000004")]
    AnimatorUpdateMode updateMode
    {
        [Token(Token = "0x600000B")]
        get;
        [Token(Token = "0x600000C")]
        set;
    }

    [Token(Token = "0x17000005")]
    AnimatorCullingMode cullingMode
    {
        [Token(Token = "0x600000D")]
        get;
        [Token(Token = "0x600000E")]
        set;
    }

    [Token(Token = "0x17000006")]
    int layerCount
    {
        [Token(Token = "0x600000F")]
        get;
    }

    [Token(Token = "0x17000007")]
    float speed
    {
        [Token(Token = "0x6000010")]
        get;
        [Token(Token = "0x6000011")]
        set;
    }

    [Token(Token = "0x17000008")]
    int parameterCount
    {
        [Token(Token = "0x6000012")]
        get;
    }

    [Token(Token = "0x17000009")]
    Vector3 deltaPosition
    {
        [Token(Token = "0x6000013")]
        get;
    }

    [Token(Token = "0x1700000A")]
    Quaternion deltaRotation
    {
        [Token(Token = "0x6000014")]
        get;
    }

    [Token(Token = "0x1700000B")]
    Avatar avatar
    {
        [Token(Token = "0x6000015")]
        get;
        [Token(Token = "0x6000016")]
        set;
    }

    [Token(Token = "0x1700000C")]
    bool keepAnimatorControllerStateOnDisable
    {
        [Token(Token = "0x600001A")]
        get;
        [Token(Token = "0x600001B")]
        set;
    }

    [Token(Token = "0x6000017")]
    AnimatorParameterInfo GetParameter(int parameterIndex);

    [Token(Token = "0x6000018")]
    int GetParameterNameHash(int parameterIndex);

    [Token(Token = "0x6000019")]
    AnimatorControllerParameterType GetParameterType(int parameterIndex);

    [Token(Token = "0x600001C")]
    int StringToHash(string parameterName);

    [Token(Token = "0x600001D")]
    bool IsParameterControlledByCurve(int parameterNameHash);

    [Token(Token = "0x600001E")]
    string GetParameterName(int hash);

    [Token(Token = "0x600001F")]
    string GetStateName(in AnimatorStateInfoWrapper stateInfo);

    [Token(Token = "0x6000020")]
    bool IsInTransition(int layerIndex);

    [Token(Token = "0x6000021")]
    AnimatorStateInfoWrapper GetNextAnimatorStateInfo(int layerIndex);

    [Token(Token = "0x6000022")]
    AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex);

    [Token(Token = "0x6000023")]
    T[] GetBehaviours<T>()
        where T : IStateBehaviour;

    [Token(Token = "0x6000024")]
    void GetBehavioursNonAlloc<T>(List<T> resultsList)
        where T : IStateBehaviour;

    [Token(Token = "0x6000025")]
    void SetLayerWeight(int layerIndex, float weight);

    [Token(Token = "0x6000026")]
    float GetLayerWeight(int layerIndex);

    [Token(Token = "0x6000027")]
    int GetLayerIndex(string layerName);

    [Token(Token = "0x6000028")]
    string GetLayerName(int layerIndex);

    [Token(Token = "0x6000029")]
    float GetCurrentTransitionStartOffset(int layerIndex);

    [Token(Token = "0x600002A")]
    float GetTransitionNormalizedTime(int layerIndex);

    [Token(Token = "0x600002B")]
    float GetFloat(int parameterNameHash);

    [Token(Token = "0x600002C")]
    float GetFloat(string parameterName);

    [Token(Token = "0x600002D")]
    int GetInteger(int parameterNameHash);

    [Token(Token = "0x600002E")]
    int GetInteger(string parameterName);

    [Token(Token = "0x600002F")]
    bool GetBool(int parameterNameHash);

    [Token(Token = "0x6000030")]
    bool GetBool(string parameterName);

    [Token(Token = "0x6000031")]
    void SetBool(string valueName, bool value);

    [Token(Token = "0x6000032")]
    void SetBool(int valueNameHash, bool value);

    [Token(Token = "0x6000033")]
    void SetInteger(int valueNameHash, int value);

    [Token(Token = "0x6000034")]
    void SetInteger(string valueName, int value);

    [Token(Token = "0x6000035")]
    void SetFloat(int valueNameHash, float value);

    [Token(Token = "0x6000036")]
    void SetFloat(string valueName, float value);

    [Token(Token = "0x6000037")]
    void SetTrigger(int triggerNameHash);

    [Token(Token = "0x6000038")]
    void SetTrigger(string triggerName);

    [Token(Token = "0x6000039")]
    void ResetTrigger(int triggerNameHash);

    [Token(Token = "0x600003A")]
    void ResetTrigger(string triggerName);

    [Token(Token = "0x600003B")]
    void Update(float dt);

    [Token(Token = "0x600003C")]
    void Play(string stateName, int layer, float normalizedTime);

    [Token(Token = "0x600003D")]
    void Play(int stateNameHash, int layer, float normalizedTime);

    [Token(Token = "0x600003E")]
    void RebindBones();

    [Token(Token = "0x600003F")]
    bool Reset();

    [Token(Token = "0x6000040")]
    bool HasParameter(int parameterHash);
}
