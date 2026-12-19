using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ClubPenguin.Launcher
{
	public class LauncherCardPrefabController : MonoBehaviour
	{
		public string Id;

		public Image MainImage;

		public GameObject[] TextBackgrounds;

		public Text Title;

		public Text Body;

		public float Duration = 5f;

		public string MainImageURL;

		public bool imageLoaded = false;

		private bool wwwInProgress = false;

		private UnityWebRequest request;

		private void Update()
		{
			if (!imageLoaded && !string.IsNullOrEmpty(MainImageURL))
			{
				if (!wwwInProgress)
				{
					Debug.Log("get image MainImageURL=" + MainImageURL);
					request = UnityWebRequestTexture.GetTexture(MainImageURL);
					request.SendWebRequest();
					wwwInProgress = true;
				}
				if (request.isDone)
				{
					if (request.result != UnityWebRequest.Result.Success)
					{
						Debug.LogError("Unable to load launcher card image: " + request.error);
					}
					else
					{
						Texture2D texture = DownloadHandlerTexture.GetContent(request);
						MainImage.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0f, 0f));
					}
					imageLoaded = true;
					wwwInProgress = false;
					request.Dispose();
					request = null;
				}
			}
		}

		public void SetBackground(int theme)
		{
			int num = theme - 1;
			for (int i = 0; i < TextBackgrounds.Length; i++)
			{
				TextBackgrounds[i].SetActive(i == num);
			}
		}
	}
}
