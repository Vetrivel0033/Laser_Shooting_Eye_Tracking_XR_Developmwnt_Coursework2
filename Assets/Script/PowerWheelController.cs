using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class PowerWheelController : MonoBehaviour
{
    [SerializeField] private GameObject powerWheel;
    [SerializeField] private Button[] powerButtons = new Button[4];
    [SerializeField, Range(0.1f, 1f)] private float joystickDeadzone = 0.6f;
    [SerializeField, Range(1f, 1.5f)] private float selectedScaleMultiplier = 1.12f;

    private InputDevice leftController;
    private bool previousMenuState;
    private bool joystickReady;
    private Vector3[] originalScales;
    private Color[] originalColors;

    public int SelectedPowerIndex { get; private set; }
    public bool IsWheelOpen => powerWheel != null && powerWheel.activeSelf;

    private const float UnselectedBrightness = 0.25f;

    private const int EyeLaserIndex = 0;
    private const int EnergyBlastIndex = 1;
    private const int TelekinesisIndex = 2;
    private const int EnergyBallIndex = 3;

    private void Start()
    {
        if (powerWheel == null)
        {
            Debug.LogError("PowerWheelController needs the Power Wheel object assigned.", this);
            enabled = false;
            return;
        }

        if (powerButtons == null || powerButtons.Length != 4)
        {
            Debug.LogError("Assign all four Power Wheel buttons in the order shown in the Inspector.", this);
            enabled = false;
            return;
        }

        originalScales = new Vector3[powerButtons.Length];
        originalColors = new Color[powerButtons.Length];

        for (int i = 0; i < powerButtons.Length; i++)
        {
            Button button = powerButtons[i];
            if (button == null || button.targetGraphic == null)
            {
                Debug.LogError($"Power Wheel button {i} or its Target Graphic is missing.", this);
                enabled = false;
                return;
            }

            originalScales[i] = button.transform.localScale;
            originalColors[i] = button.targetGraphic.color;

            // Joystick selection supplies the highlight, so pointer hover does not compete with it.
            button.transition = Selectable.Transition.None;
        }

        leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        powerWheel.SetActive(false);
        SetSelectedPower(EyeLaserIndex);
    }

    private void Update()
    {
        if (!leftController.isValid)
        {
            leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            return;
        }

        if (leftController.TryGetFeatureValue(CommonUsages.menuButton, out bool menuPressed))
        {
            if (menuPressed && !previousMenuState)
            {
                bool open = !powerWheel.activeSelf;

                if (open)
                    joystickReady = false;

                powerWheel.SetActive(open);
            }

            previousMenuState = menuPressed;
        }

        if (powerWheel.activeSelf)
            UpdateJoystickSelection();
    }

    private void UpdateJoystickSelection()
    {
        if (!leftController.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 joystick))
            return;

        if (joystick.magnitude < joystickDeadzone)
        {
            joystickReady = true;
            return;
        }

        if (!joystickReady)
            return;

        joystickReady = false;

        int selectedIndex;
        if (Mathf.Abs(joystick.x) > Mathf.Abs(joystick.y))
            selectedIndex = joystick.x > 0f ? EnergyBlastIndex : TelekinesisIndex;
        else
            selectedIndex = joystick.y > 0f ? EyeLaserIndex : EnergyBallIndex;

        SetSelectedPower(selectedIndex);
    }

    private void SetSelectedPower(int selectedIndex)
    {
        SelectedPowerIndex = selectedIndex;
        for (int i = 0; i < powerButtons.Length; i++)
        {
            Button button = powerButtons[i];
            button.transform.localScale = originalScales[i];
            Color originalColor = originalColors[i];
            button.targetGraphic.color = new Color(
                originalColor.r * UnselectedBrightness,
                originalColor.g * UnselectedBrightness,
                originalColor.b * UnselectedBrightness,
                originalColor.a);
        }

        Button selectedButton = powerButtons[selectedIndex];
        selectedButton.transform.localScale = originalScales[selectedIndex] * selectedScaleMultiplier;
        selectedButton.targetGraphic.color = originalColors[selectedIndex];
    }
}
