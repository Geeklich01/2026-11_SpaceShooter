using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Vector3 direction;
    [SerializeField] private float imageHeight;
    private Vector3 startingPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Remaining: how long until a new cycle.
        float remaining = (speed * Time.time) % imageHeight;

        // Current position refreshes from initial position by addiing 'remaining' in the given direction.
        transform.position = startingPosition + remaining * direction;
    }
}
