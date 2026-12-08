// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20024D0")]
[RequireComponent(typeof(AudioArray))]
public sealed class AreaLevelAudio : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024D1")]
    [CompilerGenerated]
    private struct _003CLevelChanged_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x400CFC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CFC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CFC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AreaLevelAudio _003C_003E4__this;

        [Token(Token = "0x400CFC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public bool silent;

        [Token(Token = "0x400CFC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E79D")]
        [Address(RVA = "0xCE4BF0", Offset = "0xCE35F0", VA = "0x180CE4BF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E79D token=0x600E79D RVA=0xCE4BF0");
        }

        [Token(Token = "0x600E79E")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E79E token=0x600E79E RVA=0x9C8840");
        }
    }

    [Token(Token = "0x400CFBB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private RelatedSounds _soundsData;

    [Token(Token = "0x400CFBC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private EAreaStatus _areaStatus;

    [Token(Token = "0x400CFBD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private EAreaStatus _previousAreaStatus;

    [Token(Token = "0x400CFBE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private ELightStatus _lightStatus;

    [Token(Token = "0x400CFBF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    private ELightStatus _previousLightStatus;

    [Token(Token = "0x400CFC0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private AudioSequence _workingAudioSequence;

    [Token(Token = "0x400CFC1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private AudioArray _audioArray;

    [Token(Token = "0x1700216B")]
    public EAreaStatus AreaStatus
    {
        [Token(Token = "0x600E78E")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        get
        {
            // Reimplemented token=0x0600E78E nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._areaStatus;
        }
        [Token(Token = "0x600E78F")]
        [Address(RVA = "0xCE43F0", Offset = "0xCE2DF0", VA = "0x180CE43F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E78F token=0x600E78F RVA=0xCE43F0"); }
    }

    [Token(Token = "0x1700216C")]
    public ELightStatus LightStatus
    {
        [Token(Token = "0x600E791")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x0600E791 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lightStatus;
        }
        [Token(Token = "0x600E790")]
        [Address(RVA = "0xCE4400", Offset = "0xCE2E00", VA = "0x180CE4400")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E790 token=0x600E790 RVA=0xCE4400"); }
    }

    [Token(Token = "0x1700216D")]
    private AudioArray AudioArray
    {
        [Token(Token = "0x600E792")]
        [Address(RVA = "0xCE4410", Offset = "0xCE2E10", VA = "0x180CE4410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E792 token=0x600E792 RVA=0xCE4410"); }
    }

    [Token(Token = "0x600E793")]
    [Address(RVA = "0xCE4570", Offset = "0xCE2F70", VA = "0x180CE4570")]
    public void Init(
        RelatedSounds soundsData,
        [Optional] [DefaultParameterValue(0)] ELightStatus lightStatus,
        [Optional] [MetadataOffset(Offset = "0x10E4B7")] EAreaStatus areaStatus
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E793 token=0x600E793 RVA=0xCE4570");
    }

    [Token(Token = "0x600E794")]
    [Address(RVA = "0xCE4650", Offset = "0xCE3050", VA = "0x180CE4650")]
    public void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E794 token=0x600E794 RVA=0xCE4650");
    }

    [Token(Token = "0x600E795")]
    [Address(RVA = "0xCE4670", Offset = "0xCE3070", VA = "0x180CE4670")]
    public void Select()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E795 token=0x600E795 RVA=0xCE4670");
    }

    [Token(Token = "0x600E796")]
    [Address(RVA = "0xCE4700", Offset = "0xCE3100", VA = "0x180CE4700")]
    [AsyncStateMachine(typeof(_003CLevelChanged_003Ed__18))]
    public void LevelChanged(bool silent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E796 token=0x600E796 RVA=0xCE4700");
    }

    [Token(Token = "0x600E797")]
    [Address(RVA = "0xCE48E0", Offset = "0xCE32E0", VA = "0x180CE48E0")]
    public void PlayOneShot(AudioClip sound, bool volumetric)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E797 token=0x600E797 RVA=0xCE48E0");
    }

    [Token(Token = "0x600E798")]
    [Address(RVA = "0xCE4930", Offset = "0xCE3330", VA = "0x180CE4930")]
    public void PlayOneShot(EAreaActivityType soundType, bool volumetric)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E798 token=0x600E798 RVA=0xCE4930");
    }

    [Token(Token = "0x600E799")]
    [Address(RVA = "0xCE49A0", Offset = "0xCE33A0", VA = "0x180CE49A0")]
    private void UpdateStatus(ELightStatus lightStatus, EAreaStatus areaStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E799 token=0x600E799 RVA=0xCE49A0");
    }

    [Token(Token = "0x600E79A")]
    [Address(RVA = "0xCE4BB0", Offset = "0xCE35B0", VA = "0x180CE4BB0")]
    private void ResetStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E79A token=0x600E79A RVA=0xCE4BB0");
    }

    [Token(Token = "0x600E79B")]
    [Address(RVA = "0xCE4BC0", Offset = "0xCE35C0", VA = "0x180CE4BC0")]
    public void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E79B token=0x600E79B RVA=0xCE4BC0");
    }

    [Token(Token = "0x600E79C")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public AreaLevelAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E79C token=0x600E79C RVA=0x6C3700");
    }
}
