using UnityEngine;

namespace HolidayRun
{
    public sealed class Spinner : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 180f;
        private void Update() => transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
    }
}
