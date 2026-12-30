using System.Collections;
using UnityEngine;
using YTGameSDK;

[RequireComponent(typeof(YTGameWrapper))]
public class PlatformServices : MonoBehaviour
{
    public static PlatformServices Instance { get; private set; }

    public IAdService Ads { get; private set; }
    public ISaveService Save { get; private set; }
    public IPlatformLifecycle Lifecycle { get; private set; }
    public IScoreService Score { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject); // a level restart reloads the scene, which brings a second copy of this object
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
#if UNITY_WEBGL && !UNITY_EDITOR && SWARMSHIFT_META
        MetaBridge bridge = gameObject.AddComponent<MetaBridge>();
        Ads = new NoAdService();
        Save = new MetaSaveService(bridge);
        Lifecycle = new MetaLifecycle(bridge);
        Score = new NoScoreService();
#elif UNITY_WEBGL && !UNITY_EDITOR && SWARMSHIFT_WEB
        Ads = new NoAdService();
        Save = new WebSaveService();
        Lifecycle = new WebLifecycle();
        Score = new NoScoreService();
#elif UNITY_WEBGL && !UNITY_EDITOR
        YTGameWrapper wrapper = GetComponent<YTGameWrapper>();
        Ads = new PlayablesAdService(wrapper);
        Save = new PlayablesSaveService(wrapper);
        Lifecycle = new PlayablesLifecycle(wrapper);
        Score = new PlayablesScoreService(wrapper);
#else
        Ads = new EditorAdService();
        Save = new EditorSaveService();
        Lifecycle = new EditorLifecycle();
        Score = new EditorScoreService();
#endif
        StartCoroutine(SignalFirstFrame());
    }

    IEnumerator SignalFirstFrame()
    {
        yield return new WaitForEndOfFrame();
        Lifecycle.FirstFrameReady();
    }
}
