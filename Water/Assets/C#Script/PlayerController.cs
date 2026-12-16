using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [Header("移動速度")]
    public float _moveSpeed = 5f;

    [Header("ジャンプ力")]
    public float _jumpPower = 10f;
    
    private Rigidbody2D _rigidBody;

    private Vector2 _moveValue;

    [Tooltip("地面に接しているか")]
    private bool _isGround = false;

    /// <summary>
    /// 横移動のInputSystem
    /// </summary>
    /// <param name="value"></param>
    public void OnMove(InputValue value)
    {
        _moveValue = value.Get<Vector2>();
    }

    /// <summary>
    /// Spaceキーでジャンプする処理
    /// </summary>
    /// <param name="value"></param>
    public void OnJump(InputValue value)
    {
        if(value.isPressed &&  _isGround)
        {
            _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocity.x, _jumpPower);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag.Equals("Ground") == true)
        {
            _isGround = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag.Equals("Ground") == true)
        {
            _isGround = false;
        }
    }

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        if (_rigidBody == null)
        {
            Debug.LogError("Rigidbody2Dが見つかりません！", this);
        }
    }

    private void FixedUpdate()
    {
        _rigidBody.linearVelocity += new Vector2(_moveValue.x * _moveSpeed * Time.deltaTime, 0f);
    }

}
