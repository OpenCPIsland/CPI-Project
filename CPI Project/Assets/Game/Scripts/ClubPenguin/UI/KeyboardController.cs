using ClubPenguin.Core;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using Mix.Native;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.UI
{
	[AutoStaticsCleanup]
	public partial class KeyboardController : MonoBehaviour, INativeKeyboardEvents
	{
		private const float POLL_INTERVAL = 0.1f;

		private const float MIN_KEYBOARD_SCREEN_FRACTION = 0.15f;

		private static KeyboardController activeController;

		private NativeKeyboardManager nativeKeyboardManager;

		private bool isTrackingKeyboard;

		private bool isKeyboardShown;

		private int lastKeyboardHeight;

		private float nextPollTime;

		private void Awake()
		{
			nativeKeyboardManager = Service.Get<NativeKeyboardManager>();
		}

		private void OnDisable()
		{
			stopTracking();
		}

		private void OnDestroy()
		{
			HideKeyboard();
			if (activeController == this)
			{
				activeController = null;
			}
		}

		private void Update()
		{
			if (!isTrackingKeyboard || activeController != this || Time.unscaledTime < nextPollTime)
			{
				return;
			}
			nextPollTime = Time.unscaledTime + POLL_INTERVAL;
			int keyboardHeight = getKeyboardHeight();
			if (keyboardHeight > 0)
			{
				if (!isKeyboardShown || Mathf.Abs(keyboardHeight - lastKeyboardHeight) > 2)
				{
					isKeyboardShown = true;
					lastKeyboardHeight = keyboardHeight;
					OnNativeKeyboardShown(keyboardHeight);
				}
			}
			else if (isKeyboardShown && !TouchScreenKeyboard.visible)
			{
				stopTracking();
			}
		}

		private void startTracking()
		{
			if (!isMobileBuild())
			{
				return;
			}
			if (activeController != null && activeController != this)
			{
				activeController.stopTracking();
			}
			activeController = this;
			isTrackingKeyboard = true;
			nextPollTime = 0f;
		}

		public void TrackKeyboard()
		{
			if (!isTrackingKeyboard || activeController != this)
			{
				startTracking();
			}
		}

		private void stopTracking()
		{
			bool wasShown = isKeyboardShown;
			isTrackingKeyboard = false;
			isKeyboardShown = false;
			lastKeyboardHeight = 0;
			if (activeController == this)
			{
				activeController = null;
			}
			if (wasShown && Service.IsSet<EventDispatcher>())
			{
				OnNativeKeyboardHidden();
			}
		}

		public static int GetSystemScreenHeight()
		{
			return (Display.main != null && Display.main.systemHeight > 0) ? Display.main.systemHeight : Screen.height;
		}

		private int getKeyboardHeight()
		{
			int systemHeight = GetSystemScreenHeight();
			int minHeight = Mathf.RoundToInt(systemHeight * MIN_KEYBOARD_SCREEN_FRACTION);
			int height = 0;
			if (TouchScreenKeyboard.visible && Screen.height > 0)
			{
				height = Mathf.RoundToInt(TouchScreenKeyboard.area.height * systemHeight / Screen.height);
			}
#if UNITY_ANDROID && !UNITY_EDITOR
			if (height < minHeight)
			{
				height = getAndroidKeyboardHeight(systemHeight);
			}
#endif
			return (height >= minHeight) ? height : 0;
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		private const int ANDROID_CONTENT_VIEW_ID = 16908290;

		private static int getAndroidKeyboardHeight(int systemHeight)
		{
			try
			{
				using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
				using (AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow"))
				using (AndroidJavaObject decorView = window.Call<AndroidJavaObject>("getDecorView"))
				using (AndroidJavaObject contentView = decorView.Call<AndroidJavaObject>("findViewById", ANDROID_CONTENT_VIEW_ID))
				using (AndroidJavaObject visibleFrame = new AndroidJavaObject("android.graphics.Rect"))
				using (AndroidJavaObject contentRect = new AndroidJavaObject("android.graphics.Rect"))
				{
					if (contentView == null)
					{
						return 0;
					}
					decorView.Call("getWindowVisibleDisplayFrame", visibleFrame);
					contentView.Call<bool>("getGlobalVisibleRect", contentRect);
					int contentHeight = contentRect.Call<int>("height");
					if (contentHeight <= 0)
					{
						return 0;
					}
					int overlap = Mathf.Max(0, contentRect.Get<int>("bottom") - visibleFrame.Get<int>("bottom"));
					return Mathf.RoundToInt((float)overlap * systemHeight / contentHeight);
				}
			}
			catch (System.Exception)
			{
				return 0;
			}
		}
#endif

		public static float GetKeyboardScreenHeight()
		{
			if (!isMobileBuild() || Screen.height <= 0)
			{
				return 0f;
			}
			float minHeight = Screen.height * MIN_KEYBOARD_SCREEN_FRACTION;
			float height = 0f;
			if (TouchScreenKeyboard.visible)
			{
				height = TouchScreenKeyboard.area.height;
			}
#if UNITY_ANDROID && !UNITY_EDITOR
			if (height < minHeight)
			{
				int systemHeight = GetSystemScreenHeight();
				height = getAndroidKeyboardHeight(systemHeight) * (float)Screen.height / systemHeight;
			}
#endif
			return (height >= minHeight) ? height : 0f;
		}

		public void ShowInput(string text)
		{
			Color32 color = Color.black;
			string aFontColor = string.Format("#{0}{1}{2}", color.r.ToString("X2"), color.g.ToString("X2"), color.b.ToString("X2"));
			nativeKeyboardManager.Keyboard.ShowInput(text, "", 0, 0, 1, 1, 100, 1, aFontColor);
		}

		public void ShowKeyboard(int characterLimit, NativeKeyboardReturnKey returnKeyType, bool showSuggestions)
		{
			nativeKeyboardManager.Keyboard.ShowKeyboard(this, NativeKeyboardAlignment.Left, NativeKeyboardEntryType.Default, returnKeyType, characterLimit, showSuggestions);
			startTracking();
		}

		public void SetText(string text)
		{
			nativeKeyboardManager.Keyboard.SetText(text);
		}

		public void HideKeyboard()
		{
			if (nativeKeyboardManager != null && nativeKeyboardManager.Keyboard != null)
			{
				nativeKeyboardManager.Keyboard.Hide();
			}
			stopTracking();
		}

		public void OnNativeKeyboardHiding()
		{
		}

		public void OnNativeKeyboardHidden()
		{
			Service.Get<EventDispatcher>().DispatchEvent(default(KeyboardEvents.KeyboardHidden));
		}

		public void OnNativeKeyboardShowing()
		{
		}

		public void OnNativeKeyboardShown(int aHeight)
		{
			Service.Get<EventDispatcher>().DispatchEvent(new KeyboardEvents.KeyboardShown(aHeight));
		}

		public void OnNativeKeyboardKeyPressed(string aString)
		{
			Service.Get<EventDispatcher>().DispatchEvent(new KeyboardEvents.KeyPressed(aString));
		}

		public void OnNativeKeyboardHeightChanged(int aHeight)
		{
			Service.Get<EventDispatcher>().DispatchEvent(new KeyboardEvents.KeyboardResized(aHeight));
		}

		public void OnNativeKeyboardReturnKeyPressed(NativeKeyboardReturnKey aReturnKey)
		{
			Service.Get<EventDispatcher>().DispatchEvent(new KeyboardEvents.ReturnKeyPressed(aReturnKey));
		}

		public void OnNativeKeyboardTypeChanged(NativeKeyboardType aNativeKeyboardType)
		{
		}

		private static bool isMobileBuild()
		{
#if UNITY_ANDROID || UNITY_IOS
			return true;
#else
			return Application.isMobilePlatform;
#endif
		}
	}
}
