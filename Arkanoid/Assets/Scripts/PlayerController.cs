using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public enum PlayerState
{
    IDLE,

    PLAYING,

    DEATH,

    EXPAND,

    SHOOTING
}

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{

    [Header("Movement Settings")]
    public float movementSpeed = 30f;
    private Rigidbody2D _rigidBody;

    private BoxCollider2D _boxCollider;

    private Ball _currentBall;
    private bool _inputEnabled = false;

    private Animator _animator;

  public float leftLimit = -200f;
    public float rightLimit = 8f;

    private bool _animationCompleted = false;
    
    public float VelocityX { get; private set; }

    private Arena _arena;

    private PlayerState _playerState;

    private PaddleColliderData _initialColliderData;

    [SerializeField] private GameObject _bulletPrefab; 

    private List<GameObject> _bulletPool = new List<GameObject>();

    /// <summary>
    /// Reference to the AudioSource component used to play sound effects.
    /// </summary>
    private AudioSource _audioSource;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider2D>();

        _initialColliderData = new PaddleColliderData(_boxCollider);

        _audioSource = GetComponent<AudioSource>();

        initRigidBody();

        _animator = GetComponent<Animator>();

        _arena = FindFirstObjectByType<Arena>();

        CreateBulletPool();

    }



    private void initRigidBody()
    {
        _rigidBody = GetComponent<Rigidbody2D>();

        // Ensure Rigidbody settings
        _rigidBody.gravityScale = 0f;
        _rigidBody.freezeRotation = true;
        _rigidBody.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        _rigidBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rigidBody.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    /// <summary>
    /// Initialises the bullet object pool by creating 10 pairs of bullets.
    /// Each pair consists of one left-side bullet and one right-side bullet.
    /// All bullets are initially inactive and stored in the pool
    /// until they are needed by the player.
    /// </summary>
    private void CreateBulletPool()
    {
        for (int i = 0; i < 10; i++)
        {
            AddBullets();
        }
    }

    private void Start()
    {
    }


    private void FixedUpdate()
    {
        if (!_inputEnabled)
            return;

        float horizontalMovement = Input.GetAxis("Horizontal");

        Vector2 movement = new Vector2(
            horizontalMovement * movementSpeed * Time.fixedDeltaTime,
            0f
        );

        Vector2 newPosition = _rigidBody.position + movement;

        // Keep the paddle inside the arena.
        float halfWidth = GetComponent<Collider2D>().bounds.extents.x;

        newPosition.x = Mathf.Clamp(
            newPosition.x,
            leftLimit + halfWidth,
            rightLimit - halfWidth
        );

        _rigidBody.MovePosition(newPosition);

        VelocityX = horizontalMovement * movementSpeed;
    }

    private void updateHorizonalMovement()
    {

            if (!_inputEnabled)
            {
                _rigidBody.velocity = new Vector2(0f, _rigidBody.velocity.y);
                return;
            }

            float horizontalMovement = Input.GetAxis("Horizontal");

            _rigidBody.velocity = new Vector2(
                horizontalMovement * movementSpeed,
                _rigidBody.velocity.y
            );
    }

    private void Update()
    {
        onSpacePressed();

    //    float currentX = transform.position.x;
    //     VelocityX = (currentX - _lastX) / Time.deltaTime;
    //     _lastX = currentX;
    }

    private void onSpacePressed()
    {
        if (!_inputEnabled) return;

        bool spacePressed = Input.GetKeyDown(KeyCode.Space);

        if (spacePressed && _playerState == PlayerState.SHOOTING)
        {
            
            FireBullets();

            return;
        }


        if (spacePressed && _currentBall != null)
        {
            if (!_currentBall.IsLaunched)
            {
                _currentBall.Launch();
            }
        }
    }

    /// <summary>
    /// Fires a pair of bullets from the player's paddle.
    /// Checks the bullet pool for inactive bullets and creates
    /// additional bullets if none are available.
    /// </summary>
    private void FireBullets()
    {


        List<GameObject> availableBullets = GetInactiveBullets();

        int numBulletsAvailable = availableBullets.Count;

        if (numBulletsAvailable == 0)
        {
            AddBullets();

            availableBullets = GetInactiveBullets();
        }

        ActivateBullets(availableBullets);
    }

    /// <summary>
    /// Retrieves all inactive bullets currently stored in the bullet pool.
    /// These bullets are available to be reused.
    /// </summary>
    /// <returns>
    /// A list containing all inactive bullet GameObjects.
    /// </returns>
    private List<GameObject> GetInactiveBullets()
    {
        return _bulletPool.FindAll(bullet => { return !bullet.activeInHierarchy;});
    }

    /// <summary>
    /// Activates the available bullets, positions them at their
    /// respective spawn locations and plays the laser firing sound.
    /// </summary>
    /// <param name="availableBullets">
    /// A list of inactive bullets that are ready to be activated.
    /// </param>
    private void ActivateBullets(List<GameObject> availableBullets)
    {
        _arena.playLaserSound();
    
        foreach (GameObject bullet in availableBullets)
            {
                Bullet bulletScript = bullet.GetComponent<Bullet>();

                Vector2 spawnPosition = GetBulletSpawnPosition(bulletScript.FireLeft);

                bulletScript.Activate(spawnPosition);
            }
    }


    public void SetBall(Ball ball)
    {
        _currentBall = ball;
    }

    public void setInput(bool input)
    {
        this._inputEnabled = input;
    }

    public void showPlayerStart()
    {
        _animator.SetTrigger("Start");
        _animator.speed = 2f;
    }

    public void showPlayerDeath()
    {
        _playerState = PlayerState.DEATH;

        _animator.SetTrigger("Destroy");
        // _animator.speed = 2f;
    }

    public void showPlayingState()
    {
    
        _animator.SetTrigger("Playing");
        _animator.speed = 0.5f;

        _playerState = PlayerState.PLAYING;
    }

    private void ActivateExpansion()
    {
        ExpandPaddleCollider();

        _arena.playExpandSound();

        _animator.SetTrigger("Expand");
        _animator.speed = 1f;
    }
    /// <summary>
    /// Activates the shooter's power-up mode.
    /// Changes the player's state to SHOOTING and triggers
    /// the shooter animation at an increased playback speed.
    /// </summary>
    public void ActivateShooter()
    {
        _playerState = PlayerState.SHOOTING;


        _animator.SetTrigger("Shooter");
        _animator.speed = 2f;
    }

    private void ExpandPaddleCollider()
    {
        _boxCollider.size = new Vector2(
            _initialColliderData.InitialSize.x * 1.5f,
            _initialColliderData.InitialSize.y
        );
    }

    private void RestorePaddleCollider()
    {
        _boxCollider.size = _initialColliderData.InitialSize;
        _boxCollider.offset = _initialColliderData.InitialOffset;
    }

    public void collectPowerUp(PowerUpType powerup)
    {
        Debug.Log($"power up {powerup}");

        _arena.PowerUpState.ResetPowerUps();

        if (powerup == PowerUpType.ExtraLife)
        {
          addExtraLife(); 
          return;  
        }

        if (powerup == PowerUpType.Catch)
        {
           setPowerUpAsCatchBall();
           return;     
        }
        
        if (powerup == PowerUpType.MultiBall)
        {
            // addMultiballs();
            return;
        }
        
        
    }

    private void addExtraLife()
    {
       _arena.GameState.AddLife();
       _arena.playExtraLifeSound();
       _arena.updateLifeIcons();
    }

    private void setPowerUpAsCatchBall()
    {
        _arena.PowerUpState.catchActive = true;
    }

    private void addMultiballs()
    {
        if (_arena.ballSpawner.getNumberOfBalls() <= 0) return;

        _arena.ballSpawner.SpawnBalls(_currentBall.transform.position, 2);
    }

private bool PlayerIsBeingDestroyed()
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        return stateInfo.IsName("Destroy");
    }

