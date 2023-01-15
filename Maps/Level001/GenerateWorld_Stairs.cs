using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateWorld_Stairs : MonoBehaviour
{
    public Transform Build_Point;
    public MapScript MS;
    public Basa b;
    public GenerateWorld g;

    public Color material_color;

    public bool Generated = false;
    public bool Spawned = false;

    public GameObject Stairs, Platform;

        public Color RandomColor()
    {
        int r_ = (int)(material_color.r * 255);
        int g_ = (int)(material_color.g * 255);
        int b_ = (int)(material_color.b * 255);

        if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 6, 1), this.gameObject.transform) > 0.5f)
        {
            r_ += MS.Material_Change_power;
        }
        else
        {
            r_ -= MS.Material_Change_power;
        }
        if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 0, 3, 3), this.gameObject.transform) > 0.5f)
        {
            g_ += MS.Material_Change_power;
        }
        else
        {
            g_ -= MS.Material_Change_power;
        }
        if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 3, 7), this.gameObject.transform) > 0.5f)
        {
            b_ += MS.Material_Change_power;
        }
        else
        {
            b_ -= MS.Material_Change_power;
        }

        if (r_ > 255 || r_ < 0)
        {
            r_ = (int)(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 2, 3, 9), this.gameObject.transform) * 255);
        }
        if (g_ > 255 || g_ < 0)
        {
            g_ = (int)(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 6, 8, 2), this.gameObject.transform) * 255);
        }
        if (b_ > 255 || b_ < 0)
        {
            b_ = (int)(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 5, 6, 5), this.gameObject.transform) * 255);
        }

        return new Color32((byte)r_,(byte)g_,(byte)b_,255);

    }

    public void ChangeColor()
    {
        Material mat = Instantiate(MS.Platforms_material);

        mat.SetColor("Color_", material_color);
        int x = (int)(material_color.r * 255) - 17;
        if (x < 0) { x = 0; }
        int y = (int)(material_color.g * 255) - 17;
        if (y < 0) { y = 0; }
        int z = (int)(material_color.b * 255) - 17;
        if (z < 0) { z = 0; }
        mat.SetColor("Color_", new Color32((byte)x, (byte)y, (byte)z, 255));

        for (int i = 0; i < this.gameObject.transform.childCount; i++)
        {
            if(this.gameObject.transform.GetChild(i).gameObject.name == "step")
            {
                GameObject step = this.gameObject.transform.GetChild(i).gameObject;
                step.gameObject.GetComponent<MeshRenderer>().materials = new Material[]{mat, MS.Platforms_material_dark };
            }
        }
    }

    public void CreateObj(Transform point, bool Platform_ = true)
    {

        Platform_ = true;

        GameObject str = Stairs;
        if (Platform_ == true) { str = Platform; }
        GameObject stairs = Instantiate(str);
        stairs.transform.position = point.position;
        stairs.transform.parent = point;
        stairs.transform.rotation = point.rotation;

        if (Platform_ == true)
        {
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().material_color = RandomColor();
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().MS = MS;
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().g = g;
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().b = b;
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().Spawned = true;
            stairs.transform.GetChild(0).gameObject.GetComponent<GenerateWorld_Platform>().ChangeColor();
        }
        else
        {
            stairs.GetComponent<GenerateWorld_Stairs>().material_color = RandomColor();
            stairs.GetComponent<GenerateWorld_Stairs>().MS = MS;
            stairs.GetComponent<GenerateWorld_Stairs>().g = g;
            stairs.GetComponent<GenerateWorld_Stairs>().b = b;
            stairs.GetComponent<GenerateWorld_Stairs>().Spawned = true;
            stairs.GetComponent<GenerateWorld_Stairs>().ChangeColor();
        }
    }

    public void Generate()
    {
        if (Generated != true)
        {
            Generated = true;

            Transform P = this.gameObject.transform;


            CreateObj(Build_Point, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 2, 5, 8), P), 0.5f));

        }
    }

    public void Update()
    {
        if (!Generated && Spawned)
        {
            if (Vector3.Distance(g.Player_M.PlayerBody.position, this.gameObject.transform.position) < g.Player_M.Generate_Distance) { Generate(); }
        }
    }
}
