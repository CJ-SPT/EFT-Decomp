// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x2000014")]
[CreateAssetMenu]
public class RootMotionBlendTable : ScriptableObject, IBlendParametersKeeper
{
    [Serializable]
    [Token(Token = "0x2000015")]
    public class ParameterSettings
    {
        [Token(Token = "0x4000056")]
        [FieldOffset(Offset = "0x10")]
        public string ParamName;

        [Token(Token = "0x4000057")]
        [FieldOffset(Offset = "0x18")]
        public float MinValue;

        [Token(Token = "0x4000058")]
        [FieldOffset(Offset = "0x1C")]
        public float MaxValue;

        [Token(Token = "0x4000059")]
        [FieldOffset(Offset = "0x20")]
        public float StepDensity;

        [Token(Token = "0x400005A")]
        [FieldOffset(Offset = "0x24")]
        private int _cachedTotalSteps;

        [Token(Token = "0x1700001F")]
        public float Range
        {
            [Token(Token = "0x6000081")]
            [Address(RVA = "0x4BA9F80", Offset = "0x4BA8980", VA = "0x184BA9F80")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000081 token=0x6000081 RVA=0x4BA9F80"); }
        }

        [Token(Token = "0x17000020")]
        public int TotalSteps
        {
            [Token(Token = "0x6000082")]
            [Address(RVA = "0x4BA9FA0", Offset = "0x4BA89A0", VA = "0x184BA9FA0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000082 token=0x6000082 RVA=0x4BA9FA0"); }
        }

        [Token(Token = "0x6000083")]
        [Address(RVA = "0x4BA9FD0", Offset = "0x4BA89D0", VA = "0x184BA9FD0")]
        public float GetValue(int step)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000083 token=0x6000083 RVA=0x4BA9FD0");
        }

        [Token(Token = "0x6000084")]
        [Address(RVA = "0x4BA9FF0", Offset = "0x4BA89F0", VA = "0x184BA9FF0")]
        public void GetStep(out int indexA, out int indexB, out float t, float value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000084 token=0x6000084 RVA=0x4BA9FF0");
        }

        [Token(Token = "0x6000085")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public ParameterSettings()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000085 token=0x6000085 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x2000016")]
    public struct ParameterRelatedCurve
    {
        [Token(Token = "0x400005B")]
        [FieldOffset(Offset = "0x0")]
        public AnimationCurve curve;

        [Token(Token = "0x400005C")]
        [FieldOffset(Offset = "0x8")]
        public int parameterHash;
    }

    [Token(Token = "0x400004E")]
    [FieldOffset(Offset = "0x18")]
    public TextAsset GeneratedData;

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x20")]
    public string AnimatorPath;

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x28")]
    public string ClipsKeeperPath;

    [Token(Token = "0x4000051")]
    [FieldOffset(Offset = "0x30")]
    public string RootBoneName;

    [Token(Token = "0x4000052")]
    [FieldOffset(Offset = "0x38")]
    public List<ParameterSettings> Parameters;

    [Token(Token = "0x4000053")]
    [FieldOffset(Offset = "0x40")]
    public List<string> StoreRotationStatesWhitelist;

    [Token(Token = "0x4000054")]
    [FieldOffset(Offset = "0x48")]
    public List<string> UsingCurvesForDPClipNames;

    [NonSerialized]
    [Token(Token = "0x4000055")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<int, ComputedNode> _loadedNodes;

    [Token(Token = "0x600007B")]
    [Address(RVA = "0x4BA9700", Offset = "0x4BA8100", VA = "0x184BA9700")]
    public void LoadNodes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=0x4BA9700");
    }

    [Token(Token = "0x600007C")]
    [Address(RVA = "0x4BA9A30", Offset = "0x4BA8430", VA = "0x184BA9A30")]
    public bool IsValidStateToStoreRotation(string stateName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=0x4BA9A30");
    }

    [Token(Token = "0x600007D")]
    [Address(RVA = "0x4BA9BC0", Offset = "0x4BA85C0", VA = "0x184BA9BC0")]
    public bool IsValidClipForCurvesDP(string clipName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007D token=0x600007D RVA=0x4BA9BC0");
    }

    [Token(Token = "0x600007E")]
    [Address(RVA = "0x4BA9D50", Offset = "0x4BA8750", VA = "0x184BA9D50", Slot = "4")]
    public ParameterSettings GetParameter(int paramHash)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007E token=0x600007E RVA=0x4BA9D50");
    }

    [Token(Token = "0x600007F")]
    [Address(RVA = "0x4BA9E40", Offset = "0x4BA8840", VA = "0x184BA9E40")]
    public ParameterSettings GetParameter(string paramName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007F token=0x600007F RVA=0x4BA9E40");
    }

    [Token(Token = "0x6000080")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public RootMotionBlendTable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000080 token=0x6000080 RVA=0x9624C0");
    }
}
