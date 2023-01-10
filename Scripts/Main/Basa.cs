using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Basa : MonoBehaviour
{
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
