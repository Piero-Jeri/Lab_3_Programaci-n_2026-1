using UnityEngine;

public class Player : MonoBehaviour
{
    public BaseStats stats;
    public WeaponData weaponData;


    private void Awake()
    {
        stats = new BaseStats(20, 2, 5, 1, 20);//->A
        weaponData = new WeaponData(10, 5f);
        print(stats.Power);

        // stats.Power = 1;

    }
    void Start()
    {
        InvokeRepeating("AutoAttackEnemies", 1f, 1f);

        //  Destroy(this.gameObject);
    }

    void Update()
    {

    }

    public void SetWeapon()
    {

    }

    public void AutoAttackEnemies()
    {
        print("ATAQUE!");

        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in allEnemies)
        {
            float distance = Vector3.Distance(enemy.transform.position, transform.position);

            if (distance <= weaponData.Range)
                enemy.GetComponent<Enemy>().TakeDamage(this);
        }

    }
    private void OnDestroy()
    {
        Debug.Log("oh no me cancelaron");
    }
}