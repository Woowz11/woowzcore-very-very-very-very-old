using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateWorld : MonoBehaviour
{
    public Basa basa;
    public GameObject Player;
    public void Start()
    {
        Generate(basa.GenerateSeed());
    }
    public void Generate(Vector4 seed)
    {
        Debug.Log("World Seed = "+seed.ToString());
    }
}
