using System.Collections.Generic;
using UnityEngine;

namespace BNG {
    public class SnapZone_Backup : SnapZone {
        HashSet<string> allowNamesSet;
        HashSet<string> excludeNamesSet;
        bool hasSnapped;
        bool hasReleased;

        protected override void UpdateHeldItemScale() {
        }

        protected override void ResetHeldItemScale() {
        }

        protected override bool MatchesNameFilters(string transformName) {
            EnsureNameSets();

            if (allowNamesSet.Count > 0) {
                bool allowed = false;
                foreach (string name in allowNamesSet) {
                    if (transformName.Contains(name)) {
                        allowed = true;
                        break;
                    }
                }
                if (!allowed) return false;
            }

            foreach (string name in excludeNamesSet) {
                if (transformName.Contains(name)) return false;
            }

            return true;
        }

        protected override void PlaySnapSound() {
            if (hasSnapped) {
                base.PlaySnapSound();
            }
            hasSnapped = true;
        }

        protected override void NotifyItemDetached(Grabbable heldItem) {
            if (hasReleased) {
                base.NotifyItemDetached(heldItem);
            }
            hasReleased = true;
        }

        void EnsureNameSets() {
            if (allowNamesSet == null) {
                allowNamesSet = OnlyAllowNames != null ? new HashSet<string>(OnlyAllowNames) : new HashSet<string>();
            }
            if (excludeNamesSet == null) {
                excludeNamesSet = ExcludeTransformNames != null ? new HashSet<string>(ExcludeTransformNames) : new HashSet<string>();
            }
        }
    }
}
