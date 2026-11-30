using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OpenStage : MonoBehaviour
{
    public GameObject Stage1;
    public GameObject Stage2;
    public GameObject Stage3;
    public GameObject Stage4;
    public GameObject n2;
    public GameObject n3;
    public GameObject n4;
    public string Stage_name;
    // Start is called before the first frame update
    void Start()
    {
        Stage_name = PlayerPrefs.GetString("Clear_stage", "");Å@//GoalCheckerÇ≈ï€ë∂ÇµÇΩStage_nameÇåƒÇ—èoÇ∑
        Stage1.SetActive(true);
        Stage2.SetActive(false);
        Stage3.SetActive(false);
        Stage4.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Stage_name == "Stage1")
        {
            Stage2.SetActive(true);
            n2.SetActive(false);
        }
        else if (Stage_name == "Stage2")
        {
            Stage2.SetActive(true);
            n2.SetActive(false);
            Stage3.SetActive(true);
            n3.SetActive(false);
        }
        else if(Stage_name == "Stage3")
        {
            Stage2.SetActive(true);
            n2.SetActive(false);
            Stage3.SetActive(true);
            n3.SetActive(false);
            Stage4.SetActive(true);
            n4.SetActive(false);
        }
    }

}
