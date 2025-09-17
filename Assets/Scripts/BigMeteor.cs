using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigMeteor : Meteor
{
    private int hitCount = 0;


    protected override void Update()
    {
        base.Update();

        CheckIfMeteorIsDestroyed();
    }

    private void OnTriggerEnter2D(Collider2D whatIHit)
    {
        HandleCollision(whatIHit, false);
    }

    private void CheckIfMeteorIsDestroyed()
    {
        if (hitCount >= 5)
        {
            Destroy(this.gameObject);
        }
    }
}
