// using UnityEngine;

// public class LayerGenerator : MonoBehaviour
// {
//     public GameObject segmentPrefab;
//     public int segmentCount = 8;
//     public float radius = 1.2f;

//     void Start()
//     {
//         GenerateLayer();
//     }

//     void GenerateLayer()
//     {
//         float angleStep = 360f / segmentCount;

//         for (int i = 0; i < segmentCount; i++)
//         {
//             float angle = i * angleStep;
//             float rad = angle * Mathf.Deg2Rad;

//             // Tính vị trí quanh hình tròn nhưng cộng thêm vị trí của Layer cha
//             Vector3 pos = transform.position + new Vector3(Mathf.Sin(rad) * radius, 0f, Mathf.Cos(rad) * radius);

//             Quaternion rot = Quaternion.Euler(0f, angle, 0f);

//             GameObject seg = Instantiate(segmentPrefab, pos, rot, transform);
//             seg.name = "Segment_" + i;
//         }
//     }
// }




using UnityEngine;
using System.Collections.Generic;

public class LayerGenerator : MonoBehaviour
{
    public GameObject segmentPrefab;
    public int segmentCount = 8;
    public float radius = 1.2f;

    public Material blackMaterial;
    public Material[] colorMaterials;

    void Start()
    {
        GenerateLayer();
    }

    void GenerateLayer()
    {
        float angleStep = 360f / segmentCount;
        HashSet<int> blackIndices = new HashSet<int>();

        // Chọn ngẫu nhiên 3 vị trí để gán màu đen
        while (blackIndices.Count < 3)
        {
            int randomIndex = Random.Range(0, segmentCount);
            blackIndices.Add(randomIndex);
        }

        // Chọn một màu khác đen cho các segment còn lại
        Material coloredMaterial = colorMaterials[Random.Range(0, colorMaterials.Length)];

        for (int i = 0; i < segmentCount; i++)
        {
            float angle = i * angleStep;
            float rad = angle * Mathf.Deg2Rad;

            // Vector3 pos = new Vector3(Mathf.Sin(rad) * radius, 0f, Mathf.Cos(rad) * radius);
            Vector3 pos = transform.position + new Vector3(Mathf.Sin(rad) * radius, 0f, Mathf.Cos(rad) * radius);

            Quaternion rot = Quaternion.Euler(0f, angle, 0f);

            GameObject seg = Instantiate(segmentPrefab, pos, rot, transform);
            seg.name = "Segment_" + i;

            Renderer rend = seg.GetComponent<Renderer>();
            if (rend != null)
            {
                if (blackIndices.Contains(i)) {
                    seg.tag = "Unbreakable";
                    rend.material = blackMaterial;
                }
                else
                    rend.material = coloredMaterial;
            }
        }
    }
}
