using JetBrains.Annotations;
using Unity.Hierarchy;
using UnityEngine;

public class SplitShot : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Transform Player;
    private float moveSpeed;

    private float distanceToTargetToDestroyProjectile = 1f;

    private void Update()
    { Vector3 moveDirnormalized = (Player.position - transform.position).normalized;
        transform.position += moveDirnormalized * moveSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, Player.position) < distanceToTargetToDestroyProjectile)
        {
            Destroy(gameObject);
        }
      
    }


    public void InitializeSplitShot(Transform Player, float moveSpeed)
    {
        this.Player = Player;
        this.moveSpeed = moveSpeed;

    }

}
