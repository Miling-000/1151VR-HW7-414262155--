using UnityEngine;

public class coin_controller : MonoBehaviour
{
    GameObject cat;
    public int scoreValue = 1;
    public coinGenerator generator;

    public float speed = 5f;
    public float radius = 0.3f;
    public float radius2 = 0.8f;

    // ¸I¼²¤¤¤ß°¾²¾
    public Vector3 centerOffset = Vector3.zero;

    void Start()
    {
        cat = GameObject.Find("cat");
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y < 0)
        {
            Destroy(gameObject);
            return;
        }

        if (cat == null)
            return;

        Vector3 coinCenter = transform.TransformPoint(centerOffset);

        float distance = Vector3.Distance(
            coinCenter,
            cat.transform.position
        );

        if (distance < radius + radius2)
        {
            if (generator != null)
            {
                generator.AddScore(scoreValue);
            }
            Destroy(gameObject);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 coinCenter = transform.TransformPoint(centerOffset);

        Gizmos.DrawWireSphere(coinCenter, radius);
    }
}