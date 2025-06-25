using UnityEngine;
using System.Collections.Generic;

public class TowerGenerator : MonoBehaviour
{
    public GameObject layerPrefab;
    public int numberOfLayers = 10;
    public float layerHeight = 0.2f;

    [HideInInspector]
    public List<GameObject> layers = new List<GameObject>();

    void Start()
    {
        GenerateTower();
    }

    public void GenerateTower()
    {
        layers.Clear(); // Xóa dữ liệu cũ nếu có

        for (int i = 0; i < numberOfLayers; i++)
        {
            Vector3 pos = transform.position + Vector3.up * (i * layerHeight);
            GameObject layer = Instantiate(layerPrefab, pos, Quaternion.identity, transform);
            layers.Add(layer);
        }
    }

    public void DestroyTopLayer()
    {
        if (layers.Count == 0) return;

        GameObject top = layers[layers.Count - 1];
        layers.RemoveAt(layers.Count - 1);

        Destroy(top);
    }
}
