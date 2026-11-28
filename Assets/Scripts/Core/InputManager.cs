using UnityEngine;

namespace AKSpeedRacing
{
    /// <summary>
    /// Steering input from touch buttons, keyboard (editor testing) and
    /// optional accelerometer tilt. The Race HUD calls SetSteerButton for
    /// pointer-down/up on the on-screen steer buttons.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        /// <summary>-1 = full left, 0 = straight, +1 = full right.</summary>
        public float SteerInput { get; private set; }

        public bool NitroButtonHeld { get; private set; }
        public bool BrakeHeld { get; private set; }

        private float touchSteer;
        private bool touchSteerActive;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            float keyboard = 0f;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) keyboard -= 1f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) keyboard += 1f;

            if (touchSteerActive)
            {
                SteerInput = touchSteer;
            }
            else if (Mathf.Abs(keyboard) > 0.01f)
            {
                SteerInput = keyboard;
            }
            else if (SaveManager.Instance != null && SaveManager.Instance.Data.tiltSteeringEnabled)
            {
                SteerInput = Mathf.Clamp(Input.acceleration.x * 2f, -1f, 1f);
            }
            else
            {
                SteerInput = 0f;
            }

            SteerInput *= SaveManager.Instance != null ? SaveManager.Instance.Data.steeringSensitivity : 1f;
            SteerInput = Mathf.Clamp(SteerInput, -1f, 1f);

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift))
            {
                NitroButtonHeld = true;
            }
            if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.LeftShift))
            {
                NitroButtonHeld = false;
            }
            BrakeHeld = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
        }

        /// <summary>Called by the HUD steer buttons on pointer down/up.</summary>
        public void SetSteerButton(float direction, bool pressed)
        {
            if (pressed)
            {
                touchSteer = Mathf.Clamp(direction, -1f, 1f);
                touchSteerActive = true;
            }
            else
            {
                touchSteerActive = false;
                touchSteer = 0f;
            }
        }

        public void SetNitroButton(bool held)
        {
            NitroButtonHeld = held;
        }

        public void SetBrakeButton(bool held)
        {
            BrakeHeld = held;
        }

        public void ResetInput()
        {
            SteerInput = 0f;
            touchSteer = 0f;
            touchSteerActive = false;
            NitroButtonHeld = false;
            BrakeHeld = false;
        }
    }
}
