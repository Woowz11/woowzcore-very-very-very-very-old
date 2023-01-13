using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateWorld : MonoBehaviour
{
    public Light GlobalLight;
    public Transform GlobalLightTransform;
    public GameObject Map;


    public Basa basa;
    public GameObject Player;

    public string PublicSeed;
    public int MaxSeedLength = 18;

    public void Start()
    {
        Generate(basa.GenerateSeed());
    }
    #region other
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
    public int ConvertSeed(string seed, int RemoveMin, int RemoveMax, int ConvertationType = 0)
    {
        if (RemoveMin < 0) { Debug.LogError("Число 'RemoveMin' не должно быть меньше 0!"); return 0; }
        int MaxMinusFive = MaxSeedLength - 7;
        if (RemoveMax > MaxMinusFive) { Debug.LogError("Число 'RemoveMax' не должно быть больше " + MaxMinusFive + "!"); return 0; }
        return int.Parse(RemoveStringOutCordinates(seed, RemoveMin, RemoveMax));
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
    #endregion
    public void Generate(string seed)
    {
        if (seed.Length != MaxSeedLength) { Debug.LogError("Сид должен быть '" + MaxSeedLength + "' в длину!"); }
        Debug.Log("World Seed = " + seed + " (" + seed.Length + " = " + MaxSeedLength + ")");
        PublicSeed = seed;

        Generate_Sky(ConvertSeed(seed, 0, 2));
    }

    public void Generate_Sky(int seed)
    {
        Debug.Log("Sky Seed = " + seed);
        Map.SendMessage("MS_GenerateSky");
    }

    public void ResetGlobalLight()
    {
        GlobalLight.Reset();
        GlobalLight.lightmapBakeType = LightmapBakeType.Realtime;
        GlobalLight.intensity = 1;
        GlobalLight.color = Color.white;
        GlobalLightTransform.position = Vector3.zero;
        GlobalLightTransform.rotation = Quaternion.Euler(0,0,0);
        GlobalLight.transform.rotation = Quaternion.Euler(46.7f, 40.8f, 46.8f);
        Debug.Log("Global light reseted!");
    }
}
