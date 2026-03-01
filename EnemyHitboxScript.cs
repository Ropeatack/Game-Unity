using UnityEngine;

public class EnemyHitboxScript : MonoBehaviour
{
    public float distance = 1f;
    [SerializeField] GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position;
        Vector2 direction = player.transform.position - (Vector3)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,angle);
        transform.Translate(Vector3.right * distance);
    }
}
