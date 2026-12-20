using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour{
    
    public GameObject Prop => prop;
    public bool HasProp => prop != null;

    [SerializeField] int column = -1;
    [SerializeField] Transform propsParent;

    GameObject prop;

    public GameObject SpawnProp(GameObject prefab, bool isEnemy)
    {
        prop = Instantiate(prefab, transform.position, Quaternion.identity, propsParent);
        if(isEnemy && prop.TryGetComponent(out Enemy enemy)) enemy.SetColumn(column);

        return prop;
    }
}