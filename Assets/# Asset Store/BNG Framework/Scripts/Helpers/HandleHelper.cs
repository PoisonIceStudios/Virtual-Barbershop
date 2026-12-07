using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BNG {

    /// <summary>
    /// This component is used to pull grab items toward it, and then reset it's position when not being grabbed
    /// </summary>
    public class HandleHelper : MonoBehaviour {

        public Rigidbody ParentRigid;

        /// <summary>
        /// The Transform that is following us
        /// </summary>
        public Transform HandleTransform;

        protected Grabbable thisGrab;
        protected Rigidbody rb;
        protected bool didRelease = false;
        protected Collider col;

        void Start() {
            thisGrab = GetComponent<Grabbable>();
            thisGrab.CanBeSnappedToSnapZone = false;
            rb = GetComponent<Rigidbody>();
            col = GetComponent<Collider>();

            // Handle and parent shouldn't collide with each other
            if(col != null && ParentRigid != null && ParentRigid.GetComponent<Collider>() != null) {
                Physics.IgnoreCollision(ParentRigid.GetComponent<Collider>(), col, true);
            }
        }

        protected Vector3 lastAngularVelocity;

        void FixedUpdate() {

            if(!thisGrab.BeingHeld) {
                if(!didRelease && UpdateReleaseState()) {
                    col.enabled = true;
                    StartCoroutine(doRelease());
                    didRelease = true;
                }
            }
            else {
                UpdateGrabbedState();
            }
        }

        protected virtual bool UpdateReleaseState() {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            if(!rb.isKinematic) {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (ParentRigid && !ParentRigid.isKinematic) {
                ParentRigid.angularVelocity = lastAngularVelocity * 20;
            }

            return true;
        }

        protected virtual void UpdateGrabbedState() {
            didRelease = false;

            if (thisGrab.BreakDistance > 0 && Vector3.Distance(transform.position, HandleTransform.position) > thisGrab.BreakDistance) {
                thisGrab.DropItem(false, false);
            }

            lastAngularVelocity = rb.angularVelocity * -1;
        }

        private void OnCollisionEnter(Collision collision) {
            // Handle Helper Ignores All Collisions
            Physics.IgnoreCollision(col, collision.collider, true);
        }

        IEnumerator doRelease() {

            //for(int x = 0; x < 120; x++) {
            //    ParentRigid.angularVelocity = new Vector3(10, 1000f, 50);
            //    yield return new WaitForFixedUpdate();
            //}

            yield return new WaitForSeconds(1f);

            col.enabled = true;
        }
    }
}

