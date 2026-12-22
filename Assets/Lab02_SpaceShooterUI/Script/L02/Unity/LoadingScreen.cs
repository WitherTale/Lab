using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab02
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Image _barFill;
        [SerializeField] private float _minDuration = 1.5f;

        private const string GameScene = "Lab02_Game";

        private void Start()
        {
            if (_barFill == null)
            {
                Debug.LogError("Chưa gán Bar Fill trong Inspector", this);
                return;
            }

            StartCoroutine(LoadGameAsync());
        }

        private IEnumerator LoadGameAsync()
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(GameScene);
            if (op == null)
            {
                Debug.LogError("Scene " + GameScene + " chưa có trong Build Profiles", this);
                yield break;
            }

            op.allowSceneActivation = false;

            float timer = 0f;
            while (op.progress < 0.9f || timer < _minDuration)
            {
                timer += Time.deltaTime;
                float progress = Mathf.Min(op.progress / 0.9f, 1f);
                _barFill.fillAmount = Mathf.Min(progress, timer / _minDuration);
                yield return null;
            }

            yield return _barFill.DOFillAmount(1f, 0.2f).WaitForCompletion();
            op.allowSceneActivation = true;
        }
    }
}