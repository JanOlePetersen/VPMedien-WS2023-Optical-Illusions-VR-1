using System;
using Unity.Mathematics;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Utilities;
#if BURST_PRESENT
using Unity.Burst;
#endif

namespace Unity.VPTemplate
{
    /// <summary>
    /// Grab transformer which supports moving and rotating unconstrained with one or two interactors.
    /// Also allows clamped or unclamped scaling when using two interactors.
    /// Allows axis constraints on translation.
    /// This is the default grab transformer.
    /// </summary>
    /// <seealso cref="XRGrabInteractable"/>
    [AddComponentMenu("XR/Transformers/XR General Grab Transformer", 11)]
    [HelpURL(XRHelpURLConstants.k_XRGeneralGrabTransformer)]
#if BURST_PRESENT
    [BurstCompile]
#endif
    public class XRGeneralGrabTransformer : XRBaseGrabTransformer
    {
        /// <summary>
        /// Axis constraint enum.
        /// </summary>
        /// <seealso cref="permittedDisplacementAxes"/>
        [Flags]
        public enum ManipulationAxes
        {
            /// <summary>
            /// X-axis movement is permitted.
            /// </summary>
            X = 1 << 0,

            /// <summary>
            /// Y-axis movement is permitted.
            /// </summary>
            Y = 1 << 1,

            /// <summary>
            /// Z-axis movement is permitted.
            /// </summary>
            Z = 1 << 2,

            /// <summary>
            /// All axes movement is permitted.
            /// Shortcut for <c>ManipulationAxes.X | ManipulationAxes.Y | ManipulationAxes.Z</c>.
            /// </summary>
            All = X | Y | Z,
        }

        protected void Awake()
        {
            m_InitialScale = transform.localScale;
            var maxComponent = Mathf.Max(Mathf.Abs(m_InitialScale.x), Mathf.Abs(m_InitialScale.y), Mathf.Abs(m_InitialScale.z));
            m_InitialScaleProportions = m_InitialScale.SafeDivide(new Vector3(maxComponent, maxComponent, maxComponent));
        }

        /// <inheritdoc />
        public override void Process(XRGrabInteractable grabInteractable, XRInteractionUpdateOrder.UpdatePhase updatePhase, ref Pose targetPose, ref Vector3 localScale)
        {
            switch (updatePhase)
            {
                case XRInteractionUpdateOrder.UpdatePhase.Dynamic:
                case XRInteractionUpdateOrder.UpdatePhase.OnBeforeRender:
                {
                    UpdateTarget(grabInteractable, ref targetPose, ref localScale);
                    break;
                }
            }
        }

