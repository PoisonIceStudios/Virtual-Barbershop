using UnityEngine;

namespace BNG {
    public class HandleHelperFixed : HandleHelper {
        public float ReturnVelocity = 10f;
        public float ReturnMinDistance = 0.1f;

        protected override bool UpdateReleaseState() {
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            if (ParentRigid && !ParentRigid.isKinematic) {
                ParentRigid.angularVelocity = lastAngularVelocity * 20;
            }

            if (transform.localPosition == Vector3.zero) {
                return true;
            }

            float distance = Vector3.Distance(transform.localPosition, Vector3.zero);
            transform.localPosition = distance >= ReturnMinDistance
                ? Vector3.Lerp(transform.localPosition, Vector3.zero, Time.fixedDeltaTime * ReturnVelocity)
                : Vector3.zero;

            return transform.localPosition == Vector3.zero;
        }

        protected override void UpdateGrabbedState() {
            base.UpdateGrabbedState();
            col.enabled = false;
        }
    }
}
