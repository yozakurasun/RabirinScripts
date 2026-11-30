using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextStage : MonoBehaviour
{
    public string Stage_name;
    public string sceneSelect;
    public Image fadePanel;             // フェード用のUIパネル（Image）
    public float fadeDuration = 1.0f;   // フェードの完了にかかる時間
    public bool fadeIn;

    public void ChangeScene(string sceneName)
    {
        if (Stage_name == "Stage1")
        {
            StartCoroutine(FadeOutAndLoadScene()); // 2 
        }
        else if (Stage_name == "Stage2")
        {
            StartCoroutine(FadeOutAndLoadScene()); // 3
        }
        else if (Stage_name == "Stage3")
        {
            StartCoroutine(FadeOutAndLoadScene()); // 4
        }
        else
        {
            Debug.Log("ステージ開放されていません");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Stage_name = PlayerPrefs.GetString("Next_stage", "");　//GoalCheckerで保存したStage_nameを呼び出す
    }

    // Update is called once per frame
    public IEnumerator FadeOutAndLoadScene()
    {
        fadePanel.enabled = true;                 // パネルを有効化
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = fadePanel.color;       // フェードパネルの開始色を取得
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);  // フェードの進行度を計算
            fadePanel.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }

        fadePanel.color = endColor;  // フェードが完了したら最終色に設定
        if(Stage_name == "Stage1")
        {
            sceneSelect = "Stage2";
        }
        else if(Stage_name == "Stage2")
        {
            sceneSelect = "Stage3";
        }
        else if(Stage_name == "Stage3")
        {
            sceneSelect = "Stage4";
        }
        SceneManager.LoadScene(sceneSelect); // シーンをロードしてメニューシーンに遷移
    }
}
