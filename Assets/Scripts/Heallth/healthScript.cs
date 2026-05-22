using System.Collections.Generic;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private Transform healthContainer;

    private List<GameObject> hearts = new List<GameObject>();

    private void Start()
    {
        UpdateHearts();
    }

    private void Update()
    {
        UpdateHearts();
    }

    private void UpdateHearts()
    {
        foreach (GameObject heart in hearts)
        {
            Destroy(heart);
        }

        hearts.Clear();

        int currentHealth = Player.Instance.GetCurrentHealth();

        for (int i = 0; i < currentHealth; i++)
        {
            GameObject heart = Instantiate(heartPrefab, healthContainer);
            hearts.Add(heart);
        }
    }
}