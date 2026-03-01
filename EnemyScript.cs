
using UnityEngine;

public class EnemyScript : MonoBehaviour

{
    public float HitboxCooldown = 0;
    public float HitboxMax = 5f;
    [SerializeField] Rigidbody2D rb;
    public Transform target;
    public float speed; // Adjust speed in the Inspector
    public float time = 1f;
    public float Health = 5f;
    [SerializeField] GameObject HitBox;
    [SerializeField] GameObject player;
    private void OnTriggerEnter2D(Collider2D other) {
         if (other.gameObject.CompareTag("Player")){
            Health--;
            Invoke("SpawnObject",1.0f); 
            if (Health <= 0){
                Destroy(gameObject);
            }
         }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("SpawnObject", 2.0f); 
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            target = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player GameObject not found! Make sure it has the 'Player' tag.");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            // Move the current object's position towards the target's position
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            //transform.Translate (Vector2.right * speed);
        }
        if (HitboxCooldown <= 0){
            HitboxCooldown = HitboxMax;
            HitBox.SetActive(true);
            
            
        }
        else if(HitboxCooldown <=0) {
            HitBox.SetActive(false);
        }
        HitboxCooldown-= Time.deltaTime;
        
    }


    void SpawnObject()
    {
        // Code here will execute after the delay
        Debug.Log("Object spawned!"); 
    }
}


