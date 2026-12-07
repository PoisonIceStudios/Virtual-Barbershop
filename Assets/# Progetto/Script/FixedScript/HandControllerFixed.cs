using UnityEngine;

namespace BNG {
    public class HandControllerFixed : HandController {
        public override void OnGrabChange(GameObject newlyHeldObject) {
            base.OnGrabChange(newlyHeldObject);

            if (grabber == null || grabber.HeldGrabbable == null) return;

            HandPoseType poseType = grabber.HeldGrabbable.handPoseType;
            if (poseType == HandPoseType.HandPose && grabber.HeldGrabbable.SelectedHandPose == null && handPoser == null) {
                EnableHandAnimator();
            }
            else if ((poseType == HandPoseType.AutoPoseOnce || poseType == HandPoseType.AutoPoseContinuous) && autoPoser == null) {
                EnableHandAnimator();
            }
        }

        public override bool IsAnimatorGrabbable() {
            if (HandAnimator == null || grabber == null || grabber.HeldGrabbable == null) {
                return false;
            }

            HandPoseType poseType = grabber.HeldGrabbable.handPoseType;
            return poseType == HandPoseType.AnimatorID
                || (poseType == HandPoseType.HandPose && grabber.HeldGrabbable.SelectedHandPose == null && handPoser == null)
                || ((poseType == HandPoseType.AutoPoseOnce || poseType == HandPoseType.AutoPoseContinuous) && autoPoser == null);
        }

        public override void OnGrabberGrabbed(Grabbable grabbed) {
            if (grabbed != null && grabbed.handPoseType == HandPoseType.HandPose && grabbed.SelectedHandPose == null && handPoser == null) {
                EnableHandAnimator();
                return;
            }

            base.OnGrabberGrabbed(grabbed);
        }
    }
}
