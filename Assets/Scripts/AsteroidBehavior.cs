using UnityEngine;

// I'm not sure how I would do this code without using update. I want to use custom functions but I'm not sure if I can only do a coroutine with that. 

public class AsteroidBehavior : MonoBehaviour
{
    public float speed; 
    public Vector3 variation = new Vector3(10f, 0f, 0f); 
    public float distance = -20f;
    
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 target;
    private Vector3 targetB;
    
    // trying to differentiate between hazard types
    public enum HazardType { A, B}  
    public HazardType hazardType;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + variation;
        target = endPosition;
        targetB = transform.position + Vector3.left * distance; //IT WORKS IT WORKS!!
    }
    
    void Update()
    {
        if (hazardType == HazardType.A)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, target) < 0.01f)
            {
                target = (target == endPosition) ? startPosition : endPosition; //plz work plzzzzzzzz
            }
        }
        else if (hazardType == HazardType.B) //IT WORKS!
        {
            transform.position = Vector3.MoveTowards(transform.position, targetB, speed * Time.deltaTime);
            if (transform.position.x >= 10f)
            {
                transform.position = new Vector3(-10f, transform.position.y, transform.position.z);
            }
        }

    }
}
