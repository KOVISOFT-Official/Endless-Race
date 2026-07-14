using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform vehicle;
    public float offSet;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, vehicle.position.z + offSet);
    }
}
