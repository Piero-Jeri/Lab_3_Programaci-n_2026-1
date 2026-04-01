using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    public BaseStats stats;

    private void Awake()
    {
        stats = new BaseStats(60, 1, 4, 1, 10);
    }
    void Start()
    {
        
    }

    void Update()
    {

    }

    public void TakeDamage(Player player)
    {
        //player.weaponData;
        if(stats.Health <= 0)
        {
            Debug.Log("Dejalo, ya está muerto! :'c");
            Die();
            return;
        }

        //stats.Health -= player.weaponData.Damage;

        stats.RecieveDamage(player.weaponData.Damage);
    }

    void Die()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Debug.Log("Enemigo destruido");
    }
}
