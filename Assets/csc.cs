using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class csc : MonoBehaviour
{
    public float G;
    public float e;
    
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

    bool hasCollided = false;
 
    public TextMeshProUGUI tmp;

    private void Start()
    {
        mass1 = Mathf.PI * Mathf.Pow(r1, 2) * density1;
        mass2 = Mathf.PI * Mathf.Pow(r2, 2) * density2;

        body1.transform.localScale = 2 * new Vector3(r1, r1, r1);
        body2.transform.localScale = 2 * new Vector3(r2, r2, r2);

        body1.transform.position = c1;
        body2.transform.position = c2;
    }

    private void Update()
    {
        Vector3 C = c1 - c2;
        float t = Time.deltaTime;
        
        //conservation data display
        Vector3 P = mass1 * v1 + mass2 * v2;
        float E = totalE(v1, v2, C);
        tmp.text = $"E: {E}\nP: {P}";

        if(hasCollided && !((C).magnitude <= (r1 + r2)))
        {
            hasCollided = false;
        }

        if(!hasCollided && (C).magnitude <= (r1 + r2))
        {
            elasticCollision(ref c1, ref v1, mass1,ref c2, ref v2, mass2, (r1 + r2), e);
            hasCollided = true;
        }
        else {
            rk4(ref v1, ref c1, mass1, ref v2, ref c2, mass2, t, G);
        }
        
                
        //update visuals
        body1.transform.position = c1;
        body2.transform.position = c2;
    }

    float totalE(Vector3 v1, Vector3 v2, Vector3 r)
    {
        float gravPE = (G * mass1 * mass2) / r.magnitude;

        float totalKE = 0.5f * (mass1 * v1.sqrMagnitude) + (mass2 * v2.sqrMagnitude);

        float E = gravPE + totalKE;

        return E;
    }


    //could calculate sqrt only once if better written
    void rk4(ref Vector3 initV1, ref Vector3 initC1, float m1,
                  ref Vector3 initV2, ref Vector3 initC2, float m2, float dT, float G)
    {

        Vector3 r = initC1 - initC2;
        Vector3 k1x1 = initV1;
        Vector3 k2x1 = initV2;
        float rCubed = r.sqrMagnitude * r.magnitude;
        Vector3 k1v1 = -((G * m2) / rCubed) * r;
        Vector3 k2v1 =  ((G * m1) / rCubed) * r;

        r = (initC1 + k1x1*(dT/2)) - (initC2 + k2x1 * (dT / 2));
        Vector3 k1x2 = initV1 + k1v1 * (dT / 2);
        Vector3 k2x2 = initV2 + k2v1 * (dT / 2);
        rCubed = r.sqrMagnitude * r.magnitude;
        Vector3 k1v2 = -((G * m2) / rCubed) * r;
        Vector3 k2v2 = ((G * m1) / rCubed) * r;

        r = (initC1 + k1x2 * (dT / 2)) - (initC2 + k2x2 * (dT / 2));
        Vector3 k1x3 = initV1 + k1v2 * (dT / 2);
        Vector3 k2x3 = initV2 + k2v2 * (dT / 2);
        rCubed = r.sqrMagnitude * r.magnitude;
        Vector3 k1v3 = -((G * m2) / rCubed) * r;
        Vector3 k2v3 = ((G * m1) / rCubed) * r;
        
        r = (initC1 + k1x3 * (dT)) - (initC2 + k2x3 * (dT));
        Vector3 k1x4 = initV1 + k1v3 * (dT);
        Vector3 k2x4 = initV2 + k2v3 * (dT);
        rCubed = r.sqrMagnitude * r.magnitude;
        Vector3 k1v4 = -((G * m2) / rCubed) * r;
        Vector3 k2v4 = ((G * m1) / rCubed) * r;

        initC1 = initC1 + dT * ((k1x1 + 2 * k1x2 + 2 * k1x3 + k1x4) / 6);
        initV1 = initV1 + dT * ((k1v1 + 2 * k1v2 + 2 * k1v3 + k1v4) / 6);
        initC2 = initC2 + dT * ((k2x1 + 2 * k2x2 + 2 * k2x3 + k2x4) / 6);
        initV2 = initV2 + dT * ((k2v1 + 2 * k2v2 + 2 * k2v3 + k2v4) / 6);
    }

    float tiemOfCollision()
    {
        return -1;
    }

    void elasticCollision(ref Vector3 c1, ref Vector3 v1, float m1, ref Vector3 c2, ref Vector3 v2, float m2, float R, float e)
    {
        Vector3 C = c1 - c2;
        float cm = C.magnitude;
        Vector3 cn = C/cm;
        
        float M = m1 + m2;
        Vector3 V = v1 - v2;

        float I = R - cm;
        
        c1 = c1 + I * (m2 / M) * cn;
        c2 = c2 - I * (m1 / M) * cn;

        Vector3 vHat1 = v1 - e*(2 * m2 / M) * (Vector3.Dot(V, C) / cm) * cn;
        Vector3 vHat2 = v2 - e*(2 * m1 / M) * (Vector3.Dot(V, C) / cm) * -cn;

        v1 = vHat1;
        v2 = vHat2;
    }
}
