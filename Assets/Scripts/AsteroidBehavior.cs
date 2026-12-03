using UnityEngine;


//i dont know how to put both hazard managers in one script without doing a check tag thing... im sorry karina... im so bad at coding
//please spare me this week 
public class AsteroidBehavior : MonoBehaviour
{
    public float speed; 
    public Vector3 variation = new Vector3(10f, 0f, 0f); 
    
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 target;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + variation;
        target = endPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, target) < 0.01f)
        { 
            target = (target == endPosition) ? startPosition : endPosition; //plz work plzzzzzzzz
        }
       // targetPosition = GameObject.FindGameObjectWithTag("EndPoint").transform;
       // transform.position = Vector3.MoveTowards(transform.position, targetPosition.position, 5 * Time.deltaTime);
    }
}
