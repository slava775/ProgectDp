using UnityEngine;

public class DestructiblePlantsVisual : MonoBehaviour
{
    [SerializeField] private DestructiblePlants destructiblePlant;
    [SerializeField] private GameObject bushDeathVFXPrefab;

    private void Start()
    {
        if (destructiblePlant != null)
        {
            destructiblePlant.OnDestructibleTakeDamage += DestructiblePlant_OnDestructibleTakeDamage;
        }
    }

    private void DestructiblePlant_OnDestructibleTakeDamage(object sender, System.EventArgs e)
    {
        ShowDeathVFX();
    }

    private void ShowDeathVFX()
    {
        Instantiate(bushDeathVFXPrefab, destructiblePlant.transform.position, Quaternion.identity);
    }

    private void OnDestroy()
    {
        if (destructiblePlant != null)
        {
            destructiblePlant.OnDestructibleTakeDamage -= DestructiblePlant_OnDestructibleTakeDamage;
        }
    }
}
