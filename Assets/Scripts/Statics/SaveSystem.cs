using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using FMODUnity;

public static class SaveSystem 
{
    public static void SaveGame() {
        BinaryFormatter formatter = new();
        string path = Application.persistentDataPath + "/ascent.studio";
        FileStream stream = new(path, FileMode.Create);
        SaveData data = new();
        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static SaveData LoadGame() {
        string path = Application.persistentDataPath + "/ascent.studio";
        if (File.Exists(path)) {
            BinaryFormatter formatter = new();
            FileStream stream = new(path, FileMode.Open);
            SaveData data = formatter.Deserialize(stream) as SaveData;
            stream.Close();
            return data;
        }
        else {
            return null;
        }

    }
}
