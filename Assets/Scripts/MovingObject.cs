using UnityEngine;

public class MovingObject : MonoBehaviour
{

    private Rigidbody2D rb;
    public float speed = 2f;
    public Transform[] points;
    private int i;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();


    }
    /**
     * Moves the object between the points in the array. When it reaches a point, it 
     * moves to the next one. When it reaches the end of the array, it starts again from 
     * the beginning.
     */
    void Update()
    {
        if (Vector2.Distance(transform.position, points[i].position) < 0.25f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
        spriteRenderer.flipX = (transform.position.x - points[i].position.x) < 0;

    }
}
