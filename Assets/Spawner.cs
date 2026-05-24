using UnityEngine;

/// <summary>
/// Spawns falling objects at random X positions.
/// ADDITIONAL FEATURE — Different Falling Speeds:
///   Each object is assigned a random fall speed drawn from a range
///   that widens and accelerates as the player survives longer.
///   The spawn interval also tightens over time, keeping pressure on the player.
/// </summary>
public class Spawner : MonoBehaviour
{
    public GameObject fallingObjectPrefab;

    // --- Spawn timing ---
    float spawnInterval = 1.2f;
    float minSpawnInterval = 0.35f;   // fastest possible spawn rate
    float intervalDecreaseRate = 0.04f; // how much to reduce interval per second
    float timer = 0f;

    // --- Fall speed range (grows over time) ---
    float baseMinSpeed = 3f;
    float baseMaxSpeed = 6f;
    float speedScalePerSecond = 0.15f; // each second adds to both min and max speed
    float absoluteMaxSpeed = 18f;      // cap so it stays playable

    void SpawnFallingObject()
    {
        float xPos = Random.Range(-8f, 8f);
        Vector3 spawnPos = new Vector3(xPos, transform.position.y, 0f);

        GameObject obj = Instantiate(fallingObjectPrefab, spawnPos, Quaternion.identity);

        // --- Different Falling Speeds ---
        // Calculate the current speed range based on how long the player has survived
        float elapsed = Time.timeSinceLevelLoad;
        float currentMin = Mathf.Min(baseMinSpeed + elapsed * speedScalePerSecond, absoluteMaxSpeed - 1f);
        float currentMax = Mathf.Min(baseMaxSpeed + elapsed * speedScalePerSecond, absoluteMaxSpeed);

        float assignedSpeed = Random.Range(currentMin, currentMax);

        FallingObject fo = obj.GetComponent<FallingObject>();
        if (fo != null)
        {
            fo.fallSpeed = assignedSpeed;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnFallingObject();
            timer = 0f;

            // Gradually increase spawn rate (tighten interval)
            spawnInterval = Mathf.Max(spawnInterval - intervalDecreaseRate * Time.deltaTime,
                                      minSpawnInterval);
        }
    }
}