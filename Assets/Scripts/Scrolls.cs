using UnityEngine;

public class Scrolls : MonoBehaviour
{
    [SerializeField] private float scrollSpeed;

    void Start()
    {
        
    }

    void Update()
    {
        transform.Translate(Vector2.left * Time.deltaTime * scrollSpeed);
    }
}
