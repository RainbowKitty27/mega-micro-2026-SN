using UnityEngine;
using System.Collections;
using TMPro;
public class LineTime : MonoBehaviour
{
    private double velocity;
    private int pts;
    [SerializeField] private Collider2D otherCollider;
    private Rigidbody2D rb;
    private GameObject goal;
    private GameObject pancake;
    private float time;
    private int flip;

    [SerializeField] private TMP_Text scoreText;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = FindFirstObjectByType<TMP_Text>();  
     
        flip = 1;
        time = 0;
        pts = 0;
        goal = GameObject.FindWithTag("goal");
        pancake = GameObject.FindWithTag("pancake");
        if(pancake == null)
        {
            Debug.Log("what");
        }
        pancake.GetComponent<ColorChange>().Raw();


        if (goal != null)
        {
        otherCollider = goal.GetComponent<Collider2D>();
        }  
        
        velocity=3;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
        time+=Time.deltaTime;
        Debug.Log(time);
        if (time >= 15.0f)
        {
            End();
        }
        rb.linearVelocity = new Vector2((int)velocity, 0);

        //if space clicked, checkCollide
        //if not, reset
        if(Input.GetKeyDown(KeyCode.Space)){
            CheckCollide();
        }
        if(rb.position.x >= 8)
        {
            Reset();
        }
        if (rb.IsTouching(otherCollider))
        {
            pancake.GetComponent<ColorChange>().Perfect();
            Debug.Log("Perfect");
        }
        else if (rb.position.x >= 0)
        {
            pancake.GetComponent<ColorChange>().Burnt();
            Debug.Log("Burnt");

        }
        else {
            pancake.GetComponent<ColorChange>().Raw();

        }
        
    }

    private void CheckCollide()
    {

        if (rb.IsTouching(otherCollider))
        {
            pts++;
            if(velocity < 17){
            velocity*= 1.2;
            }
            
            
        }
        if(flip == 1)
        {
            flip = 2;
        }
        else
        {
            flip = 1;
        }

            pancake.GetComponent<ColorChange>().Flip1(flip);

            Invoke("Reset",.2f);
        
    }

    private void Reset()
    {
        
        rb.position = new Vector2(-8, -4);
        
        goal.GetComponent<Randomize>().Move();
        Debug.Log("Raw");

    }
    void End()
    {
        Destroy(gameObject);
        Destroy(goal.gameObject);
        pancake.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Flipping");
        Debug.Log(pts);
        scoreText.text = "Score: "+ pts;
    }
}
