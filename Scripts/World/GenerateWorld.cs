using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public class GenerateWorld : MonoBehaviour
{
    public Light GlobalLight;
    public Transform GlobalLightTransform;
    public GameObject Map;


    public Basa basa;
    public GameObject Player;
    public PlayerMovement Player_M;

    public string PublicSeed;
    public int MaxSeedLength = 18; /*9 максимальное число для обычного цифрового сида*/

    public void Awake()
    {
        SaveCameraParams();
        Generate(basa.GenerateSeed());
    }
    #region other

    public VolumeComponent[] VolumeDefault;

    public float ConvertObjToFloat(object value)
    {

        return (float)Convert.ToDouble(value);
    }

    public void SetCameraVolume_ChromaticAberration(float value)
    {
        GameObject volume_obj = Camera.main.transform.parent.Find("Global Volume").gameObject;
        VolumeProfile profile = volume_obj.GetComponent<Volume>().profile;

        ChromaticAberration effect;

        if (!profile.TryGet(out effect)) { throw new NullReferenceException(nameof(effect)); }

        effect.intensity.value = value;
    }

    public void SetCameraVolume_Bloom(string name, object value)
    {
        GameObject volume_obj = Camera.main.transform.parent.Find("Global Volume").gameObject;
        VolumeProfile profile = volume_obj.GetComponent<Volume>().profile;

        Bloom effect;

        if (!profile.TryGet(out effect)) { throw new NullReferenceException(nameof(effect)); }

        switch (name)
        {
            case "Intensity":
                effect.intensity.value = ConvertObjToFloat(value); break;
            case "Threshold":
                effect.threshold.value = ConvertObjToFloat(value); break;
            case "Scatter":
                effect.scatter.value = ConvertObjToFloat(value); break;
            case "Tint":
                effect.tint.value = (Color)value; break;
            case "Clamp":
                effect.clamp.value = ConvertObjToFloat(value); break;
            case "HQF":
                effect.highQualityFiltering.value = (bool)value; break;
            case "Skip Iterations":
                effect.skipIterations.value = (int)value; break;
            case "Dirt Texture":
                effect.dirtTexture.value = (Texture)value; break;
            case "Dirt Intensity":
                effect.dirtIntensity.value = ConvertObjToFloat(value); break;
            default:
                Debug.LogError("Переменной '"+name+"' не существует!"); break;
        }
    }

    public void SaveCameraParams()
    {
        GameObject volume_obj = Camera.main.transform.parent.Find("Global Volume").gameObject;
        Volume volume = volume_obj.GetComponent<Volume>();
        VolumeComponent[] effects = volume.profile.components.ToArray();
        VolumeDefault = effects;
    }
    public void ResetCameraParams()
    {
        GameObject volume_obj = Camera.main.transform.parent.Find("Global Volume").gameObject;
        Volume volume = volume_obj.GetComponent<Volume>();
        volume.profile.components = VolumeDefault.ToList();
    }

    public static string ReverseString(string s)
    {
        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public string RemoveStringOutCordinates(string str, int min, int max)
    {
        string str_ = str;
        int str_l = str_.Length;
        str_ = str_.Substring(min);
        str_ = ReverseString(str_);
        str_ = str_.Substring(str_l - max);
        str_ = ReverseString(str_);

        return str_;
    }

    int MapConvertationsType = 10;

    private int[] Numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
    public int ConvertIntOne(int i, int[] Replace)
    {
        if (Replace.Length != 10) { Debug.LogError("Загружено не 10 чисел, а '" + Replace.Length + "'!"); }
        int id = i - 1;
        if (i == 0) { id = 9; }

        return Replace[id];
    }

    public int CI(int i, int CT = 0)
    {

        int result = i;
        if (CT == 2)
        {
            result = ConvertIntOne(result, new int[] { 0, 9, 8, 7, 6, 5, 4, 3, 2, 1 });
        }
        else if (CT == 3)
        {
            result = ConvertIntOne(result, new int[] { 1, 0, 2, 9, 3, 8, 4, 7, 5, 6 });
        }
        else if (CT == 4)
        {
            result = ConvertIntOne(result, new int[] { 1, 3, 2, 4, 6, 5, 8, 7, 9, 0 });
        }
        else if (CT == 5)
        {
            result = ConvertIntOne(result, new int[] { 5, 6, 7, 8, 9, 0, 1, 2, 3, 4 });
        }
        else if (CT == 6)
        {
            result = ConvertIntOne(result, new int[] { 1, 2, 3, 8, 9, 0, 4, 5, 6, 7 });
        }
        else if (CT == 7)
        {
            result = ConvertIntOne(result, new int[] { 8, 4, 2, 1, 0, 9, 3, 7, 5, 6 });
        }
        else if (CT == 8)
        {
            result = ConvertIntOne(result, new int[] { 3, 6, 2, 9, 8, 7, 0, 1, 5, 4 });
        }
        else if (CT == 9)
        {
            result = ConvertIntOne(result, new int[] { 3, 5, 7, 9, 0, 8, 6, 4, 2, 1 });
        }
        else if (CT == 10)
        {
            result = ConvertIntOne(result, new int[] { 5, 4, 3, 2, 0, 1, 9, 8, 7, 6 });
        }

        return result;
    }

    public int ConvertInt(int Input, int ConvertationType = 0)
    {
        if (ConvertationType != 0)
        {
            int result = Input;

            if (ConvertationType > MapConvertationsType) { Debug.LogError("Не существует конвертация под номером '" + ConvertationType + "', максимальный номер это '" + MapConvertationsType + "'!"); }
            if (ConvertationType < 0) { Debug.LogError("Номер конвертации не может быть отрицательным!"); }

            string OldInt = result.ToString();


            string NewInt = "";
            if (ConvertationType != 1)
            {
                int[] numbers = OldInt.Select(x => int.Parse(x.ToString())).ToArray();
                List<int> NewNumbers = new List<int>();
                for (int i = 0; i < numbers.Length; i++)
                {
                    int newN = numbers[i];

                    newN = CI(newN, ConvertationType);

                    NewNumbers.Add(newN);
                }


                for (int i = 0; i < NewNumbers.Count; i++)
                {

                    NewInt = NewInt + NewNumbers[i].ToString();
                }

            }
            else
            {
                NewInt = ReverseString(OldInt);
            }
            result = int.Parse(NewInt);


            return result;
        }
        else
        {
            return Input;
        }
    }

    public int ConvertSeed(string seed, int RemoveMin, int RemoveMax, int ConvertationType = 0, bool IKnowOnLimit = false)
    {
        if (RemoveMax > (MaxSeedLength - 9) && !IKnowOnLimit) { Debug.LogWarning("Вы уверены что вы не привысели лимит по сиду?"); }
        if (RemoveMin < 0) { Debug.LogError("Число 'RemoveMin' не должно быть меньше 0!"); return 0; }
        int MaxMinusEight = MaxSeedLength - 8;
        if (RemoveMax > MaxMinusEight) { Debug.LogError("Число 'RemoveMax' не должно быть больше " + MaxMinusEight + "!"); return 0; }

        int result = int.Parse(RemoveStringOutCordinates(seed, RemoveMin, RemoveMax));
        result = ConvertInt(result, ConvertationType);
        return result;
    }
    public enum SeedSettings { Adequacy, Creepiness, First }
    public int ConvertSeedSettings(string seed, SeedSettings setting = SeedSettings.First)
    {
        int result;
        string NewSeed = RemoveStringOutCordinates(seed, MaxSeedLength - 7, MaxSeedLength);
        if (setting == SeedSettings.Adequacy)
        {
            result = int.Parse(RemoveStringOutCordinates(NewSeed, 3, 5));
        }
        else if (setting == SeedSettings.Creepiness)
        {
            result = int.Parse(RemoveStringOutCordinates(NewSeed, 5, 7));
        }
        else
        {
            result = int.Parse(RemoveStringOutCordinates(NewSeed, 0, 3));
        }
        return result;
    }

    public void ResetGlobalLight()
    {
        GlobalLight.Reset();
        GlobalLight.lightmapBakeType = LightmapBakeType.Realtime;
        GlobalLight.intensity = 1;
        GlobalLight.color = Color.white;
        GlobalLightTransform.position = Vector3.zero;
        GlobalLightTransform.rotation = Quaternion.Euler(0, 0, 0);
        GlobalLight.transform.rotation = Quaternion.Euler(46.7f, 40.8f, 46.8f);
        Debug.Log("Глобальный источник света был изменён на дефолт!");
    }
    public void ResetMiscellaneous()
    {
        Physics.gravity = new Vector3(0,-9.81f,0);
    }

    #endregion
    public void Generate(string seed)
    {
        if (seed.Length != MaxSeedLength) { Debug.LogError("Сид должен быть '" + MaxSeedLength + "' в длину!"); }
        Debug.Log("World Seed = " + seed + " (" + seed.Length + " = " + MaxSeedLength + ")");
        PublicSeed = seed;

        ResetMiscellaneous();
        ResetCameraParams();
        Generate_VolumeCamera();

        Generate_Sky(ConvertSeed(seed, 1, 4, ConvertSeed(seed, 0, 1, 3)));
        Map.SendMessage("MS_Generate");
    }

    public void Generate_VolumeCamera()
    {
        Map.SendMessage("MS_GenerateCameraVolume");
    }

    public void Generate_Sky(int seed)
    {
        Debug.Log("Sky Seed = " + seed);
        Map.SendMessage("MS_GenerateSky");
    }
}
