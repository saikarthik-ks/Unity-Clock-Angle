using UnityEngine;
using TMPro;

public class ClockController : MonoBehaviour
{
    [Header("Clock Hand Pivots")]
    public Transform hourHandPivot;
    public Transform minuteHandPivot;

    [Header("UI")]
    public TMP_Text AngleText;

    void Update()
    {
        // Get current system time
        float seconds = System.DateTime.Now.Second;
        float minutes = System.DateTime.Now.Minute + seconds / 60f;
        float hours = System.DateTime.Now.Hour % 12 + minutes / 60f;

        // Calculate rotation angles
        float minuteAngle = minutes * 6f;   // 360° / 60 minutes
        float hourAngle = hours * 30f;       // 360° / 12 hours

        // Rotate pivots (Z-axis rotation)
        minuteHandPivot.localRotation = Quaternion.Euler(0, 0, -minuteAngle);
        hourHandPivot.localRotation   = Quaternion.Euler(0, 0, -hourAngle);

        // Calculate angle between hour and minute hands
        float angleBetween = Mathf.Abs(hourAngle - minuteAngle);
        angleBetween = Mathf.Min(angleBetween, 360f - angleBetween);

        // Display angle on UI
        AngleText.text = "Angle Between Hands : " + angleBetween.ToString("F2") + "°";
    }
}
