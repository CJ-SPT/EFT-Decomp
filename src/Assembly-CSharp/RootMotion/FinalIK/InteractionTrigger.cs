// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x200151F")]
[HelpURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Trigger")]
public class InteractionTrigger : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2001520")]
    public class CharacterPosition
    {
        [Token(Token = "0x40080DC")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("If false, will not care where the character stands, as long as it is in contact with the trigger collider.")]
        public bool use;

        [Token(Token = "0x40080DD")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip(
            "The offset of the character's position relative to the trigger in XZ plane. Y position of the character is unlimited as long as it is contact with the collider."
        )]
        public Vector2 offset;

        [Token(Token = "0x40080DE")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("Angle offset from the default forward direction.")]
        [Range(-180f, 180f)]
        public float angleOffset;

        [Token(Token = "0x40080DF")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("Max angular offset of the character's forward from the direction of this trigger.")]
        [Range(0f, 180f)]
        public float maxAngle;

        [Token(Token = "0x40080E0")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("Max offset of the character's position from this range's center.")]
        public float radius;

        [Token(Token = "0x40080E1")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip(
            "If true, will rotate the trigger around it's Y axis relative to the position of the character, so the object can be interacted with from all sides."
        )]
        public bool orbit;

        [Token(Token = "0x40080E2")]
        [FieldOffset(Offset = "0x29")]
        [Tooltip(
            "Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object. For example a gun will be able to be picked up from the same direction relative to the barrel no matter which side the gun is resting on."
        )]
        public bool fixYAxis;

        [Token(Token = "0x1700140E")]
        public Vector3 offset3D
        {
            [Token(Token = "0x600892D")]
            [Address(RVA = "0x23FD540", Offset = "0x23FBF40", VA = "0x1823FD540")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892D token=0x600892D RVA=0x23FD540"); }
        }

        [Token(Token = "0x1700140F")]
        public Vector3 direction3D
        {
            [Token(Token = "0x600892E")]
            [Address(RVA = "0x23FD560", Offset = "0x23FBF60", VA = "0x1823FD560")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892E token=0x600892E RVA=0x23FD560"); }
        }

        [Token(Token = "0x600892F")]
        [Address(RVA = "0x23FD810", Offset = "0x23FC210", VA = "0x1823FD810")]
        public bool IsInRange(Transform character, Transform trigger, out float error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892F token=0x600892F RVA=0x23FD810");
        }

        [Token(Token = "0x6008930")]
        [Address(RVA = "0x23FE2C0", Offset = "0x23FCCC0", VA = "0x1823FE2C0")]
        public CharacterPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008930 token=0x6008930 RVA=0x23FE2C0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001521")]
    public class CameraPosition
    {
        [Token(Token = "0x40080E3")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("What the camera should be looking at to trigger the interaction?")]
        public Collider lookAtTarget;

        [Token(Token = "0x40080E4")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The direction from the lookAtTarget towards the camera (in lookAtTarget's space).")]
        public Vector3 direction;

        [Token(Token = "0x40080E5")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("Max distance from the lookAtTarget to the camera.")]
        public float maxDistance;

        [Token(Token = "0x40080E6")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("Max angle between the direction and the direction towards the camera.")]
        [Range(0f, 180f)]
        public float maxAngle;

        [Token(Token = "0x40080E7")]
        [FieldOffset(Offset = "0x2C")]
        [Tooltip("Fixes the Y axis of the trigger to Vector3.up. This makes the trigger symmetrical relative to the object.")]
        public bool fixYAxis;

        [Token(Token = "0x6008931")]
        [Address(RVA = "0x23FE2D0", Offset = "0x23FCCD0", VA = "0x1823FE2D0")]
        public Quaternion GetRotation()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008931 token=0x6008931 RVA=0x23FE2D0");
        }

        [Token(Token = "0x6008932")]
        [Address(RVA = "0x23FE520", Offset = "0x23FCF20", VA = "0x1823FE520")]
        public bool IsInRange(Transform raycastFrom, RaycastHit hit, Transform trigger, out float error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008932 token=0x6008932 RVA=0x23FE520");
        }

        [Token(Token = "0x6008933")]
        [Address(RVA = "0x23FEAE0", Offset = "0x23FD4E0", VA = "0x1823FEAE0")]
        public CameraPosition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008933 token=0x6008933 RVA=0x23FEAE0");
        }
    }

    [Serializable]
    [Token(Token = "0x2001522")]
    public class Range
    {
        [Serializable]
        [Token(Token = "0x2001523")]
        public class Interaction
        {
            [Token(Token = "0x40080ED")]
            [FieldOffset(Offset = "0x10")]
            [Tooltip("The InteractionObject to interact with.")]
            public InteractionObject interactionObject;

            [Token(Token = "0x40080EE")]
            [FieldOffset(Offset = "0x18")]
            [Tooltip("The effectors to interact with.")]
            public FullBodyBipedEffector[] effectors;

            [Token(Token = "0x6008936")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public Interaction()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008936 token=0x6008936 RVA=0x6C2000");
            }
        }

        [Token(Token = "0x40080E8")]
        [FieldOffset(Offset = "0x10")]
        [HideInInspector]
        [SerializeField]
        public string name;

        [Token(Token = "0x40080E9")]
        [FieldOffset(Offset = "0x18")]
        [HideInInspector]
        [SerializeField]
        public bool show;

        [Token(Token = "0x40080EA")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The range for the character's position and rotation.")]
        public CharacterPosition characterPosition;

        [Token(Token = "0x40080EB")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("The range for the character camera's position and rotation.")]
        public CameraPosition cameraPosition;

        [Token(Token = "0x40080EC")]
        [FieldOffset(Offset = "0x30")]
        [Tooltip("Definitions of the interactions associated with this range.")]
        public Interaction[] interactions;

        [Token(Token = "0x6008934")]
        [Address(RVA = "0x23FEB60", Offset = "0x23FD560", VA = "0x1823FEB60")]
        public bool IsInRange(Transform character, Transform raycastFrom, RaycastHit raycastHit, Transform trigger, out float maxError)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008934 token=0x6008934 RVA=0x23FEB60");
        }

        [Token(Token = "0x6008935")]
        [Address(RVA = "0x1ABAC60", Offset = "0x1AB9660", VA = "0x181ABAC60")]
        public Range()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008935 token=0x6008935 RVA=0x1ABAC60");
        }
    }

    [Token(Token = "0x40080DB")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip(
        "The valid ranges of the character's and/or it's camera's position for triggering interaction when the character is in contact with the collider of this trigger."
    )]
    public Range[] ranges;

    [Token(Token = "0x6008927")]
    [Address(RVA = "0x23FCFF0", Offset = "0x23FB9F0", VA = "0x1823FCFF0")]
    [ContextMenu("TUTORIAL VIDEO")]
    private void OpenTutorial4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008927 token=0x6008927 RVA=0x23FCFF0");
    }

    [Token(Token = "0x6008928")]
    [Address(RVA = "0x23FD050", Offset = "0x23FBA50", VA = "0x1823FD050")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008928 token=0x6008928 RVA=0x23FD050");
    }

    [Token(Token = "0x6008929")]
    [Address(RVA = "0x23FD0B0", Offset = "0x23FBAB0", VA = "0x1823FD0B0")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008929 token=0x6008929 RVA=0x23FD0B0");
    }

    [Token(Token = "0x600892A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892A token=0x600892A RVA=0x6C2000");
    }

    [Token(Token = "0x600892B")]
    [Address(RVA = "0x23FD110", Offset = "0x23FBB10", VA = "0x1823FD110")]
    public int GetBestRangeIndex(Transform character, Transform raycastFrom, RaycastHit raycastHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892B token=0x600892B RVA=0x23FD110");
    }

    [Token(Token = "0x600892C")]
    [Address(RVA = "0x23FD470", Offset = "0x23FBE70", VA = "0x1823FD470")]
    public InteractionTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600892C token=0x600892C RVA=0x23FD470");
    }
}
