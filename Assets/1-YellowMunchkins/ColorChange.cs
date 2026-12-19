using UnityEngine;

public class ColorChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SpriteRenderer spriteRenderer;
    public Pancakestatus pancake;

    void Start()
    {
        pancake = pancake;
      spriteRenderer = GetComponent<SpriteRenderer>();  
    }

    // Update is called once per frame
    void Update()
    {
        switch (pancake)
        {
            case Pancakestatus.Raw : spriteRenderer.color = Color.blue;
            break;
            case Pancakestatus.Burnt : spriteRenderer.color = Color.green;
            break;
        }
    }
}
