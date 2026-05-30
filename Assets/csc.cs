using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class csc : MonoBehaviour
{
    public float G;
    
    public GameObject body1;
    public Vector3 c1;
    public Vector3 v1;
    public float r1;
    public float density1;
    float mass1;

    public GameObject body2;
    public Vector3 c2;
    public Vector3 v2;
    public float r2;
    public float density2;
    float mass2;
 
    public TextMeshProUGUI tmp;    

    private void Start()
    {
        mass1 = Mathf.PI * Mathf.Pow(r1, 2);
        mass2 = Mathf.PI * Mathf.Pow(r2, 2);

        body1.transform.localScale = 2 * new Vector3(r1, r1, r1);
        body2.transform.localScale = 2 * new Vector3(r2, r2, r2);

        body1.transform.position = c1;
        body2.transform.position = c2;
    }

    private void Update()
    {       
        Vector3 r1 = c1 - c2;
        float t = Time.deltaTime;
        
        //conservation data display
        Vector3 P = mass1 * v1 + mass2 * v2;
        float E = totalE(v1, v2, r1);
        tmp.text = $"E: {E}\nP: {P}";

        Vector3[] stateVector = rk4(v1, c1, mass1, v2, c2, mass2, t, G);

        c1 = stateVector[0];
        v1 = stateVector[1];
        c2 = stateVector[2];
        v2 = stateVector[3];
                
        //update visuals
        body1.transform.position = c1;
        body2.transform.position = c2;
    }

    float totalE(Vector3 v1, Vector3 v2, Vector3 r)
    {
        float gravPE = -(G * mass1 * mass2) / r.magnitude;

        float totalKE = 0.5f * (mass1 * v1.sqrMagnitude) + (mass2 * v2.sqrMagnitude);

        float E = gravPE + totalKE;

        return E;
    }


    //arrays to just Vector3, change return type with something cleaner,
    //could calculate sqrt only once if better written, probably put code in a for loop
    Vector3[] rk4(Vector3 initV1, Vector3 initC1, float m1,
                  Vector3 initV2, Vector3 initC2, float m2, float dT, float G)
    {
        Vector3[] k1v = new Vector3[4];
        Vector3[] k1x = new Vector3[4];
        Vector3[] k2v = new Vector3[4];
        Vector3[] k2x = new Vector3[4];

        Vector3 r0 = initC1 - initC2;
        k1x[0] = initV1;
        k2x[0] = initV2;
        k1v[0] = -((G * m2) / Vector3.Dot(r0, r0)) * r0.normalized;
        k2v[0] =  ((G * m1) / Vector3.Dot(r0, r0)) * r0.normalized;
        Vector3 r1 = (initC1 + k1x[0]*(dT/2)) - (initC2 + k2x[0] * (dT / 2));
        k1x[1] = initV1 + k1v[0] * (dT / 2);
        k2x[1] = initV2 + k2v[0] * (dT / 2);
        k1v[1] = -((G * m2) / Vector3.Dot(r1, r1)) * r1.normalized;
        k2v[1] = ((G * m1) / Vector3.Dot(r1, r1)) * r1.normalized;
        Vector3 r2 = (initC1 + k1x[1] * (dT / 2)) - (initC2 + k2x[1] * (dT / 2));
        k1x[2] = initV1 + k1v[1] * (dT / 2);
        k2x[2] = initV2 + k2v[1] * (dT / 2);
        k1v[2] = -((G * m2) / Vector3.Dot(r2, r2)) * r2.normalized;
        k2v[2] = ((G * m1) / Vector3.Dot(r2, r2)) * r2.normalized;
        Vector3 r3 = (initC1 + k1x[2] * (dT)) - (initC2 + k2x[2] * (dT));
        k1x[3] = initV1 + k1v[2] * (dT);
        k2x[3] = initV2 + k2v[2] * (dT);
        k1v[3] = -((G * m2) / Vector3.Dot(r3, r3)) * r3.normalized;
        k2v[3] = ((G * m1) / Vector3.Dot(r3, r3)) * r3.normalized;

        Vector3[] V = { initC1 + dT * ((k1x[0] + 2 * k1x[1] + 2 * k1x[2] + k1x[3]) / 6),
                        initV1 + dT * ((k1v[0] + 2 * k1v[1] + 2 * k1v[2] + k1v[3]) / 6),
                        initC2 + dT * ((k2x[0] + 2 * k2x[1] + 2 * k2x[2] + k2x[3]) / 6),
                        initV2 + dT * ((k2v[0] + 2 * k2v[1] + 2 * k2v[2] + k2v[3]) / 6)};

        return V;
    }
}
