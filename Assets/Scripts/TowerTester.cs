using UnityEngine;

public class TowerTester : MonoBehaviour
{
    public TowerGenerator tower;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            tower.DestroyTopLayer();
        }
    }
}
