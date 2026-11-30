using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneSwich : MonoBehaviour
{
    public string sceneName;
    public int Stage_num;

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


    // Start is called before the first frame update
    void Start()
    {
        Stage_num = PlayerPrefs.GetInt("Stage", 0);　//GoalCheckerで保存したStage_numを呼び出す
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
