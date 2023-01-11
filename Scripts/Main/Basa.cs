using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basa : MonoBehaviour
{

    public Vector4 GenerateSeed()
    {
        Vector4 result = new Vector4(100000000,100000000,100000000,100000000);
        result += new Vector4((int)Random.Range(0,899999999),(int)Random.Range(0,899999999),(int)Random.Range(0,899999999),(int)Random.Range(0,899999999));
        return result;
    }

    public List<GameObject> GetAllChildrensToObject(GameObject obj)
    {
        List<GameObject> Result = new List<GameObject>(){obj};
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
            for(int x = 0; x < Result_Children.Count; x++)
            {
                Result.Add(Result_Children[x]);
            }
        }
        return Result;
    }
}
