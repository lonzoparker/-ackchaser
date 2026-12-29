
using UnityEngine;
using TMPro;

public class Speedometer : MonoBehaviour
{
    public Rigidbody carBody;
    public TMP_Text speedText;

    void Update()
    {
        if (carBody == null || speedText == null)
            return;

        int speed = Mathf.RoundToInt(
            carBody.velocity.magnitude * 3.6f
        );

        speedText.text = speed.ToString("000") + " KM/H";
    }
}
