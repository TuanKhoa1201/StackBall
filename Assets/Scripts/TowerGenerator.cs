// using UnityEngine;

// public class TowerGenerator : MonoBehaviour
// {
//     public GameObject layerPrefab;   // Gán prefab Layer_1 vào đây
//     public int numberOfLayers = 10;  // Số tầng muốn tạo
//     public float layerHeight = 0.5f; // Khoảng cách giữa các tầng

//     void Start()
//     {
//         GenerateTower();
//     }

//     void GenerateTower()
//     {
//         for (int i = 0; i < numberOfLayers; i++)
//         {
//             // Tính vị trí theo trục Y: tầng i sẽ cao hơn tầng trước 1 khoảng layerHeight
//             Vector3 spawnPosition = new Vector3(0, i * layerHeight, 0);

//             // Sinh Layer_1 và gắn vào object hiện tại (Tower) làm cha
//             GameObject layer = Instantiate(layerPrefab, spawnPosition, Quaternion.identity, transform);
//         }
//     }
// }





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
