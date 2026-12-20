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
                spriteRenderer.color=  Color.white;

    }
    public void Burnt()
    {
                spriteRenderer.color= new Color(0.643f,0.467f,0.467f,1f);
    }
    public void Perfect()
    {
                spriteRenderer.color= new Color(0.886f,0.792f,0.792f,1f);

    }
    public void flip1()
    {
        
    }
    public void flip2()
    {
        
    }
}
