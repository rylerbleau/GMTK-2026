using Unity.VisualScripting;
using UnityEngine;

public class UIPlanetRotate : MonoBehaviour
{
    private RectTransform rt;
    [SerializeField] private Vector2 bigSize;
    [SerializeField] private Vector2 smallSize;
    [SerializeField] float damping;
    [SerializeField] private float springStrength;
    [SerializeField] private float rotationVel;

    private float t;
    private float vel;

    private Vector2 targetSize;
    private Vector2 startingSize;



    private void Awake()
    {
        rt = GetComponent<RectTransform>();

        smallSize = Vector2.one;
        targetSize = bigSize;
        startingSize = smallSize;   
        
    }


    private void Start()
    {
    
    }

    private void OnDisable()
    {
   
    }

    public void ResetUI()
    {
        targetSize = bigSize;
        startingSize = smallSize;
        rt.sizeDelta = smallSize;
        t = 0;
        vel = 0;
        
    }
    public void GetRidOfUI()
    {
        startingSize = bigSize;
        targetSize = smallSize;
        t = 0f;
        vel = 0f;
    }

    private void LerpSize(float dt)
    {
        float target = 1f;

        float offset = target - t;
        float accel = offset * springStrength - vel * damping;

        vel += accel * dt;
        t += vel * dt;

        rt.sizeDelta = Vector2.LerpUnclamped(startingSize, targetSize, t);

    }


   
    private void FixedUpdate()
    {
        LerpSize(Time.deltaTime);
        rt.Rotate(new Vector3(0, 0, rotationVel));
    }
}
