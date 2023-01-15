using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basa : MonoBehaviour
{
    [Range(0, 99)]
    public int Generate_Settings_Adequacy;//Насколько карта будет адекватной
    [Range(0, 99)]
    public int Generate_Settings_Creepiness;//Насколько карта будет криповой
    [Range(0, 999)]
    public int Generate_Settings_Map;

    public void PrintSymbols(string str)
    {
        foreach (var c in str)
        {
            Debug.Log("Symbol : [" + c + "]");
        }
    }

    public bool If_number(float number, float need)
    {
        bool result = false;
        if(number>need){result = true;}
        return result;
    }

    public string StringRemoveEnd(string str, int len = 0)
    {
        if (str.Length < len)
        {
            return string.Empty;
        }
        return str.Remove(str.Length - len);
    }

    public float GetRandomFromSeed(int seed, Transform Position = null)
    {
        System.Random rand = new System.Random(seed);

        if (Position != null)
        {
            rand = new System.Random(seed + (int)(Position.position.x*100) - (int)(Position.position.y*100) + (int)(Position.position.z*100));
        }
        
        int randomInt = rand.Next();

        float result = (float)rand.NextDouble();

        return result;
   }

    public string GenerateSeed()
    {
        Generate_Settings_Adequacy = (int)UnityEngine.Random.Range(0, 100);
        Generate_Settings_Creepiness = (int)UnityEngine.Random.Range(0, 100);
        Generate_Settings_Map = (int)UnityEngine.Random.Range(0, 1000);

        string result;
        int SeedPart = 100000000 + (int)UnityEngine.Random.Range(0, 900000000);
        int SeedSettings = 10000 + Generate_Settings_Creepiness + Generate_Settings_Adequacy * 100;
        int SeedMap = 1000 + Generate_Settings_Map;

        result = SeedPart.ToString() + SeedMap.ToString() + SeedSettings.ToString();
        return result;
    }

    public List<GameObject> GetAllChildrensToObject(GameObject obj)
    {
        List<GameObject> Result = new List<GameObject>() { obj };
        int AllChildrens = obj.transform.childCount;
        if (AllChildrens > 0)
        {
            List<GameObject> Result_Children = new List<GameObject>();
            for (int i = 0; i < AllChildrens; i++)
            {
                Result_Children.Add(obj.transform.GetChild(i).gameObject);
                List<GameObject> All_Childrens_from_childrens = GetAllChildrensToObject(obj.transform.GetChild(i).gameObject);
                Result_Children.AddRange(All_Childrens_from_childrens);
            }
            for (int x = 0; x < Result_Children.Count; x++)
            {
                Result.Add(Result_Children[x]);
            }
        }
        return Result;
    }
}
