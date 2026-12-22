using UnityEngine;
//using UnityEngine.Color;

public class ColorChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        
        spriteRenderer = GetComponent<SpriteRenderer>();  
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void Raw()
    {
                spriteRenderer.sprite= Resources.Load<Sprite>("Raw");

    }
    public void Burnt()
    {
               spriteRenderer.sprite= Resources.Load<Sprite>("Burning");

    }
    public void Perfect()
    {
                spriteRenderer.sprite= Resources.Load<Sprite>("pancake");

    }
    public void flip1()
    {
        
        
    }
    public void flip2()
    {
        
    }
}
