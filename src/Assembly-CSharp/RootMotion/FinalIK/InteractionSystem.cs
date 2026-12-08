// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace RootMotion.FinalIK;

[Token(Token = "0x200151A")]
[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction System")]
public class InteractionSystem : MonoBehaviour
{
    [Token(Token = "0x200151B")]
    public delegate void InteractionDelegate(FullBodyBipedEffector effectorType, InteractionObject interactionObject);

    [Token(Token = "0x200151C")]
    public delegate void InteractionEventDelegate(
        FullBodyBipedEffector effectorType,
        InteractionObject interactionObject,
        InteractionObject.InteractionEvent interactionEvent
    );

    [Token(Token = "0x40080B7")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("If not empty, only the targets with the specified tag will be used by this Interaction System.")]
    public string targetTag;

    [Token(Token = "0x40080B8")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("The fade in time of the interaction.")]
    public float fadeInTime;

    [Token(Token = "0x40080B9")]
    [FieldOffset(Offset = "0x2C")]
    [Tooltip("The master speed for all interactions.")]
    public float speed;

    [Token(Token = "0x40080BA")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip(
        "If > 0, lerps all the FBBIK channels used by the Interaction System back to their default or initial values when not in interaction."
    )]
    public float resetToDefaultsSpeed;

    [Token(Token = "0x40080BB")]
    [FieldOffset(Offset = "0x38")]
    [Header("Triggering")]
    [Tooltip("The collider that registers OnTriggerEnter and OnTriggerExit events with InteractionTriggers.")]
    [FormerlySerializedAs("collider")]
    public Collider characterCollider;

    [Token(Token = "0x40080BC")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Will be used by Interaction Triggers that need the camera's position. Assign the first person view character camera.")]
    [FormerlySerializedAs("camera")]
    public Transform FPSCamera;

    [Token(Token = "0x40080BD")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip(
        "The layers that will be raycasted from the camera (along camera.forward). All InteractionTrigger look at target colliders should be included."
    )]
    public LayerMask camRaycastLayers;

    [Token(Token = "0x40080BE")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("Max distance of raycasting from the camera.")]
    public float camRaycastDistance;

    [Token(Token = "0x40080BF")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private List<InteractionTrigger> triggersInRange__BackingField;

    [Token(Token = "0x40080C0")]
    [FieldOffset(Offset = "0x58")]
    private List<InteractionTrigger> inContact;

    [Token(Token = "0x40080C1")]
    [FieldOffset(Offset = "0x60")]
    private List<int> bestRangeIndexes;

    [Token(Token = "0x40080C2")]
    [FieldOffset(Offset = "0x68")]
    public InteractionDelegate OnInteractionStart;

    [Token(Token = "0x40080C3")]
    [FieldOffset(Offset = "0x70")]
    public InteractionDelegate OnInteractionPause;

    [Token(Token = "0x40080C4")]
    [FieldOffset(Offset = "0x78")]
    public InteractionDelegate OnInteractionPickUp;

    [Token(Token = "0x40080C5")]
    [FieldOffset(Offset = "0x80")]
    public InteractionDelegate OnInteractionResume;

    [Token(Token = "0x40080C6")]
    [FieldOffset(Offset = "0x88")]
    public InteractionDelegate OnInteractionStop;

    [Token(Token = "0x40080C7")]
    [FieldOffset(Offset = "0x90")]
    public InteractionEventDelegate OnInteractionEvent;

    [Token(Token = "0x40080C8")]
    [FieldOffset(Offset = "0x98")]
    public RaycastHit raycastHit;

    [Token(Token = "0x40080C9")]
    [FieldOffset(Offset = "0xC8")]
    [Space(10f)]
    [Tooltip("Reference to the FBBIK component.")]
    [SerializeField]
    private FullBodyBipedIK fullBody;

    [Token(Token = "0x40080CA")]
    [FieldOffset(Offset = "0xD0")]
    [Tooltip("Handles looking at the interactions.")]
    public InteractionLookAt lookAt;

    [Token(Token = "0x40080CB")]
    [FieldOffset(Offset = "0xD8")]
    private InteractionEffector[] interactionEffectors;

    [Token(Token = "0x40080CC")]
    [FieldOffset(Offset = "0xE0")]
    private bool initiated;

    [Token(Token = "0x40080CD")]
    [FieldOffset(Offset = "0xE8")]
    private Collider lastCollider;

    [Token(Token = "0x40080CE")]
    [FieldOffset(Offset = "0xF0")]
    private Collider c;

    [Token(Token = "0x1700140B")]
    public bool inInteraction
    {
        [Token(Token = "0x60088E0")]
        [Address(RVA = "0x23F5C00", Offset = "0x23F4600", VA = "0x1823F5C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E0 token=0x60088E0 RVA=0x23F5C00"); }
    }

    [Token(Token = "0x1700140C")]
    public FullBodyBipedIK ik
    {
        [Token(Token = "0x60088FA")]
        [Address(RVA = "0x722D10", Offset = "0x721710", VA = "0x180722D10")]
        get
        {
            // Reimplemented token=0x060088FA nativeRVA=0x722D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.fullBody;
        }
    }

    [Token(Token = "0x1700140D")]
    public List<InteractionTrigger> triggersInRange
    {
        [Token(Token = "0x60088FB")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060088FB nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.triggersInRange__BackingField;
        }
        [Token(Token = "0x60088FC")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088FC token=0x60088FC RVA=0x7226F0"); }
    }

    [Token(Token = "0x60088DA")]
    [Address(RVA = "0x23F59C0", Offset = "0x23F43C0", VA = "0x1823F59C0")]
    [ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
    private void OpenTutorial1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DA token=0x60088DA RVA=0x23F59C0");
    }

    [Token(Token = "0x60088DB")]
    [Address(RVA = "0x23F5A20", Offset = "0x23F4420", VA = "0x1823F5A20")]
    [ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
    private void OpenTutorial2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DB token=0x60088DB RVA=0x23F5A20");
    }

    [Token(Token = "0x60088DC")]
    [Address(RVA = "0x23F5A80", Offset = "0x23F4480", VA = "0x1823F5A80")]
    [ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
    private void OpenTutorial3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DC token=0x60088DC RVA=0x23F5A80");
    }

    [Token(Token = "0x60088DD")]
    [Address(RVA = "0x23F5AE0", Offset = "0x23F44E0", VA = "0x1823F5AE0")]
    [ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
    private void OpenTutorial4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DD token=0x60088DD RVA=0x23F5AE0");
    }

    [Token(Token = "0x60088DE")]
    [Address(RVA = "0x23F5B40", Offset = "0x23F4540", VA = "0x1823F5B40")]
    [ContextMenu("Support Group")]
    private void SupportGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DE token=0x60088DE RVA=0x23F5B40");
    }

    [Token(Token = "0x60088DF")]
    [Address(RVA = "0x23F5BA0", Offset = "0x23F45A0", VA = "0x1823F5BA0")]
    [ContextMenu("Asset Store Thread")]
    private void ASThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088DF token=0x60088DF RVA=0x23F5BA0");
    }

    [Token(Token = "0x60088E1")]
    [Address(RVA = "0x23F5CD0", Offset = "0x23F46D0", VA = "0x1823F5CD0")]
    public bool IsInInteraction(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E1 token=0x60088E1 RVA=0x23F5CD0");
    }

    [Token(Token = "0x60088E2")]
    [Address(RVA = "0x23F5DA0", Offset = "0x23F47A0", VA = "0x1823F5DA0")]
    public bool IsPaused(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E2 token=0x60088E2 RVA=0x23F5DA0");
    }

    [Token(Token = "0x60088E3")]
    [Address(RVA = "0x23F5E70", Offset = "0x23F4870", VA = "0x1823F5E70")]
    public bool IsPaused()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E3 token=0x60088E3 RVA=0x23F5E70");
    }

    [Token(Token = "0x60088E4")]
    [Address(RVA = "0x23F5F40", Offset = "0x23F4940", VA = "0x1823F5F40")]
    public bool IsInSync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E4 token=0x60088E4 RVA=0x23F5F40");
    }

    [Token(Token = "0x60088E5")]
    [Address(RVA = "0x23F6090", Offset = "0x23F4A90", VA = "0x1823F6090")]
    public bool StartInteraction(FullBodyBipedEffector effectorType, InteractionObject interactionObject, bool interrupt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E5 token=0x60088E5 RVA=0x23F6090");
    }

    [Token(Token = "0x60088E6")]
    [Address(RVA = "0x23F6210", Offset = "0x23F4C10", VA = "0x1823F6210")]
    public bool PauseInteraction(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E6 token=0x60088E6 RVA=0x23F6210");
    }

    [Token(Token = "0x60088E7")]
    [Address(RVA = "0x23F62A0", Offset = "0x23F4CA0", VA = "0x1823F62A0")]
    public bool ResumeInteraction(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E7 token=0x60088E7 RVA=0x23F62A0");
    }

    [Token(Token = "0x60088E8")]
    [Address(RVA = "0x23F6330", Offset = "0x23F4D30", VA = "0x1823F6330")]
    public bool StopInteraction(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E8 token=0x60088E8 RVA=0x23F6330");
    }

    [Token(Token = "0x60088E9")]
    [Address(RVA = "0x23F63C0", Offset = "0x23F4DC0", VA = "0x1823F63C0")]
    public void PauseAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088E9 token=0x60088E9 RVA=0x23F63C0");
    }

    [Token(Token = "0x60088EA")]
    [Address(RVA = "0x23F6460", Offset = "0x23F4E60", VA = "0x1823F6460")]
    public void ResumeAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088EA token=0x60088EA RVA=0x23F6460");
    }

    [Token(Token = "0x60088EB")]
    [Address(RVA = "0x23F6550", Offset = "0x23F4F50", VA = "0x1823F6550")]
    public void StopAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088EB token=0x60088EB RVA=0x23F6550");
    }

    [Token(Token = "0x60088EC")]
    [Address(RVA = "0x23F65E0", Offset = "0x23F4FE0", VA = "0x1823F65E0")]
    public InteractionObject GetInteractionObject(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088EC token=0x60088EC RVA=0x23F65E0");
    }

    [Token(Token = "0x60088ED")]
    [Address(RVA = "0x23F6670", Offset = "0x23F5070", VA = "0x1823F6670")]
    public float GetProgress(FullBodyBipedEffector effectorType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088ED token=0x60088ED RVA=0x23F6670");
    }

    [Token(Token = "0x60088EE")]
    [Address(RVA = "0x23F6700", Offset = "0x23F5100", VA = "0x1823F6700")]
    public float GetMinActiveProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088EE token=0x60088EE RVA=0x23F6700");
    }

    [Token(Token = "0x60088EF")]
    [Address(RVA = "0x23F6800", Offset = "0x23F5200", VA = "0x1823F6800")]
    public bool TriggerInteraction(int index, bool interrupt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088EF token=0x60088EF RVA=0x23F6800");
    }

    [Token(Token = "0x60088F0")]
    [Address(RVA = "0x23F6A20", Offset = "0x23F5420", VA = "0x1823F6A20")]
    public bool TriggerInteraction(int index, bool interrupt, out InteractionObject interactionObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F0 token=0x60088F0 RVA=0x23F6A20");
    }

    [Token(Token = "0x60088F1")]
    [Address(RVA = "0x23F6CD0", Offset = "0x23F56D0", VA = "0x1823F6CD0")]
    public bool TriggerInteraction(int index, bool interrupt, out InteractionTarget interactionTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F1 token=0x60088F1 RVA=0x23F6CD0");
    }

    [Token(Token = "0x60088F2")]
    [Address(RVA = "0x23F70B0", Offset = "0x23F5AB0", VA = "0x1823F70B0")]
    public InteractionTrigger.Range GetClosestInteractionRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F2 token=0x60088F2 RVA=0x23F70B0");
    }

    [Token(Token = "0x60088F3")]
    [Address(RVA = "0x23F71A0", Offset = "0x23F5BA0", VA = "0x1823F71A0")]
    public InteractionObject GetClosestInteractionObjectInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F3 token=0x60088F3 RVA=0x23F71A0");
    }

    [Token(Token = "0x60088F4")]
    [Address(RVA = "0x23F71F0", Offset = "0x23F5BF0", VA = "0x1823F71F0")]
    public InteractionTarget GetClosestInteractionTargetInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F4 token=0x60088F4 RVA=0x23F71F0");
    }

    [Token(Token = "0x60088F5")]
    [Address(RVA = "0x23F7260", Offset = "0x23F5C60", VA = "0x1823F7260")]
    public InteractionObject[] GetClosestInteractionObjectsInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F5 token=0x60088F5 RVA=0x23F7260");
    }

    [Token(Token = "0x60088F6")]
    [Address(RVA = "0x23F7400", Offset = "0x23F5E00", VA = "0x1823F7400")]
    public InteractionTarget[] GetClosestInteractionTargetsInRange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F6 token=0x60088F6 RVA=0x23F7400");
    }

    [Token(Token = "0x60088F7")]
    [Address(RVA = "0x23F75C0", Offset = "0x23F5FC0", VA = "0x1823F75C0")]
    public bool TriggerEffectorsReady(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F7 token=0x60088F7 RVA=0x23F75C0");
    }

    [Token(Token = "0x60088F8")]
    [Address(RVA = "0x23F79A0", Offset = "0x23F63A0", VA = "0x1823F79A0")]
    public InteractionTrigger.Range GetTriggerRange(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F8 token=0x60088F8 RVA=0x23F79A0");
    }

    [Token(Token = "0x60088F9")]
    [Address(RVA = "0x23F7AE0", Offset = "0x23F64E0", VA = "0x1823F7AE0")]
    public int GetClosestTriggerIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088F9 token=0x60088F9 RVA=0x23F7AE0");
    }

    [Token(Token = "0x60088FD")]
    [Address(RVA = "0x23F7D90", Offset = "0x23F6790", VA = "0x1823F7D90", Slot = "4")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088FD token=0x60088FD RVA=0x23F7D90");
    }

    [Token(Token = "0x60088FE")]
    [Address(RVA = "0x23F8730", Offset = "0x23F7130", VA = "0x1823F8730")]
    private void InteractionPause(FullBodyBipedEffector effector, InteractionObject interactionObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088FE token=0x60088FE RVA=0x23F8730");
    }

    [Token(Token = "0x60088FF")]
    [Address(RVA = "0x23F8750", Offset = "0x23F7150", VA = "0x1823F8750")]
    private void InteractionResume(FullBodyBipedEffector effector, InteractionObject interactionObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060088FF token=0x60088FF RVA=0x23F8750");
    }

    [Token(Token = "0x6008900")]
    [Address(RVA = "0x23F8750", Offset = "0x23F7150", VA = "0x1823F8750")]
    private void InteractionStop(FullBodyBipedEffector effector, InteractionObject interactionObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008900 token=0x6008900 RVA=0x23F8750");
    }

    [Token(Token = "0x6008901")]
    [Address(RVA = "0x23F8770", Offset = "0x23F7170", VA = "0x1823F8770")]
    private void LookAtInteraction(FullBodyBipedEffector effector, InteractionObject interactionObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008901 token=0x6008901 RVA=0x23F8770");
    }

    [Token(Token = "0x6008902")]
    [Address(RVA = "0x23F88D0", Offset = "0x23F72D0", VA = "0x1823F88D0")]
    public void OnTriggerEnter(Collider c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008902 token=0x6008902 RVA=0x23F88D0");
    }

    [Token(Token = "0x6008903")]
    [Address(RVA = "0x23F8A70", Offset = "0x23F7470", VA = "0x1823F8A70")]
    public void OnTriggerExit(Collider c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008903 token=0x6008903 RVA=0x23F8A70");
    }

    [Token(Token = "0x6008904")]
    [Address(RVA = "0x23F8BA0", Offset = "0x23F75A0", VA = "0x1823F8BA0")]
    private bool ContactIsInRange(int index, out int bestRangeIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008904 token=0x6008904 RVA=0x23F8BA0");
    }

    [Token(Token = "0x6008905")]
    [Address(RVA = "0x23F8DF0", Offset = "0x23F77F0", VA = "0x1823F8DF0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008905 token=0x6008905 RVA=0x23F8DF0");
    }

    [Token(Token = "0x6008906")]
    [Address(RVA = "0x23F90B0", Offset = "0x23F7AB0", VA = "0x1823F90B0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008906 token=0x6008906 RVA=0x23F90B0");
    }

    [Token(Token = "0x6008907")]
    [Address(RVA = "0x23F9440", Offset = "0x23F7E40", VA = "0x1823F9440")]
    private void Raycasting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008907 token=0x6008907 RVA=0x23F9440");
    }

    [Token(Token = "0x6008908")]
    [Address(RVA = "0x23F96E0", Offset = "0x23F80E0", VA = "0x1823F96E0")]
    private void UpdateTriggerEventBroadcasting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008908 token=0x6008908 RVA=0x23F96E0");
    }

    [Token(Token = "0x6008909")]
    [Address(RVA = "0x23F9E60", Offset = "0x23F8860", VA = "0x1823F9E60")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008909 token=0x6008909 RVA=0x23F9E60");
    }

    [Token(Token = "0x600890A")]
    [Address(RVA = "0x23FA0E0", Offset = "0x23F8AE0", VA = "0x1823FA0E0")]
    private void OnPreFBBIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890A token=0x600890A RVA=0x23FA0E0");
    }

    [Token(Token = "0x600890B")]
    [Address(RVA = "0x23FA3C0", Offset = "0x23F8DC0", VA = "0x1823FA3C0")]
    private void OnPostFBBIK()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890B token=0x600890B RVA=0x23FA3C0");
    }

    [Token(Token = "0x600890C")]
    [Address(RVA = "0x23FA6D0", Offset = "0x23F90D0", VA = "0x1823FA6D0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890C token=0x600890C RVA=0x23FA6D0");
    }

    [Token(Token = "0x600890D")]
    [Address(RVA = "0x23FADB0", Offset = "0x23F97B0", VA = "0x1823FADB0")]
    private bool IsValid(bool log)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890D token=0x600890D RVA=0x23FADB0");
    }

    [Token(Token = "0x600890E")]
    [Address(RVA = "0x23FAF10", Offset = "0x23F9910", VA = "0x1823FAF10")]
    private bool TriggerIndexIsValid(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890E token=0x600890E RVA=0x23FAF10");
    }

    [Token(Token = "0x600890F")]
    [Address(RVA = "0x23FB0C0", Offset = "0x23F9AC0", VA = "0x1823FB0C0")]
    [ContextMenu("User Manual")]
    private void OpenUserManual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600890F token=0x600890F RVA=0x23FB0C0");
    }

    [Token(Token = "0x6008910")]
    [Address(RVA = "0x23FB120", Offset = "0x23F9B20", VA = "0x1823FB120")]
    [ContextMenu("Scrpt Reference")]
    private void OpenScriptReference()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008910 token=0x6008910 RVA=0x23FB120");
    }

    [Token(Token = "0x6008911")]
    [Address(RVA = "0x23FB180", Offset = "0x23F9B80", VA = "0x1823FB180")]
    public InteractionSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008911 token=0x6008911 RVA=0x23FB180");
    }
}
