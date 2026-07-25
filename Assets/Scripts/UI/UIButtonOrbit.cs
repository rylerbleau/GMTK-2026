using UnityEngine;

public class UIButtonOrbit : MonoBehaviour
{
    [SerializeField] private RectTransform orbitCenter;
    [SerializeField] private RectTransform orbittingPosition;
    private RectTransform homingTarget;
    [SerializeField] private float rotationVel = 90f; // degrees per second
    
    [SerializeField] private float homingAccel;
    [SerializeField] private float damping;
    [SerializeField] private float radius;

    [SerializeField] private float angle;

    private Vector2 vel;
    private RectTransform startingRect;

    private RectTransform rt;


    private void Start()
    {
        homingTarget = orbittingPosition;
        rt = GetComponent<RectTransform>();
        startingRect = rt;
        
    }


    private void RestartUI()
    {
        // TODO cache starting values and reset them here
    }


    private void Kinematics(float dt)
    {

        // TODO: make the buttons dissapper like the planet, abstract the start and end to be able to change.

        Vector2 offset = homingTarget.anchoredPosition - rt.anchoredPosition;

        Vector2 accel = offset * homingAccel - vel * damping;

        vel += accel * dt;
        rt.anchoredPosition += vel * dt;
    }


    private void Orbit(float dt)
    {
        angle += rotationVel * dt;

        float radians = angle * Mathf.Deg2Rad;

        Vector2 offset = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ) * radius;

        orbittingPosition.anchoredPosition = orbitCenter.anchoredPosition + offset;
    }

    public void GetRidOfUI()
    {
        homingTarget = startingRect;

    }

    private void FixedUpdate()
    {
        Kinematics(Time.deltaTime);
        Orbit(Time.deltaTime);
    }
}
