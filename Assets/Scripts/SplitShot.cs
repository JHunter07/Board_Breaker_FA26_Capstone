using JetBrains.Annotations;
using Unity.Hierarchy;
using UnityEngine;

public class SplitShot : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Transform boss;
    private float moveSpeed = 1;

    private float distanceToTargetToDestroyProjectile = 1f;

    private void Update()
    { Vector3 moveDirnormalized = (PlayerScript.Player.transform.position - transform.position).normalized;
        transform.position += moveDirnormalized * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, transform.position) < distanceToTargetToDestroyProjectile)
        {
            Destroy(gameObject);
        }
      
    }


   /* public void InitializeSplitShot(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;

    }*/

}
