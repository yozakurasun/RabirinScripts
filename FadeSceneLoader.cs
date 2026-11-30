using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class FadeSceneLoader : MonoBehaviour
{
    public string SceneName;            // 表示するシーンの名前
    public Image FadePanel;             // フェード用のUIパネル(Image)
    public float fadeDuration = 1.0f;   // フェードの完了にかかる時間

    // Start is called before the first frame update
    private void Start()
    {
    
    }

    public void OnClick()
    {
    FadeOutAndLoadScene();
    }

    public IEnumerator FadeOutAndLoadScene()
    {
        FadePanel.enabled = true;               // パネルを有効化
        float elapsedTime = 0.0f;               // 経過時間を初期化
        Color startColor = FadePanel.color;     // フェードパネルの開始色を取得 
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1.0f);     // フェードパネルの最終色を設定

        string sceneName;

        // フェードアウトアニメーションを実行
        while(elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                              // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);        // フェードの進行度を計算
            FadePanel.color = Color.Lerp(startColor, endColor, t);      // パネルの色を変更してフェードアウト
            yield return null;                                          // 1フレーム待機
        }

        FadePanel.color = endColor;     // フェードが終了したら最終色に設定
        SceneManager.LoadScene(SceneName);
    }

  
}
