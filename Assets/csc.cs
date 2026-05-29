using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class csc : MonoBehaviour
{
    public float MAX_DENSITY;
    public float G;
    public GameObject body1;
    public GameObject body2;
    public TextMeshProUGUI tmp;

    private void Update()
    {
        Vector3 r = body1.transform.position - body2.transform.position;
        float mass1 = body1.GetComponent<phySphereScript>().Mass;
        float mass2 = body2.GetComponent<phySphereScript>().Mass;

        float gravPE = -(G * mass1 * mass2) / r.magnitude;

        Vector3 v1 = body1.GetComponent<phySphereScript>().velocity;
        Vector3 v2 = body2.GetComponent<phySphereScript>().velocity;

        float totalKE = 0.5f * (mass1 * Mathf.Pow(v1.magnitude, 2) + mass2 * Mathf.Pow(v2.magnitude, 2));

        float E = gravPE + totalKE;

        Vector3 P = mass1 * v1 + mass2 * v2;

        tmp.text = $"E: {E}\nP: {P}";
    }
}
