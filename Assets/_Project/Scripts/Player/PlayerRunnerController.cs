using UnityEngine;

namespace HolidayRun
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerRunnerController : MonoBehaviour
    {
        [Header("Forward movement")]
        [SerializeField, Min(0f)] private float forwardSpeed = 8f;
        [SerializeField, Min(0f)] private float laneChangeSpeed = 12f;
        [SerializeField, Min(0.1f)] private float laneWidth = 2.5f;

        [Header("Jump and slide")]
        [SerializeField, Min(0f)] private float jumpHeight = 2.2f;
        [SerializeField, Min(0.1f)] private float gravity = 22f;
        [SerializeField, Min(0.1f)] private float slideDuration = 0.75f;
        [SerializeField, Min(0.1f)] private float slideHeight = 1f;

        [Header("Input")]
        [SerializeField, Min(10f)] private float swipeThreshold = 50f;

        private CharacterController controller;
        private int lane = 1;
        private float verticalVelocity;
        private float slideTimer;
        private float originalHeight;
        private Vector3 originalCenter;
        private Vector2 touchStart;
        private bool trackingTouch;

        public int CurrentLane => lane;
        public bool IsSliding => slideTimer > 0f;

        public void SetForwardSpeed(float speed) => forwardSpeed = Mathf.Max(0f, speed);

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            originalHeight = controller.height;
            originalCenter = controller.center;
        }

        private void Update()
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.State != GameState.Playing)
                return;

            ReadInput();
            UpdateSlide();
            MoveRunner();
        }

        public void MoveLeft() => lane = Mathf.Max(0, lane - 1);
        public void MoveRight() => lane = Mathf.Min(2, lane + 1);

        public void Jump()
        {
            if (!controller.isGrounded || IsSliding) return;
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        public void Slide()
        {
            if (!controller.isGrounded || IsSliding) return;
            slideTimer = slideDuration;
            controller.height = slideHeight;
            controller.center = new Vector3(originalCenter.x, slideHeight * 0.5f, originalCenter.z);
        }

        private void ReadInput()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) MoveLeft();
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) MoveRight();
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) Jump();
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) Slide();

            if (Input.touchCount == 0) return;

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                touchStart = touch.position;
                trackingTouch = true;
            }
            else if (trackingTouch && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                Vector2 delta = touch.position - touchStart;
                trackingTouch = false;
                if (delta.magnitude < swipeThreshold) return;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    if (delta.x < 0f) MoveLeft(); else MoveRight();
                }
                else
                {
                    if (delta.y < 0f) Slide(); else Jump();
                }
            }
        }

        private void UpdateSlide()
        {
            if (slideTimer <= 0f) return;
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
            {
                controller.height = originalHeight;
                controller.center = originalCenter;
            }
        }

        private void MoveRunner()
        {
            float targetX = (lane - 1) * laneWidth;
            float x = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;

            Vector3 motion = new Vector3(x - transform.position.x, verticalVelocity * Time.deltaTime,
                forwardSpeed * Time.deltaTime);
            controller.Move(motion);
        }

        private void OnDisable()
        {
            if (controller == null) return;
            controller.height = originalHeight;
            controller.center = originalCenter;
            slideTimer = 0f;
        }
    }
}
