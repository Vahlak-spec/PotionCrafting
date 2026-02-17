using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class SaveManager
{
    public static void SaveInt(SaveKey key, int value)
    {
        PlayerPrefs.SetInt(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static void SaveFloat(SaveKey key, float value)
    {
        PlayerPrefs.SetFloat(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static int GetInt(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetInt(key.ToString());
        }
        int defV = Array.Find(intSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetInt(key.ToString(), defV);
        return defV;
    }

    public static float GetFloat(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetFloat(key.ToString());
        }
        float defV = Array.Find(floatSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetFloat(key.ToString(), defV);
        return defV;
    }

    public static string GetStringValue(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetString(key.ToString());
        }
        string defV = Array.Find(stringSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetString(key.ToString(), defV);
        return defV;
    }
    public static void SetStringValue(SaveKey key, string value)
    {
        PlayerPrefs.SetString(key.ToString(), value);
        PlayerPrefs.Save();
    }

    internal static int[] GetIngredients()
    {
        string data = GetStringValue(SaveKey.Ingredients);

        if (string.IsNullOrEmpty(data))
            return new int[0];

        string[] parts = data.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        int[] result = new int[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            int.TryParse(parts[i], out result[i]);
        }

        return result;
    }

    internal static void SetIngredients(int[] ingredients)
    {
        string data = string.Join(",", ingredients);
        SetStringValue(SaveKey.Ingredients, data);
    }
    internal static void AddPotion(int[] potion)
    {
        if (potion == null || potion.Length == 0)
            return;

        int[][] existingPotions = GetPotions();

        int[][] newPotions = new int[existingPotions.Length + 1][];

        for (int i = 0; i < existingPotions.Length; i++)
        {
            newPotions[i] = existingPotions[i];
        }

        newPotions[existingPotions.Length] = potion;

        SetPotions(newPotions);
    }
    internal static void RemovePotion(int index)
    {
        int[][] potions = GetPotions();

        if (index < 0 || index >= potions.Length)
            return;

        List<int[]> list = new List<int[]>(potions);
        list.RemoveAt(index);
        SetPotions(list.ToArray());
    }
    internal static int[][] GetPotions()
    {
        string data = GetStringValue(SaveKey.Potions);

        if (string.IsNullOrEmpty(data))
            return new int[0][];

        string[] potionStrings = data.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        int[][] result = new int[potionStrings.Length][];

        for (int i = 0; i < potionStrings.Length; i++)
        {
            string[] ingredientStrings = potionStrings[i].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            result[i] = new int[ingredientStrings.Length];

            for (int j = 0; j < ingredientStrings.Length; j++)
            {
                int.TryParse(ingredientStrings[j], out result[i][j]);
            }
        }

        return result;
    }
    private static void SetPotions(int[][] potions)
    {
        if (potions == null || potions.Length == 0)
        {
            SetStringValue(SaveKey.Potions, string.Empty);
            return;
        }

        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < potions.Length; i++)
        {
            if (i > 0) sb.Append(";");

            if (potions[i] != null && potions[i].Length > 0)
            {
                sb.Append(string.Join(",", potions[i]));
            }
        }

        SetStringValue(SaveKey.Potions, sb.ToString());
    }

    private static SaveData[] intSaveDatas =
    {
        new SaveData(SaveKey.OpenedLevel, 1),
        new SaveData(SaveKey.TempLevel, 0),
        new SaveData(SaveKey.HavePotion1, 0),
        new SaveData(SaveKey.HavePotion2, 0),
        new SaveData(SaveKey.CustomerOutfite1, 0),
        new SaveData(SaveKey.CustomerOutfite2, 0),
        new SaveData(SaveKey.SavedPotion1, 0),
        new SaveData(SaveKey.SavedPotion2, 0),
        new SaveData(SaveKey.Reputation, 0),
        new SaveData(SaveKey.TempCustomer, 0),
        new SaveData(SaveKey.Gold, 0),

        new SaveData(SaveKey.Garden1, 1),
        new SaveData(SaveKey.Garden2, 1),
        new SaveData(SaveKey.Garden3, 1),
        new SaveData(SaveKey.Garden4, 1),
        new SaveData(SaveKey.Garden5, 1),
        new SaveData(SaveKey.Garden6, 1),
        new SaveData(SaveKey.Garden7, 1),
        new SaveData(SaveKey.Garden8, 1)
    };

    private static SaveData[] floatSaveDatas =
    {
        new SaveData(SaveKey.MusicValue, 1),
        new SaveData(SaveKey.SoundFalue, 1),
    };

    private static StringSaveData[] stringSaveDatas =
    {
        new StringSaveData (SaveKey.Ingredients, ",10,10,10,10,5,5,5,5,0,0,0,0"),
        new StringSaveData (SaveKey.Potions,string.Empty)
    };

    public class SaveData
    {
        public SaveData(SaveKey key, int defValue)
        {
            this.key = key;
            this.defaultValue = defValue;
        }

        public SaveKey key;
        public int defaultValue;
    }
    public class StringSaveData
    {
        public StringSaveData(SaveKey key, string defValue)
        {
            this.key = key;
            this.defaultValue = defValue;
        }

        public SaveKey key;
        public string defaultValue;
    }

    public enum SaveKey
    {
        OpenedLevel,
        TempLevel,

        SoundFalue,
        MusicValue,

        Gold,
        Rep,

        Ingredients,
        Potions,

        HavePotion1,
        HavePotion2,

        CustomerOutfite1,
        CustomerOutfite2,

        SavedPotion1,
        SavedPotion2,

        Reputation,
        TempCustomer,

        Garden1,
        Garden2,
        Garden3,
        Garden4,
        Garden5,
        Garden6,
        Garden7,
        Garden8
    }
}
