using System.Collections;
using UnityEngine;

public class MysteryBlock : MonoBehaviour
{
    private Vector3 startPos;
    public Transform tapCheck;
    public float tapCheckRadius = 0.2f;
    public LayerMask playerLayer;
    public bool isTapped;
    private float bounceHeight = 0.25f; 
    private float bounceTime = 0.4f; 
    private bool isBouncing;
    public Transform item;
    private bool used;
    private UIStats ui;

    void Start()
    {
        ui = FindObjectOfType<UIStats>();
        startPos = transform.position;
        item.gameObject.SetActive(false); 

    }

    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        if (used) return; // If the block has already been used, skip the check
        isTapped = Physics2D.OverlapCircle(tapCheck.position, tapCheckRadius, playerLayer);

        if(isTapped)
        {
            blockTapped();
        }
    }
    /**
     * Handles the logic for when the armor block is tapped by the player. It checks if the block 
     * is already used to prevent multiple taps, marks the block as used, and then calls Release Mushroom,
     */
    private void blockTapped()
    {
      
        if (isBouncing) return; 
        used = true; // Marks the block as used to prevent further taps
        isBouncing = true;
        transform.position = startPos + Vector3.up * bounceHeight; 
        Invoke(nameof(ResetPosition), bounceTime);
       if (item.CompareTag("Armor"))
        {
            StartCoroutine(ReleaseMushroom());
        }
       
    }
    private void ResetPosition()
    {
        transform.position = startPos; 
        isBouncing = false; 


    }

    /**
     * Coroutine that handles the release of the armor item from the armor block. It first 
     * activates the item, then moves it upwards over a short duration, and finally applies a horizontal 
     * velocity to make it move across the screen.
     */
    private IEnumerator ReleaseMushroom()
    {
        Debug.Log("Mushroom block hit");
        
        item.gameObject.SetActive(true);

        Vector3 start = item.position;
        Vector3 end = start + Vector3.up *1f;

        float elapsed = 0f;
        float duration = 0.4f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            item.position = Vector3.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);
        Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Debug.Log("Mushroom moving");
            rb.linearVelocity = new Vector2(7f,0);
            


        }

    }
}

