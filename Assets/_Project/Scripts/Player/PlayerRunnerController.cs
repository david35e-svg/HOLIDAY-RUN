using UnityEngine;

namespace HolidayRun
{
    /// <summary>Places the runner in the scene and animates the temporary character.</summary>
    public sealed class PlayerRunnerController : MonoBehaviour
    {
        [SerializeField] private Transform body;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private GameObject shieldBubble;

        public RunnerMotion Motion { get; } = new RunnerMotion();
        public float Z { get; private set; }

        private float stride;

        public void ResetRunner()
        {
            Motion.Reset();
            Z = 0f;
            stride = 0f;
            Pose(false);
        }

        public void Step(float speed, float dt)
        {
            Motion.Step(dt);
            Z += speed * dt;
            stride += speed * dt * 1.5f;
        }

        public void Pose(bool shielded)
        {
            transform.position = new Vector3(Motion.X, Motion.Y, Z);
            float lean = (RunnerMotion.LaneX(Motion.Lane) - Motion.X) * -8f;
            body.localRotation = Quaternion.Euler(Motion.IsSliding ? -75f : 8f, 0f, lean);
            body.localPosition = new Vector3(0f, Motion.IsSliding ? 0.25f : 0f, 0f);

            float swing = Motion.Grounded && !Motion.IsSliding ? Mathf.Sin(stride) * 50f : 25f;
            leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            rightArm.localRotation = Quaternion.Euler(swing, 0f, 0f);
            shieldBubble.SetActive(shielded);
        }
    }
}
