using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meteor : MonoBehaviour
{
    private const string PLAYER_TAG = "Player";
    private const string LASER_TAG = "Laser";

    protected virtual void Update()
    {
        MoveDown();
    }

    private void OnTriggerEnter2D(Collider2D whatIHit)
    {
        HandleCollision(whatIHit, true);
    }

    private void MoveDown()
    {
        transform.Translate(Vector3.down * Time.deltaTime * 2f);

        if (transform.position.y < -11f)
        {
            Destroy(this.gameObject);
        }
    }

    protected void HandleCollision(Collider2D whatIHit, bool destroySelfOnCollision)
    {
        if (whatIHit.tag == PLAYER_TAG)
        {
            GameManager.Instance.gameOver = true;
            OnObjectCollidedWith(whatIHit, destroySelfOnCollision);
        }
        else if (whatIHit.tag == LASER_TAG)
        {
            GameManager.Instance.meteorCount++;
            OnObjectCollidedWith(whatIHit, destroySelfOnCollision);
        }
    }

    private void OnObjectCollidedWith(Collider2D whatIHit, bool destroySelfOnCollision)
    {
        Destroy(whatIHit.gameObject);
        if (destroySelfOnCollision)
        {
            Destroy(this.gameObject);
        }
    }
}
