
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the behaviour of a bullet in the Arkanoid game.
/// Handles bullet movement, collision detection and activation
/// when reusing bullets from the object pool.
/// </summary>
public class Bullet : MonoBehaviour
{
    /// <summary>
    /// The movement speed of the bullet.
    /// </summary>
    private float _speed = 10f;

    /// <summary>
    /// Reference to the Rigidbody2D component used to move the bullet.
    /// </summary>
    private Rigidbody2D _rigidBody;

    /// <summary>
    /// Indicates whether this bullet belongs to the left or right
    /// firing position of the paddle.
    /// </summary>
    private bool _fireLeft;

    /// <summary>
    /// Gets the Rigidbody2D component attached to the bullet
    /// when the object is initialised.
    /// </summary>
    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Handles trigger collisions with other game objects.
    /// The bullet ignores certain objects and deactivates itself
    /// when it hits an object that should stop it.
    /// </summary>
    /// <param name="collision">
    /// The collider of the object that the bullet has entered.
    /// </param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore collisions with objects that should not stop the bullet.
        if (collision.CompareTag("Paddle"))
            return;

        if (collision.CompareTag("Bullet"))
            return;

        if (collision.CompareTag("Ball"))
            return;

        if (collision.CompareTag("PowerUp"))
            return;

        // Return the bullet to the object pool.
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Called at a fixed time interval by Unity's physics system.
    /// Updates the bullet's position.
    /// </summary>
    private void FixedUpdate()
    {
        UpdateBulletPosition();
    }

    /// <summary>
    /// Moves the bullet vertically upwards using its Rigidbody2D.
    /// Inactive bullets are not moved.
    /// </summary>
    private void UpdateBulletPosition()
    {
        if (!gameObject.activeInHierarchy)
            return;

        _rigidBody.MovePosition(
            _rigidBody.position + Vector2.up * _speed * Time.fixedDeltaTime
        );
    }

    /// <summary>
    /// Activates a bullet from the object pool and places it
    /// at the specified spawn position.
    /// Resets its velocity before it starts moving again.
    /// </summary>
    /// <param name="position">The world position where the bullet should spawn.</param>
    public void Activate(Vector2 position)
    {
        gameObject.SetActive(true);
        _rigidBody.position = position;
        _rigidBody.velocity = Vector2.zero;
    }

    /// <summary>
    /// Gets or sets whether the bullet is assigned to the left
    /// or right firing position.
    /// </summary>
    public bool FireLeft
    {
        get
        {
            return _fireLeft;
        }
        set
        {
            _fireLeft = value;
        }
    }
}