        /// <inheritdoc />
        public override void OnGrab(XRGrabInteractable grabInteractable)
        {
            base.OnGrab(grabInteractable);

            var interactor = grabInteractable.interactorsSelecting[0];
            var grabInteractableTransform = grabInteractable.transform;
            var grabAttachTransform = grabInteractable.GetAttachTransform(interactor);

            m_ScaleValueProvider = interactor as IXRScaleValueProvider;
            m_HasScaleValueProvider = m_ScaleValueProvider != null;

            m_OriginalObjectPose = grabInteractableTransform.GetWorldPose();
            m_OriginalInteractorPose = interactor.GetAttachTransform(grabInteractable).GetWorldPose();
            m_OriginalInteractor = interactor;
            m_LastGrabCount = 1;

            Vector3 offsetTargetPosition = Vector3.zero;
            Quaternion offsetTargetRotation = Quaternion.identity;

            Quaternion capturedRotation = m_OriginalObjectPose.rotation;
            if (grabInteractable.trackRotation)
            {
                capturedRotation = m_OriginalInteractorPose.rotation;

                offsetTargetRotation = Quaternion.Inverse(Quaternion.Inverse(m_OriginalObjectPose.rotation) * grabAttachTransform.rotation);
            }

            Vector3 capturedPosition = m_OriginalObjectPose.position;
            if (grabInteractable.trackPosition)
            {
                capturedPosition = m_OriginalInteractorPose.position;

                // Calculate offset of the grab interactable's position relative to its attach transform
                var attachOffset = m_OriginalObjectPose.position - grabAttachTransform.position;

                offsetTargetPosition = grabInteractable.trackRotation ? grabAttachTransform.InverseTransformDirection(attachOffset) : attachOffset;
            }

            // Cache axis settings on grab because changing them while grab is in progress can lead to undesired results.
            m_ConstrainedAxisDisplacementModeOnGrab = m_ConstrainedAxisDisplacementMode;
            m_PermittedDisplacementAxesOnGrab = m_PermittedDisplacementAxes;

            // Adjust capture position according to permitted axes
            capturedPosition = AdjustPositionForPermittedAxes(capturedPosition, m_OriginalObjectPose, m_PermittedDisplacementAxesOnGrab, m_ConstrainedAxisDisplacementModeOnGrab);

            // Store adjusted transform pose
            m_OriginalObjectPose = new Pose(capturedPosition, capturedRotation);

            Vector3 localScale = grabInteractableTransform.localScale;
            TranslateSetup(m_OriginalInteractorPose, m_OriginalInteractorPose.position, m_OriginalObjectPose, localScale);

            Quaternion worldToGripRotation = offsetTargetRotation * Quaternion.Inverse(m_OriginalInteractorPose.rotation);
            Quaternion relativeCaptureRotation = worldToGripRotation * m_OriginalObjectPose.rotation;

            // Scale offset target position to match new local scale
            Vector3 scaledOffsetTargetPosition = offsetTargetPosition.Divide(localScale);

            m_OffsetPose = new Pose(scaledOffsetTargetPosition, relativeCaptureRotation);
        }

        static void ComputeNewObjectPosition(in float3 interactorPosition, in quaternion interactorRotation, in quaternion objectRotation, in float3 objectScale, bool trackRotation, in float3 offsetPosition, in float3 objectLocalGrabPoint, in float3 interactorLocalGrabPoint, out Vector3 newPosition)
        {
            // Scale up offset pose with new object scale
            float3 scaledOffsetPose = Scale(offsetPosition, objectScale);

            // Adjust computed offset with current source rotation
            float3 rotationAdjustedOffset = math.mul(interactorRotation, scaledOffsetPose);
            float3 rotationAdjustedTargetOffset = trackRotation ? rotationAdjustedOffset : scaledOffsetPose;
            float3 newTargetPosition = interactorPosition + rotationAdjustedTargetOffset;

            float3 scaledGrabToObject = Scale(objectLocalGrabPoint, objectScale);
            float3 adjustedInteractorToGrab = interactorLocalGrabPoint;

            adjustedInteractorToGrab = math.mul(interactorRotation, adjustedInteractorToGrab);
            var rotatedScaledGrabToObject = math.mul(objectRotation, scaledGrabToObject);
            
            newPosition = adjustedInteractorToGrab - rotatedScaledGrabToObject + newTargetPosition;
        }

        void UpdateTarget(XRGrabInteractable grabInteractable, ref Pose targetPose, ref Vector3 localScale)
        {
            ComputeAdjustedInteractorPose(grabInteractable, out Vector3 newHandleBar, out Vector3 adjustedInteractorPosition, out  Quaternion adjustedInteractorRotation);

            localScale = ComputeNewScale(grabInteractable, m_ScaleAtGrabStart, localScale, m_StartHandleBar, newHandleBar, grabInteractable.trackScale);

            targetPose.rotation = ComputeNewObjectRotation(adjustedInteractorRotation, grabInteractable.trackRotation);

            ComputeNewObjectPosition(adjustedInteractorPosition,  adjustedInteractorRotation, 
                targetPose.rotation, localScale, grabInteractable.trackRotation, 
                m_OffsetPose.position, m_ObjectLocalGrabPoint, m_InteractorLocalGrabPoint,
                out Vector3 targetObjectPosition);
            
            targetPose.position = AdjustPositionForPermittedAxes(targetObjectPosition, m_OriginalObjectPose, m_PermittedDisplacementAxesOnGrab, m_ConstrainedAxisDisplacementModeOnGrab);
        }
    }
}