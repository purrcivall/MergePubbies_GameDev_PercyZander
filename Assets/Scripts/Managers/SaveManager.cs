using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

//<Summary> this script is used for Save Data. - Zander :3 <Summary>
public class SaveManager : MonoBehaviour
{
    ServiceHub serviceHub;

    private void Awake()
    {
        Load();
    }

    private void Start()
    {
        serviceHub = ServiceHub.Instance;
        Load();
        serviceHub.GameManager.Start();
    }

    public void Save()
    {
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/playerInfo.dat");

        PlayerData data = new PlayerData();
        data.highScore = GameManager.highScore;
        data.tutorialEnabled = GameManager.tutorialEnabled;
        data.hardModeEnabled = GameManager.isHardMode;

        bf.Serialize(file, data);
        file.Close();
    }

    public void SaveAndQuit()
    {
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath + "/playerInfo.dat");

        PlayerData data = new PlayerData();
        data.highScore = GameManager.highScore;
        data.tutorialEnabled = GameManager.tutorialEnabled;
        data.hardModeEnabled = GameManager.isHardMode;

        bf.Serialize(file, data);
        file.Close();

        Debug.Log("Game Saved and Quit");
        Application.Quit();
    }

    public void Load()
    {
        if (File.Exists(Application.persistentDataPath + "/playerInfo.dat"))
        {
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath + "/playerInfo.dat", FileMode.Open);
            PlayerData data = (PlayerData)bf.Deserialize(file);
            file.Close();

            GameManager.highScore = data.highScore;
            GameManager.tutorialEnabled = data.tutorialEnabled;
            GameManager.isHardMode = data.hardModeEnabled;
        }
    }
}

[Serializable]
class PlayerData
{
    public int highScore;
    public bool tutorialEnabled;
    public bool hardModeEnabled;
}