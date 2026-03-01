using UnityEngine;

public class CameraScript : MonoBehaviour
{
    private Vector3 targetPoint = Vector3.zero;
    public GameObject player;
    public float moveSpeed;
    public float verticalOffset = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPoint = new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update(){

    }
    
    
    void LateUpdate()
    {
        targetPoint.x = player.transform.position.x;
        targetPoint.y = player.transform.position.y+verticalOffset;

        if (targetPoint.y<-5)
        {
            targetPoint.y=-5;
        }
        transform.position = Vector3.Lerp(transform.position, targetPoint, moveSpeed*Time.deltaTime);
    }

}
