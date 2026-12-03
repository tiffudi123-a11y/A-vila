using UnityEngine;

public class Mosquete : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float shotsPerSecond = 3f;
    [SerializeField] private float spawnDistance = 0.6f;
    [SerializeField] private Transform origemDisparo;

    private float tempoAteDisparo = 1f;

    void Update()
    {
        if (projectilePrefab == null)
            return;

        tempoAteDisparo -= Time.deltaTime;
        if (tempoAteDisparo > 0f)
            return;

        Transform origem = origemDisparo != null ? origemDisparo : transform.root;
        Instantiate(
            projectilePrefab,
            origem.position + origem.up * spawnDistance,
            origem.rotation
        );

        tempoAteDisparo = 1f / Mathf.Max(shotsPerSecond, 0.01f);
    }
}
