using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator ani;
    public float HitboxCooldown = 0;
    public float HitboxMax = 5f;
    public float speed = 5f;
    public float push = 5f;
    public float Health = 10f;
    [SerializeField] GameObject HitBox;
    private void OnTriggerEnter2D(Collider2D other) {
         if (other.gameObject.CompareTag("Enemy")){
            Health--;
         }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)&&HitboxCooldown <= 0){
            HitboxCooldown = HitboxMax;
            HitBox.SetActive(true);
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            rb.AddForce((mousePos - (Vector2)transform.position)*push, ForceMode2D.Impulse);
            
            
        }
        else if(HitboxCooldown <=0) {
            HitBox.SetActive(false);
            rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal")*speed,Input.GetAxis("Vertical")*speed);
        }
        HitboxCooldown-= Time.deltaTime;
        if(Input.GetAxis("Horizontal")!=0||Input.GetAxis("Vertical")!=0){
            ani.SetBool("walking", true);
        }else{
            ani.SetBool("walking", false);
        }
    }
}
