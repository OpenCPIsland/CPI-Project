using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
[RequireComponent(typeof(UISprite))]
[AddComponentMenu("NGUI/Examples/UI Cursor")]
public partial class UICursor : MonoBehaviour
{
    public static UICursor instance;

    public Camera uiCamera;

    private Transform mTrans;

    private UISprite mSprite;

    private UIAtlas mAtlas;

    private string mSpriteName;

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        instance = null;
    }

    private void Start()
    {
        mTrans = transform;
        mSprite = GetComponentInChildren<UISprite>();
        if (uiCamera == null)
        {
            uiCamera = NGUITools.FindCameraForLayer(gameObject.layer);
        }
        if (mSprite != null)
        {
            mAtlas = mSprite.atlas;
            mSpriteName = mSprite.spriteName;
            if (mSprite.depth < 100)
            {
                mSprite.depth = 100;
            }
        }
    }

    private void Update()
    {
        Vector3 mousePosition = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector3.zero;
        if (uiCamera != null)
        {
            mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
            mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
            mTrans.position = uiCamera.ViewportToWorldPoint(mousePosition);
            if (uiCamera.orthographic)
            {
                Vector3 localPosition = mTrans.localPosition;
                localPosition.x = Mathf.Round(localPosition.x);
                localPosition.y = Mathf.Round(localPosition.y);
                mTrans.localPosition = localPosition;
            }
        }
        else
        {
            mousePosition.x -= (float)Screen.width * 0.5f;
            mousePosition.y -= (float)Screen.height * 0.5f;
            mousePosition.x = Mathf.Round(mousePosition.x);
            mousePosition.y = Mathf.Round(mousePosition.y);
            mTrans.localPosition = mousePosition;
        }
    }

    public static void Clear()
    {
        if (instance != null && instance.mSprite != null)
        {
            Set(instance.mAtlas, instance.mSpriteName);
        }
    }

    public static void Set(UIAtlas atlas, string sprite)
    {
        if (instance != null && instance.mSprite)
        {
            instance.mSprite.atlas = atlas;
            instance.mSprite.spriteName = sprite;
            instance.mSprite.MakePixelPerfect();
            instance.Update();
        }
    }
}