public bool AnimationStateCompleted(string stateName)
{
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        Debug.Log(stateInfo.IsName(stateName));

    if (!stateInfo.IsName(stateName))
    {
        _animationCompleted = false; // reset when state changes
        return false;
    }

    if (!_animationCompleted && stateInfo.normalizedTime >= 1f && !_animator.IsInTransition(0))
    {
        _animationCompleted = true;
        return true; // triggers only once
    }

    return false;
    }

    /// <summary>
    /// Creates a pair of bullets for the player's shooting ability.
    /// One bullet is assigned to the left firing position and
    /// the other to the right firing position.
    /// </summary>
    private void AddBullets()
    {
        AddLeftBullet();
        AddRightBullet();
    }

    /// <summary>
    /// Creates a bullet assigned to the left side of the paddle.
    /// </summary>
    private void AddLeftBullet()
    {
        AddBullet(true);

    }

    /// <summary>
    /// Creates a bullet assigned to the right side of the paddle.
    /// </summary>
    private void AddRightBullet()
    {
        AddBullet(false);
    }


    /// <summary>
    /// Instantiates a bullet, assigns its firing direction,
    /// parents it to the arena and adds it to the bullet pool.
    /// The bullet is initially deactivated until it is needed.
    /// </summary>
    /// <param name="fireLeft">
    /// True if the bullet belongs to the left firing position;
    /// false if it belongs to the right firing position.
    /// </param>
    private void AddBullet(bool fireLeft)
    {
        Vector2 spawnPosition = GetBulletSpawnPosition(fireLeft);

        GameObject bullet = Instantiate(_bulletPrefab, spawnPosition, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        bulletScript.FireLeft = fireLeft;

        bullet.transform.SetParent(_arena.transform, true);

        bullet.transform.localScale = new Vector3(1f, 1f, 1f);

        bullet.SetActive(false);

        _bulletPool.Add(bullet);
    }

    /// <summary>
    /// Calculates the spawn position of a bullet relative to the paddle.
    /// Uses the paddle's width to determine the horizontal offset
    /// and places the bullet slightly above the paddle.
    /// </summary>
    /// <param name="fireLeft">
    /// Determines whether the bullet should spawn on the left
    /// or right side of the paddle.
    /// </param>
    /// <returns>
    /// The calculated world position where the bullet should spawn.
    /// </returns>
    private Vector2 GetBulletSpawnPosition(bool fireLeft)
    {
        float paddleWidth = _boxCollider.bounds.size.x;
        float offset = paddleWidth * 0.2f * (fireLeft ? - 1 : 1);

        return _rigidBody.position + new Vector2(offset, 0.35f);
    }

    public PlayerState PlayerState
    {
        get { return _playerState; }
    }


}
