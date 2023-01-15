using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateWorld_Platform : MonoBehaviour
{
    public Transform Build_Point1, Build_Point2, Build_Point3;
    public MapScript MS;
    public Basa b;
    public GenerateWorld g;

    public Color material_color;

    public bool Generated = false;
    public bool Spawned = false;

    public GameObject Stairs, Stairs_down;

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(Build_Point1.position, Build_Point1.TransformDirection(Vector3.forward) * 2);
        Gizmos.DrawRay(Build_Point2.position, Build_Point2.TransformDirection(Vector3.forward) * 2);
        Gizmos.DrawRay(Build_Point3.position, Build_Point3.TransformDirection(Vector3.forward) * 2);
    }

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

        return new Color32((byte)r_, (byte)g_, (byte)b_, 255);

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

        this.gameObject.GetComponent<MeshRenderer>().material = mat;
    }

    public void CreateStairs(Transform point, bool Top = true)
    {
        GameObject str = Stairs_down;
        if (Top == true) { str = Stairs; }
        GameObject stairs = Instantiate(str);
        stairs.transform.position = point.position;
        stairs.transform.parent = point;
        stairs.transform.rotation = point.rotation;

        stairs.GetComponent<GenerateWorld_Stairs>().material_color = RandomColor();
        stairs.GetComponent<GenerateWorld_Stairs>().MS = MS;
        stairs.GetComponent<GenerateWorld_Stairs>().g = g;
        stairs.GetComponent<GenerateWorld_Stairs>().b = b;
        stairs.GetComponent<GenerateWorld_Stairs>().Spawned = true;
        stairs.GetComponent<GenerateWorld_Stairs>().ChangeColor();
    }

    public void Generate()
    {
        if (Generated != true)
        {
            Generated = true;

            Transform Platform = this.gameObject.transform;

            if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 3, 5), Platform) > 0.00005f)
            {
                if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 0, 1, 2), Platform) > 0.8f)
                {
                    if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 0, 5, 4), Platform) > 0.5f)
                    {
                        CreateStairs(Build_Point1, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 5), Platform), 0.5f));
                    }
                    else
                    {
                        CreateStairs(Build_Point3, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 5), Platform), 0.5f));
                    }
                }
                else
                {
                    CreateStairs(Build_Point2, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 5), Platform), 0.5f));
                }
            }
            else
            {
                if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 2, 4, 1), Platform) > 0.8f)
                {
                    if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 3, 5), Platform) > 0.5f)
                    {
                        CreateStairs(Build_Point1, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 5), Platform), 0.5f));
                    }
                    if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 3, 3), Platform) > 0.5f)
                    {
                        CreateStairs(Build_Point2, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 4), Platform), 0.5f));
                    }
                    if (b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 1, 3, 7), Platform) > 0.5f)
                    {
                        CreateStairs(Build_Point3, b.If_number(b.GetRandomFromSeed(g.ConvertSeed(g.PublicSeed, 3, 4, 3), Platform), 0.5f));
                    }
                }
            }


        }
    }

    public void Start()
    {

    }
    public void Update()
    {
        if (!Generated && Spawned)
        {
            if (Vector3.Distance(g.Player_M.PlayerBody.position, this.gameObject.transform.position) < g.Player_M.Generate_Distance) { Generate(); }
        }
    }
}
