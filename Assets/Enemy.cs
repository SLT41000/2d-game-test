using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Vector2 origin;
    private float patrolRange;
    private float patrolTime;
    private SpriteRenderer art;
    public event System.Action Defeated;

    private void Awake() => art = GetComponent<SpriteRenderer>();

    public void SetPatrol(float range)
    {
        origin = transform.position;
        patrolRange = range;
    }

    public void ResetPatrol()
    {
        patrolTime = 0;
        transform.position = origin;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (patrolRange <= 0) return;
        patrolTime += Time.deltaTime;
        float phase = patrolTime * 1.5f / patrolRange;
        transform.position = origin + new Vector2(Mathf.Sin(phase) * patrolRange, Mathf.Sin(patrolTime * 4) * .08f);
        art.flipX = Mathf.Cos(phase) < 0;
    }

    public void TakeDamage()
    {
        gameObject.SetActive(false);
        Defeated?.Invoke();
    }
}
