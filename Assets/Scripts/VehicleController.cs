using UnityEngine;
using UnityEngine.UI;

public class VehicleController : MonoBehaviour
{

    public float forwardSpeed;
    public float sideSpeed;

    public float turnAngle;

    public float leftLimit;
    public float rightLimit;

    public GameObject TapToStart;
    private bool gameStarted = false;


    public GameObject OverUI;
    public GameObject WinUI;

    public SceneLoader sceneLoader;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TapToStart.SetActive(true);
        gameStarted = false;
        OverUI.SetActive(false);
        WinUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted) 
        { 
            return; 
        }

        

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

    public void StartGame() 
    { 
            AudioManager.Instance.PlaySFX("Start");

      gameStarted = true; 
      if (TapToStart != null)
        {
          Destroy(TapToStart); 
        }
 
    
    }


private void OnCollisionEnter(Collision collision) 
{ 
    if (collision.gameObject.CompareTag("Obstacle")) 
    {
         gameStarted = false; 
         sceneLoader.ZoomIn();
        AudioManager.Instance.PlaySFX("Over");
        OverUI.SetActive(true);
         Debug.Log("Game Over!"); 
    } 
         
}
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Finish"))
        {

         gameStarted = false; 
         WinUI.SetActive(true);
        
         sceneLoader.ZoomIn();
         AudioManager.Instance.PlaySFX("Win");
        
        }
    }

}
