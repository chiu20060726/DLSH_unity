using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject Floor;
    [SerializeField] private GameObject Camera;
    private Animator anim;
    private Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log(this.transform.position);
        Debug.Log(Camera.transform.position);
        anim = GetComponent<Animator>();
    }
    
    // Update is called once per frame
    public float jumpForce = 10f; // 跳躍力道

    private int hit_floor = 0;
    // 這個數值決定「放開按鍵後」速度剩多少 (0.5 代表剩一半，0 代表直接停住)
    [Range(0f, 1f)] 
    public float jumpCutMultiplier = 0.5f;

    private int c = 0;
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // 直接修改速度比 AddForce 更乾脆
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        
        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            // rb.velocity.y > 0 代表角色正在往上飛
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
        }
        
        // --- 這裡保留你的左右移動邏輯 ---
        float x = Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue();
        // 建議移動也改用 rb.velocity，但如果你想保留 Translate 也可以
        transform.Translate(x * 5f * Time.deltaTime, 0, 0);

        
        if (x > 0)
        {
            if (c == 1)
            {
                transform.localScale = new Vector3(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
                c = 0;
            }
            else
            {
                transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
                c = 0;
            }

            
        }else if (x < 0)
        {
            if (c==0)
            {
                transform.localScale = new Vector3(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
                c = 1;
            }
            else
            {
                transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
            }
            
        }
        Camera.transform.position = new Vector3(transform.position.x, transform.position.y, -10f);

        if (hit_floor == 0)
        {
            anim.SetTrigger("run");
        }
        else
        {
            anim.SetTrigger("jump");
            hit_floor = 0;
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {

        if (other.gameObject.CompareTag("Floor"))
        {
            hit_floor++;
        }
        
    }
}
