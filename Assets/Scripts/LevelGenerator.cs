using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
   
   [SerializeField] GameObject chunkPrefab; // The template/blueprint of a chunk to copy
   
   [SerializeField] int startingChunksAmount = 12; // How many chunks to create when the game starts
   
   [SerializeField] Transform chunkParent; // The container where all chunks go in the game world
   
   [SerializeField]float chunkLength = 10f; // How long each chunk is from start to end

   [SerializeField] float moveSeedSpeed = 8f; // How fast chunks move backwards

    List<GameObject> chunks = new List<GameObject>(); // A list to keep track of all active chunks

   void Start()
    {
        // When the game starts, create all the beginning chunks
        SpawnStartingChunks();
    }

    void Update()
    {
        // Every frame, move chunks and remove old ones
        MoveChunks();
    }

    void SpawnStartingChunks()
    {
        // Create multiple chunks one after another at the start
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpawnChunk();
        }
    }

    void SpawnChunk()
    {
        // Figure out where to place the new chunk
        float spawnPositionZ = CalculateSpawnPositionZ();

        // Create the chunk at the correct position
        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
        GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);

        // Add it to our list so we can track it
        chunks.Add(newChunk);
    }

    float CalculateSpawnPositionZ()
    {
        float spawnPositionZ;
        
        // If this is the first chunk, put it at the starting position
        if (chunks.Count == 0)
        {
            return transform.position.z;
        }
        // If not the first chunk, put it right after the last chunk
        else
        {
            // Get the last chunk's position and add one chunk length to it
            spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + chunkLength;
            return spawnPositionZ;
        }
    }

    void MoveChunks()
    {
        // Go through every chunk and move it backwards
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            // Move the chunk backwards based on speed
            chunk.transform.Translate(Vector3.back * (moveSeedSpeed * Time.deltaTime));

            // If the chunk has moved off screen (behind the camera), delete it and make a new one
            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                chunks.Remove(chunk); // Remove from our tracking list
                Destroy(chunk); // Delete the chunk from the game
                SpawnChunk(); // Create a new chunk at the end
            }
        }
    }
}