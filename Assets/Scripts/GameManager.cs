using UnityEngine;

public class GameManager : MonoBehaviour
{

    public GameObject[] hazardObj;
    public int[] spawns;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < hazardObj.Length; i++)
        {
            for (int j =  0; j < spawns[i]; j++) //now I can choose how many spawn of each hazard I THINK LOL
            {
                Vector3 newPosition = new Vector3(newPosition.x = Random.Range(10, -10), newPosition.y = Random.Range(-5, 5),
                0f); 
                GameObject newObj = Instantiate((hazardObj[i]), newPosition, Quaternion.identity);
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
