using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapScript : MonoBehaviour
{
    public GenerateWorld GW;
    public string MapName = "Heaven", MapNameRus = "Небесье", MapDescription = "A kind of space in the infinity of a void filled with clouds under a blue sky, a space observed by entities calling themselves angels, a world full of meaningless walking, a world leaving no choice but to jump to the bottom.", MapDescriptionRus = "Некое пространство, находящиеся в бесконечности пустоты заполненной облаками под голубым небом, данное пространство наблюдается сущностями, называющими себя ангелами, мир полный бессмысленной ходьбы, мир не оставляющий выбора - прыгать в низ.";
    public int MapID = 1;

    [Header("Переменные скрипта (Нужно заполнить!)")]
    [Tooltip("Скорость вращения неба и глобального источника света")]
    public float Rotation_Speed;
    public Color32 Global_Light_Color;
    public float Global_Light_Intensity;

    public float Clouds_Offset_y;

    public Transform Clouds;

    public Material Platforms_material,Platforms_material_dark;

    public int Material_Change_power = 1;

    public Material SkyMaterial;

    public bool Loaded;
    public float Rotation;

    public void MS_Generate()
    {
        Material_Change_power = (int)(GW.basa.GetRandomFromSeed(GW.ConvertSeed(GW.PublicSeed, 2, 3, 0), this.gameObject.transform) * 16);
        Physics.gravity = new Vector3(0,-3,0);
    }

    public void MS_GenerateCameraVolume()
    {
        GW.SetCameraVolume_Bloom("Intensity",5);
    }

    public void MS_GenerateSky()
    {
        RenderSettings.skybox = SkyMaterial;
        GW.GlobalLight.color = Global_Light_Color;
        GW.GlobalLight.transform.rotation = Quaternion.Euler(46.7f,40.8f,46.8f);
        GW.GlobalLight.intensity = Global_Light_Intensity;
        Loaded = true;
    }

    private void FixedUpdate()
    {
        if (!Loaded) { return; }

        Rotation += Rotation_Speed;

        if (Rotation > 360) { Rotation = 0; }

        GW.GlobalLightTransform.eulerAngles = new Vector3(0,Rotation,0);
        SkyMaterial.SetFloat("Cubemap_Rotation", (Rotation * Mathf.Deg2Rad));

        if(Clouds == null){Debug.LogError("На карте нету объекта облаков (Level 001)!"); return;}
        Clouds.position = GW.Player.transform.position + new Vector3(0,Clouds_Offset_y,0);

        float x = 0;
        if (GW.Player.transform.position.y < 0)
        {
            x = Mathf.Abs(GW.Player.transform.position.y/10);
        }
        SkyMaterial.SetVector("Bottom_Sizes",new Vector4(-0.01f,0.11f+x,0,0));
    }

    private void OnApplicationQuit()
    {
        SkyMaterial.SetVector("Bottom_Sizes",new Vector4(-0.01f,0.11f,0,0));
        Platforms_material.SetColor("Color_",new Color32(188,188,188,255));
        Platforms_material_dark.SetColor("Color_",new Color32(171,171,171,255));
    }

}
