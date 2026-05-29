using UnityEditor.SpeedTree.Importer;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UIElements;

public class phySphereScript : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    private csc csc_script;

    public float Radius;
    public float density;
    public float Mass;
    public float restitution;

    public Vector3 velocity;

    public GameObject partner;
    private float partner_radius;
    private float partner_mass;

    private bool hasCollided = false;

    private float refTimeStep = 0.01f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        csc_script = GameObject.FindGameObjectWithTag("Logic").GetComponent<csc>();
        gameObject.transform.localScale = new Vector3(1,1,1) * Radius * 2;
        spriteRenderer.color = densityToColor(density, csc_script.MAX_DENSITY);

        Mass = Mathf.PI * Mathf.Pow(Radius, 2) * density;

        partner_radius = partner.GetComponent<phySphereScript>().Radius;
        float partner_density = partner.GetComponent<phySphereScript>().density;
        partner_mass = Mathf.PI * Mathf.Pow(partner_radius, 2) * partner_density;
    }

    // Update is called once per frame
    void Update()
    {
        float G = csc_script.G;
        Vector3 r = partner.transform.position - gameObject.transform.position;
         
        Vector3 gravForce = (G * ((Mass * partner_mass) / Mathf.Pow(r.magnitude, 2))) * r.normalized;
        Vector3 accel = gravForce / Mass;

        float toc = timeOfCollision(-r);


        if (hasCollided && toc == -1)
        {
            hasCollided = false;
        }

        if (!hasCollided && toc != -1)
        {
            Vector3 partnerVel = partner.GetComponent<phySphereScript>().velocity;

            gameObject.transform.position = gameObject.transform.position + toc * velocity;
            partner.transform.position = partner.transform.position + toc * partnerVel;

            Vector3 dv1 = (2 * partner_mass / (Mass + partner_mass)) * (Vector3.Dot(velocity - partnerVel, r) / Vector3.Dot(r, r)) * r;
            Vector3 dv2 = (2 * Mass / (Mass + partner_mass)) * (Vector3.Dot(partnerVel - velocity, -r) / Vector3.Dot(r, r)) * -r;

            velocity = velocity - dv1;
            partner.GetComponent<phySphereScript>().velocity = partnerVel-dv2;

            hasCollided = true;
            partner.GetComponentInParent<phySphereScript>().hasCollided = true;

            Vector3 newPos = gameObject.transform.position + velocity * Time.deltaTime;
            gameObject.transform.position = newPos;
        }
        else
        {
            Vector3 newPos = gameObject.transform.position + velocity * Time.deltaTime + 0.5f*accel*Mathf.Pow(Time.deltaTime, 2);
            gameObject.transform.position = newPos;
            velocity = velocity + accel * Time.deltaTime;
        }

        refTimeStep = Time.deltaTime * 2;
    }

    Color densityToColor(float density, float maxDensity)
    {
        float u = density/maxDensity;
        float offSet = (2.0f / 3.0f);
        float h = offSet*(1-u);
        return Color.HSVToRGB(h, 1, 1);
    }

    float timeOfCollision(Vector3 C)
    {
        float R = Radius + partner_radius;
        Vector3 V = velocity - partner.GetComponent<phySphereScript>().velocity;

        float a = Vector3.Dot(V, V);
        float b = 2 * Vector3.Dot(V, C);
        float c = Vector3.Dot(C, C) - Mathf.Pow(R, 2);

        float d = Mathf.Pow(b, 2) - (4 * a * c);

        if (d < 0)
        {
            return -1.0f;
        }
        else
        {
            float t = (-b - Mathf.Sqrt(d)) / (2 * a);
            if (t < refTimeStep)
            {
                return t;
            }
            else
            {
                return -1;
            }
        }
    }
}
