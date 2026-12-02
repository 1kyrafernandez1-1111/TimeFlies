using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 3.2f;
    public float runSpeed = 6.4f;
    public float jumpSpeed = 10.5f;

    Rigidbody2D body;
    SpriteRenderer sprite;
    Animator animator;

    bool dead;
    bool won;
    bool jumpQueued;
    float stillTime;
    float fallAngle;
    float direction;
    bool running;
    float deadTime;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        sprite.flipX = true;
        Application.runInBackground = true;
        var input = InputSystem.settings;
        input.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        input.editorInputBehaviorInPlayMode =
            InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        if (Keyboard.current != null && !Keyboard.current.enabled)
            InputSystem.EnableDevice(Keyboard.current);
        if (GetComponent<PlayerAge>() == null)
            gameObject.AddComponent<PlayerAge>();
    }

    void Start()
    {
        body.linearVelocity = Vector2.zero;
        transform.rotation = Quaternion.identity;
    }

    void Update()
    {
        if (dead)
        {
            Fall();
            deadTime += Time.deltaTime;
            if (deadTime > 1.1f)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            if (animator != null)
            {
                animator.SetBool("Dead", true);
                animator.SetFloat("Speed", 0f);
                animator.SetBool("Running", false);
                animator.SetBool("Jumping", false);
                animator.SetBool("Idling", false);
            }
            return;
        }

        if (won)
        {
            body.linearVelocity = Vector2.zero;
            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
                animator.SetBool("Running", false);
                animator.SetBool("Jumping", false);
            }
            return;
        }

        var keyboard = Keyboard.current;
        if (keyboard != null && !keyboard.enabled)
            InputSystem.EnableDevice(keyboard);
        direction = 0f;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                direction -= 1f;
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                direction += 1f;
        }

        running = direction != 0f && keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
        if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame))
            jumpQueued = true;

        bool grounded = IsGrounded();
        if (direction == 0f && grounded)
            stillTime += Time.deltaTime;
        else
            stillTime = 0f;

        if (direction > 0f)
            sprite.flipX = true;
        else if (direction < 0f)
            sprite.flipX = false;

        if (animator == null)
            return;

        float speed = direction == 0f ? 0f : (running ? runSpeed : walkSpeed);
        animator.SetFloat("Speed", speed);
        animator.SetBool("Running", running);
        animator.SetBool("Jumping", !grounded);
        animator.SetBool("Idling", direction == 0f && grounded && stillTime > 1.2f);
        animator.SetBool("Dead", false);
    }

    void FixedUpdate()
    {
        if (dead || won)
            return;

        float speed = direction == 0f ? 0f : (running ? runSpeed : walkSpeed);
        bool grounded = IsGrounded();
        var velocity = body.linearVelocity;
        velocity.x = direction * speed;
        if (jumpQueued && grounded)
            velocity.y = jumpSpeed;
        jumpQueued = false;

        const float edge = 0.4f;
        float min = Frame16x9.LevelLeft + edge;
        float max = Frame16x9.LevelRight - edge;
        var position = body.position;
        if (position.x < min)
        {
            position.x = min;
            if (velocity.x < 0f)
                velocity.x = 0f;
            body.position = position;
        }
        else if (position.x > max)
        {
            position.x = max;
            if (velocity.x > 0f)
                velocity.x = 0f;
            body.position = position;
        }

        body.linearVelocity = velocity;
    }

    public void Finish()
    {
        if (dead || won)
            return;

        won = true;
        body.linearVelocity = Vector2.zero;
    }

    public void Die()
    {
        if (dead)
            return;

        dead = true;
        SceneManager.LoadScene("Game Over");
    }

    void Fall()
    {
        float z = Mathf.MoveTowardsAngle(transform.eulerAngles.z, fallAngle, 200f * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, z);
    }

    bool IsGrounded()
    {
        var origin = (Vector2)transform.position + Vector2.up * 0.08f;
        var hits = Physics2D.RaycastAll(origin, Vector2.down, 0.22f);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].collider != null && !hits[i].collider.isTrigger && hits[i].collider.gameObject != gameObject)
                return true;
        }

        return false;
    }
}
