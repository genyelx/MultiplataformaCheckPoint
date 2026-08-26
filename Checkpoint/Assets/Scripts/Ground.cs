using System;
using UnityEngine;

public class Ground : MonoBehaviour
{
    public Vector3 dir;
    public float timeToReset;
    public float speed;
    public Action onHitTarget;

    void Update()
    {
        transform.Translate(dir * Time.deltaTime * speed);
    }

    private void OnColliderEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("DestroyGround"))
        {
            Destroy(gameObject);
            onHitTarget?.Invoke();
        }
    }
}
