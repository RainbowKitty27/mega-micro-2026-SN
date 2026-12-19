using UnityEngine;
public class LineTime : MonoBehaviour
{
    private double velocity;
    private int pts;
    [SerializeField] private Collider2D otherCollider;
    private Rigidbody2D rb;
    public Pancakestatus pancake;
    private GameObject goal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        pancake = Pancakestatus.Raw;
        pts = 0;
        goal = GameObject.FindWithTag("goal");
        if (goal != null)
        {
        otherCollider = goal.GetComponent<Collider2D>();
        }  
        
        velocity=1;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2((int)velocity, 0);

        //if space clicked, checkCollide
        //if not, reset
        if(Input.GetKeyDown(KeyCode.Space)){
            CheckCollide();
        }
        if(rb.position.x >= 8)
        {
            pancake = Pancakestatus.Crisp;
            Reset();
        }
        if (rb.IsTouching(otherCollider))
        {
            pancake = Pancakestatus.Perfect;
        }
        else if (rb.position.x >= 0)
        {
            pancake = Pancakestatus.Burnt;

        }
        
    }

    void CheckCollide()
    {
        if (rb.IsTouching(otherCollider))
        {
            pts++;
            if(velocity < 17){
            velocity*= 1.2;
            }
            else
            {
                velocity /= 2;
            }
            Reset();
            //Debug.Log("yuh");
        }
        else
        {
            Reset();
        }
    }

    void Reset()
    {
        rb.position = new Vector2(-8, -4);
        goal.GetComponent<Randomize>().Move();
        pancake = Pancakestatus.Raw;

    }
}
