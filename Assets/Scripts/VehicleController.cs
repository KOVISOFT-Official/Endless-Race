using UnityEngine;
using UnityEngine.UI;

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



        if(Input.GetMouseButton(0))
        {
            
            if(Input.mousePosition.x < Screen.width / 2 )
            {

            if(transform.position.x > leftLimit)
            {

                transform.position += Vector3.left * sideSpeed;
                transform.rotation = Quaternion.Euler(0,-turnAngle,0);

            }

            }
            else
            {

             if(transform.position.x < rightLimit)
            {

                transform.position += Vector3.right * sideSpeed;
                transform.rotation = Quaternion.Euler(0,turnAngle,0);

            
            }

            }
        }
        if(Input.GetMouseButtonUp(0)){
            transform.rotation = Quaternion.Euler(0,0,0);

        }






















// //Ontime
//     if(Input.GetMouseButtonDown(0)) 
//     {
//         Debug.Log("Left Click");
//     }
//     if(Input.GetMouseButtonDown(1))
//     {
//         Debug.Log("Right Click");
//     }
//     if(Input.GetMouseButtonDown(2))
//     {
//         Debug.Log("Middle Click");
//     }


// //Pressing

//     if(Input.GetMouseButton(0)) 
//     {
//         Debug.Log("Left Holding");
//     }
//     if(Input.GetMouseButtonUp(0)) 
//     {
//         Debug.Log("Left Up");
//     }


//     if(Input.GetMouseButton(1))
//     {
//         Debug.Log("Right Holding");
//     }    
//     if(Input.GetMouseButtonUp(1))
//     {
//         Debug.Log("Right Up");
//     }


//     if(Input.GetMouseButton(2))
//     {
//         Debug.Log("Middle Holding");
//     }    
//     if(Input.GetMouseButtonUp(2))
//     {
//         Debug.Log("Middle Up");
//     }






    }
}
