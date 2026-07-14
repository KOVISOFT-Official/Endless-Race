using UnityEngine;

public class VehicleController : MonoBehaviour
{

    public float forwardSpeed;
    public float sideSpeed;

    public float turnAngle;

    public float leftLimit;
    public float rightLimit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.forward * forwardSpeed;

        if(Input.GetKey(KeyCode.LeftArrow)){

            if(transform.position.x > leftLimit)
            {

                transform.position += Vector3.left * sideSpeed;
                transform.rotation = Quaternion.Euler(0,-turnAngle,0);

            }
        }
        else if(Input.GetKey(KeyCode.RightArrow)){

            if(transform.position.x < rightLimit){

                transform.position += Vector3.right * sideSpeed;
                transform.rotation = Quaternion.Euler(0,turnAngle,0);

            }
        }
        else
        {
            
            transform.rotation = Quaternion.Euler(0,0,0);
        }
    }
}
