using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateWorld_Platform : MonoBehaviour
{
    public Transform Build_Point1,Build_Point2,Build_Point3;
    public MapScript MS;

    public void Start()
    {
        Transform Platform = this.gameObject.transform;
        
        Debug.LogWarning(MS.GW.basa.GetRandomFromSeed(MS.GW.ConvertSeed(MS.GW.PublicSeed,1,5,7),Platform));

    }
}
