using UnityEngine;

public class EndLevelUI : MonoBehaviour
{
    private float t;
    private float vel;

    private Vector2 targetSize;
    private Vector2 startingSize;

    private RectTransform rt;
    private Vector2 smallSize;
    [SerializeField] private Vector2 bigSize;
    [SerializeField] float damping;
    [SerializeField] private float springStrength;



    private void Awake()
    {
        rt = GetComponent<RectTransform>();

        smallSize = Vector2.one;
        targetSize = bigSize;
        startingSize = smallSize;

        rt.sizeDelta = startingSize;

    }

    public void StartGrow()
    {
        startingSize = smallSize;
        targetSize = bigSize;
        t = 0;
    }

    public void StartShrink()
    {
        startingSize = bigSize;
        targetSize = smallSize;
        t = 0;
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
       
    }
}
