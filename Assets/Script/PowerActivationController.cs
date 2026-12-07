using UnityEngine;

public class PowerActivationController : MonoBehaviour
{
    [Header("Wheel")]
    [SerializeField] private PowerWheelController powerWheel;

    [Header("Existing power scripts")]
    [SerializeField] private Behaviour eyeLaserSystem;
    [SerializeField] private Behaviour energyBlastSystem;
    [SerializeField] private Behaviour oldEyeDirectedBlastSystem;

    [Header("Add these when their gameplay scripts exist")]
    [SerializeField] private TelekinesisPower telekinesisSystem;
    [SerializeField] private Behaviour energyBallSystem;

    private int previousSelection = -1;
    private bool previousWheelState;

    private void OnValidate()
    {
        if (telekinesisSystem == null)
            telekinesisSystem = GetComponent<TelekinesisPower>();
    }

    private void Awake()
    {
        // TelekinesisPower is on this same Power Manager object in the scene.
        if (telekinesisSystem == null)
            telekinesisSystem = GetComponent<TelekinesisPower>();
    }

    private void Update()
    {
        if (powerWheel == null)
            return;

        int selectedPower = powerWheel.SelectedPowerIndex;
        bool wheelIsOpen = powerWheel.IsWheelOpen;

        if (selectedPower == previousSelection &&
            wheelIsOpen == previousWheelState)
        {
            return;
        }

        previousSelection = selectedPower;
        previousWheelState = wheelIsOpen;

        // Pause attacks while the player is choosing in the wheel.
        bool canUsePower = !wheelIsOpen;

        SetEnabled(eyeLaserSystem, canUsePower && selectedPower == 0);
        SetEnabled(energyBlastSystem, canUsePower && selectedPower == 1);
        SetEnabled(telekinesisSystem, canUsePower && selectedPower == 2);
        SetEnabled(energyBallSystem, canUsePower && selectedPower == 3);

        // This older script aims the blast with the eyes. Use the controller version above.
        SetEnabled(oldEyeDirectedBlastSystem, false);
    }

    private void OnDisable()
    {
        SetEnabled(eyeLaserSystem, false);
        SetEnabled(energyBlastSystem, false);
        SetEnabled(oldEyeDirectedBlastSystem, false);
        SetEnabled(telekinesisSystem, false);
        SetEnabled(energyBallSystem, false);
    }

    private void SetEnabled(Behaviour powerSystem, bool shouldBeEnabled)
    {
        if (powerSystem != null)
            powerSystem.enabled = shouldBeEnabled;
    }
}
