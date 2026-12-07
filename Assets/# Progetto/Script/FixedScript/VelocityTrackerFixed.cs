namespace BNG {
    public class VelocityTrackerFixed : VelocityTracker {
        protected override float DeltaTime => UnityEngine.Time.fixedDeltaTime;
    }
}
