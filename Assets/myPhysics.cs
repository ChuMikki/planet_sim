using System;
using UnityEngine;

public class myPhysics : MonoBehaviour
{
    public Boolean isStatic;
    public Vector2 Grav;
    public float Mass;

    //temp spring
    public Vector3 SpringTail;
    public float SpringRestLength;
    public float SpringConstant;

    private Vector2 vel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isStatic) return;

        Vector3 springDiff = -(gameObject.transform.position - SpringTail);
        Vector2 springForce = SpringConstant*(springDiff.magnitude - SpringRestLength)*(springDiff.normalized);

        Vector2 totalForces = Grav * Mass + springForce;

        Vector2 accel = totalForces / Mass;
        vel = vel + accel * Time.deltaTime;

        Vector2 displacemnt = vel * Time.deltaTime;
        Vector3 newPos = gameObject.transform.position + new Vector3(displacemnt.x, displacemnt.y, 0);
        gameObject.transform.position = newPos;

    }
}
