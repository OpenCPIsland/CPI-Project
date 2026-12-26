using ClubPenguin.Adventure;
using ClubPenguin.Breadcrumbs;
using ClubPenguin.Cinematography;
using ClubPenguin.Core;
using ClubPenguin.DailyChallenge;
using ClubPenguin.Net.Domain;
using ClubPenguin.Progression;
using ClubPenguin.Task;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using ClubPenguin.Audio;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.UI
{
	[NoAutoStaticsCleanup]
	public class DailyChallengesSideMenu : MonoBehaviour
	{
		[Serializable]
		public class MascotItemPrefab
		{
			public string SubGroup;

			public GameObject Prefab;
		}

		private enum ItemRank
		{
			Claimable,
			Available,
			Locked
		}

		public GameObject panel;

		public Button Tab;

		public Button CloseButton;

		public GameObject Notification;

		public GameObject CommunityChallengesHeader;

		public GameObject SoloChallengesHeader;

		public GameObject CompletedTasksHeader;

		public TMP_Text CountdownText;

		public GameObject DisabledWhenClosed;

		public GameObject OpenButtonIcon;

		public GameObject CloseButtonIcon;

		public GameObject CompletionTaskTemplate;

		public GameObject[] DisableWhenAllTasksComplete = new GameObject[0];

		public GameObject[] DisableWhenClaimAvailable = new GameObject[0];

		public List<MascotItemPrefab> ItemPrefabs = new List<MascotItemPrefab>();

		public List<MascotItemPrefab> CardPrefabs = new List<MascotItemPrefab>();

		public List<TaskDefinition.TaskCategory> IgnoredTaskCategories = new List<TaskDefinition.TaskCategory>();

		public float FallbackItemWidth = 500f;

		public float FallbackItemHeight = 337f;

		public float TabOverhang = 120f;

		public float MenuScale = 0.9f;

		public float CatalogThemeTimeout = 3f;

		public string BreadcrumbId = "dailycomplete";

		public string[] HiddenInScenes = new string[1] { "ClothingDesigner" };

		public int MobileExtraBottomPadding = 40;

		private const string HAS_SHOWN_MEMBER_NOTIFICATION_KEY = "HasShownDailiesMemberNotification";

		private const string SEEN_DATE_KEY_PREFIX = "DailyChallengesSeenDate_";

		private const string DAY_FORMAT = "yyyy-MM-dd";

		private string seenDatePlayerId;

		private string seenDate;

		private const string MEMBER_NOTIFICATION_TOKEN = "MemberNotification.DailyChallenges.Text";

		private const string OPEN_SOUND = "SFX/UI/DailyChallenge/Open";

		private const string CLOSE_SOUND = "SFX/UI/DailyChallenge/Close";

		private const string OPEN_CLICK_SOUND = "SFX/UI/MainTray/ButtonSmall";

		private const string CLOSE_CLICK_SOUND = "SFX/UI/MainTray/ButtonClose";

		private readonly Vector3[] canvasCorners = new Vector3[4];

		private static PrefabContentKey fallbackItemContentKey = new PrefabContentKey("DailyChallengesPrefabs/DailyChallengeItem_*");

		private EventDispatcher dispatcher;

		private HorizontalOpenCloseTweener tweener;

		private RectTransform rootTransform;

		private float lastParentWidth;

		private bool tabVisible = true;

		private const int OVERLAY_SORTING_ORDER = 4;

		private Canvas overlayCanvas;

		private Canvas sourceCanvas;

		private Transform originalParent;

		private int originalSiblingIndex;

		private bool raisedAboveHud;

		private const string CELLPHONE_BUTTON_ELEMENT_ID = "CellphoneButton";

		private const string JOYSTICK_ELEMENT_ID = "Joystick";

		private const string CONTROLS_BUTTONS_GROUP_ID = "ControlsButtons";

		private const string MAIN_NAV_BUTTONS_GROUP_ID = "MainNavButtons";

		private bool cellPhoneHudHidden;

		private bool hidJoystick;

		private bool hidControlsButtons;

		private bool disabledElasticGlancer;

		private struct HiddenControlsContainer
		{
			public CanvasGroup Group;

			public bool AddedGroup;

			public float Alpha;

			public bool BlocksRaycasts;

			public bool Interactable;
		}

		private readonly List<HiddenControlsContainer> hiddenControlsContainers = new List<HiddenControlsContainer>();

		private bool hasShownMemberNotification;

		private bool themesRequested;

		private bool themesResolved;

		private bool hasCatalogTheme;

		private int populateVersion;

		private GameObject completionTaskInstance;

		private readonly List<GameObject> spawnedItems = new List<GameObject>();

		private readonly List<LayoutElement> fallbackHolders = new List<LayoutElement>();

		private readonly Dictionary<string, DailyChallengesListItem> listItemsByTaskId = new Dictionary<string, DailyChallengesListItem>();

		private void Awake()
		{
			dispatcher = Service.Get<EventDispatcher>();
			tweener = GetComponent<HorizontalOpenCloseTweener>();
			rootTransform = transform.parent as RectTransform;
			if (CompletionTaskTemplate != null)
			{
				CompletionTaskTemplate.SetActive(false);
			}
			applyMobileBottomPadding();
		}

		private void applyMobileBottomPadding()
		{
			if (!isMobileBuild() || panel == null || MobileExtraBottomPadding == 0)
			{
				return;
			}
			VerticalLayoutGroup layoutGroup = panel.GetComponent<VerticalLayoutGroup>();
			if (layoutGroup != null)
			{
				layoutGroup.padding.bottom += MobileExtraBottomPadding;
			}
		}

		private void Start()
		{
			tweener.OnComplete += onTweenerComplete;
			Tab.onClick.AddListener(ToggleUI);
			CloseButton.onClick.AddListener(ToggleUI);
			dispatcher.AddListener<TaskServiceEvents.TasksLoaded>(onTasksLoaded, EventDispatcher.Priority.LAST);
			dispatcher.AddListener<TaskEvents.TaskCompleted>(onTaskCompleted, EventDispatcher.Priority.LAST);
			dispatcher.AddListener<TaskEvents.TaskUpdated>(onTaskUpdated, EventDispatcher.Priority.LAST);
			dispatcher.AddListener<TaskEvents.TaskRewardClaimed>(onTaskRewardClaimed, EventDispatcher.Priority.LAST);
			dispatcher.AddListener<CatalogServiceProxyEvents.ChallengesReponse>(onThemesRetrieved);
			dispatcher.AddListener<HudEvents.HideCellPhoneHud>(onHideCellPhoneHud);
			dispatcher.AddListener<HudEvents.ShowCellPhoneHud>(onShowCellPhoneHud);
			dispatcher.AddListener<SceneTransitionEvents.TransitionStart>(onSceneTransitionStart);
			hasShownMemberNotification = PlayerPrefs.GetInt(HAS_SHOWN_MEMBER_NOTIFICATION_KEY, 0) == 1;
			CloseButton.gameObject.SetActive(false);
			updateCountdownTimer();
			updateTabVisibility(true);
			clearList();
			updateAllTasksCompleteObjects();
		}

		private void OnDestroy()
		{
			restoreMobileControls();
			if (overlayCanvas != null && !raisedAboveHud)
			{
				UnityEngine.Object.Destroy(overlayCanvas.gameObject);
			}
			if (tweener != null)
			{
				tweener.OnComplete -= onTweenerComplete;
			}
			if (Tab != null)
			{
				Tab.onClick.RemoveListener(ToggleUI);
			}
			if (CloseButton != null)
			{
				CloseButton.onClick.RemoveListener(ToggleUI);
			}
			if (dispatcher != null)
			{
				dispatcher.RemoveListener<TaskServiceEvents.TasksLoaded>(onTasksLoaded);
				dispatcher.RemoveListener<TaskEvents.TaskCompleted>(onTaskCompleted);
				dispatcher.RemoveListener<TaskEvents.TaskUpdated>(onTaskUpdated);
				dispatcher.RemoveListener<TaskEvents.TaskRewardClaimed>(onTaskRewardClaimed);
				dispatcher.RemoveListener<CatalogServiceProxyEvents.ChallengesReponse>(onThemesRetrieved);
				dispatcher.RemoveListener<HudEvents.HideCellPhoneHud>(onHideCellPhoneHud);
				dispatcher.RemoveListener<HudEvents.ShowCellPhoneHud>(onShowCellPhoneHud);
				dispatcher.RemoveListener<SceneTransitionEvents.TransitionStart>(onSceneTransitionStart);
			}
			if (Service.IsSet<BackButtonController>())
			{
				Service.Get<BackButtonController>().Remove(onBackButtonClicked);
			}
			CoroutineRunner.StopAllForOwner(this);
		}

		private bool isCellPhoneButtonDisabled()
		{
			if (cellPhoneHudHidden)
			{
				return true;
			}
			if (!Service.IsSet<UIElementDisablerManager>())
			{
				return false;
			}
			UIElementDisablerManager disablerManager = Service.Get<UIElementDisablerManager>();
			return disablerManager.IsUIElementDisabled(CELLPHONE_BUTTON_ELEMENT_ID) || disablerManager.IsUIElementGroupDisabled(MAIN_NAV_BUTTONS_GROUP_ID);
		}

		private bool onHideCellPhoneHud(HudEvents.HideCellPhoneHud evt)
		{
			cellPhoneHudHidden = true;
			updateTabVisibility(false);
			return false;
		}

		private bool onShowCellPhoneHud(HudEvents.ShowCellPhoneHud evt)
		{
			cellPhoneHudHidden = false;
			updateTabVisibility(false);
			return false;
		}

		private bool onSceneTransitionStart(SceneTransitionEvents.TransitionStart evt)
		{
			cellPhoneHudHidden = false;
			return false;
		}

		private void Update()
		{
			if (raisedAboveHud && overlayCanvas != null && sourceCanvas != null)
			{
				overlayCanvas.scaleFactor = sourceCanvas.scaleFactor;
			}
			updateRootScale();
			updateCloseButtonArea();
			updateTabVisibility(false);
			bool hasUpdates = shouldShowNotification();
			if (Notification != null && Notification.activeSelf != hasUpdates)
			{
				Notification.SetActive(hasUpdates);
			}
			if (tweener.IsOpen)
			{
				updateCountdownTimer();
				if (wasEscapePressed() && !tweener.IsTransitioning && lastHideFrame != Time.frameCount)
				{
					hideDailies();
				}
			}
		}

		private bool wasEscapePressed()
		{
			Keyboard keyboard = Keyboard.current;
			return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
		}

		private int lastHideFrame = -1;

		private void hideMobileControls()
		{
			if (!isMobileBuild() || !Service.IsSet<EventDispatcher>())
			{
				return;
			}
			UIElementDisablerManager disablerManager = Service.IsSet<UIElementDisablerManager>() ? Service.Get<UIElementDisablerManager>() : null;
			EventDispatcher eventDispatcher = Service.Get<EventDispatcher>();
			if (!disabledElasticGlancer)
			{
				disabledElasticGlancer = true;
				eventDispatcher.DispatchEvent(default(CinematographyEvents.DisableElasticGlancer));
			}
			if (!hidJoystick && (disablerManager == null || !disablerManager.IsUIElementDisabled(JOYSTICK_ELEMENT_ID)))
			{
				hidJoystick = true;
				eventDispatcher.DispatchEvent(new UIDisablerEvents.DisableUIElement(JOYSTICK_ELEMENT_ID, true));
			}
			if (!hidControlsButtons && (disablerManager == null || !disablerManager.IsUIElementGroupDisabled(CONTROLS_BUTTONS_GROUP_ID)))
			{
				hidControlsButtons = true;
				eventDispatcher.DispatchEvent(new UIDisablerEvents.DisableUIElementGroup(CONTROLS_BUTTONS_GROUP_ID, true));
			}
			hideControlsContainers();
		}

		private void hideControlsContainers()
		{
			if (hiddenControlsContainers.Count > 0)
			{
				return;
			}
			ControlsController controlsController = UnityEngine.Object.FindAnyObjectByType<ControlsController>();
			if (controlsController == null)
			{
				return;
			}
			hideControlsContainer(controlsController.LeftContainer);
			hideControlsContainer(controlsController.RightContainer);
		}

		private void hideControlsContainer(RectTransform container)
		{
			if (container == null)
			{
				return;
			}
			HiddenControlsContainer hidden = default(HiddenControlsContainer);
			hidden.Group = container.GetComponent<CanvasGroup>();
			if (hidden.Group == null)
			{
				hidden.Group = container.gameObject.AddComponent<CanvasGroup>();
				hidden.AddedGroup = true;
			}
			hidden.Alpha = hidden.Group.alpha;
			hidden.BlocksRaycasts = hidden.Group.blocksRaycasts;
			hidden.Interactable = hidden.Group.interactable;
			hidden.Group.alpha = 0f;
			hidden.Group.blocksRaycasts = false;
			hidden.Group.interactable = false;
			hiddenControlsContainers.Add(hidden);
		}

		private void restoreControlsContainers()
		{
			for (int i = 0; i < hiddenControlsContainers.Count; i++)
			{
				HiddenControlsContainer hidden = hiddenControlsContainers[i];
				if (hidden.Group == null)
				{
					continue;
				}
				if (hidden.AddedGroup)
				{
					UnityEngine.Object.Destroy(hidden.Group);
					continue;
				}
				hidden.Group.alpha = hidden.Alpha;
				hidden.Group.blocksRaycasts = hidden.BlocksRaycasts;
				hidden.Group.interactable = hidden.Interactable;
			}
			hiddenControlsContainers.Clear();
		}

		private void restoreMobileControls()
		{
			restoreControlsContainers();
			if (!hidJoystick && !hidControlsButtons && !disabledElasticGlancer)
			{
				return;
			}
			if (Service.IsSet<EventDispatcher>())
			{
				EventDispatcher eventDispatcher = Service.Get<EventDispatcher>();
				if (hidJoystick)
				{
					eventDispatcher.DispatchEvent(new UIDisablerEvents.EnableUIElement(JOYSTICK_ELEMENT_ID));
				}
				if (hidControlsButtons)
				{
					eventDispatcher.DispatchEvent(new UIDisablerEvents.EnableUIElementGroup(CONTROLS_BUTTONS_GROUP_ID));
				}
				if (disabledElasticGlancer)
				{
					eventDispatcher.DispatchEvent(default(CinematographyEvents.EnableElasticGlancer));
				}
			}
			hidJoystick = false;
			hidControlsButtons = false;
			disabledElasticGlancer = false;
		}

		private void updateRootScale()
		{
			if (rootTransform == null)
			{
				return;
			}
			RectTransform parent = rootTransform.parent as RectTransform;
			if (parent == null)
			{
				return;
			}
			float parentWidth = parent.rect.width;
			if (parentWidth <= 0f || Mathf.Approximately(parentWidth, lastParentWidth))
			{
				return;
			}
			lastParentWidth = parentWidth;
			RectTransform panelTransform = transform as RectTransform;
			float needed = (panelTransform.rect.width + TabOverhang) * MenuScale;
			float scale = MenuScale * ((needed > parentWidth) ? Mathf.Max(0.25f, parentWidth / needed) : 1f);
			rootTransform.localScale = new Vector3(scale, scale, 1f);
		}

		private void updateCloseButtonArea()
		{
			if (CloseButton == null || !CloseButton.gameObject.activeSelf || rootTransform == null)
			{
				return;
			}
			RectTransform canvasTransform = rootTransform.parent as RectTransform;
			RectTransform closeTransform = CloseButton.transform as RectTransform;
			if (canvasTransform == null || closeTransform == null)
			{
				return;
			}
			canvasTransform.GetWorldCorners(canvasCorners);
			Vector3 min = rootTransform.InverseTransformPoint(canvasCorners[0]);
			Vector3 max = rootTransform.InverseTransformPoint(canvasCorners[2]);
			closeTransform.anchorMin = rootTransform.pivot;
			closeTransform.anchorMax = rootTransform.pivot;
			closeTransform.pivot = new Vector2(0.5f, 0.5f);
			closeTransform.anchoredPosition = new Vector2((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f);
			closeTransform.sizeDelta = new Vector2(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y));
		}

		private void playSound(string eventName)
		{
			if (EventManager.Instance != null)
			{
				EventManager.Instance.PostEvent(eventName, EventAction.PlaySound, gameObject);
			}
		}

		private void updateTabVisibility(bool force)
		{
			bool show = !DailyChallengesStyleSettings.UseCellPhone && !isCellPhoneButtonDisabled() && (!Service.IsSet<QuestService>() || Service.Get<QuestService>().ActiveQuest == null) && !isInHiddenScene();
			if (!force && show == tabVisible)
			{
				return;
			}
			tabVisible = show;
			Tab.gameObject.SetActive(show);
			if (!show && tweener.IsOpen)
			{
				hideDailies();
			}
		}

		private bool isInHiddenScene()
		{
			if (HiddenInScenes == null || HiddenInScenes.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene scene = SceneManager.GetSceneAt(i);
				if (scene.isLoaded && Array.IndexOf(HiddenInScenes, scene.name) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		public void ToggleUI()
		{
			if (tweener.IsTransitioning)
			{
				return;
			}
			if (!tweener.IsOpen)
			{
				OpenDailies();
			}
			else
			{
				hideDailies();
			}
		}

		private void onBackButtonClicked()
		{
			if (tweener.IsOpen && lastHideFrame != Time.frameCount)
			{
				hideDailies();
			}
		}

		public void OpenDailies()
		{
			if (!tabVisible || !Service.IsSet<TaskService>() || !Service.Get<TaskService>().HasLoadedTasks)
			{
				return;
			}
			if (!hasShownMemberNotification && Service.IsSet<CPDataEntityCollection>() && Service.IsSet<TrayNotificationManager>() && !Service.Get<CPDataEntityCollection>().IsLocalPlayerMember())
			{
				PlayerPrefs.SetInt(HAS_SHOWN_MEMBER_NOTIFICATION_KEY, 1);
				hasShownMemberNotification = true;
				DNotification notification = new DNotification();
				notification.PrefabLocation = TrayNotificationManager.MemberNotificationContentKey;
				notification.Message = Service.Get<Localizer>().GetTokenTranslation(MEMBER_NOTIFICATION_TOKEN);
				notification.ContainsButtons = false;
				notification.AutoClose = false;
				notification.PersistBetweenScenes = false;
				Service.Get<TrayNotificationManager>().ShowNotification(notification);
			}
			DisabledWhenClosed.SetActive(true);
			refreshList();
			tweener.Open();
			if (Service.IsSet<DailyChallengeService>())
			{
				Service.Get<DailyChallengeService>().RecordShown();
			}
			markTasksSeen();
			if (Service.IsSet<NotificationBreadcrumbController>() && !string.IsNullOrEmpty(BreadcrumbId))
			{
				Service.Get<NotificationBreadcrumbController>().RemoveBreadcrumb(BreadcrumbId);
			}
			if (Service.IsSet<BackButtonController>())
			{
				Service.Get<BackButtonController>().Add(onBackButtonClicked);
			}
			raiseAboveHud();
			CloseButton.gameObject.SetActive(true);
			updateCloseButtonArea();
			playSound(OPEN_SOUND);
			playSound(OPEN_CLICK_SOUND);
			hideMobileControls();
		}

		private bool shouldShowNotification()
		{
			if (tweener.IsOpen || !Service.IsSet<TaskService>() || !Service.Get<TaskService>().HasLoadedTasks)
			{
				return false;
			}
			string playerId = getLocalPlayerId();
			if (string.IsNullOrEmpty(playerId))
			{
				return false;
			}
			if (playerId != seenDatePlayerId)
			{
				seenDatePlayerId = playerId;
				seenDate = PlayerPrefs.GetString(SEEN_DATE_KEY_PREFIX + playerId, string.Empty);
			}
			return seenDate != getCurrentDay();
		}

		private void markTasksSeen()
		{
			string playerId = getLocalPlayerId();
			if (string.IsNullOrEmpty(playerId))
			{
				return;
			}
			seenDatePlayerId = playerId;
			seenDate = getCurrentDay();
			PlayerPrefs.SetString(SEEN_DATE_KEY_PREFIX + playerId, seenDate);
			PlayerPrefs.Save();
		}

		private string getCurrentDay()
		{
			DateTime now = Service.IsSet<ContentSchedulerService>() ? Service.Get<ContentSchedulerService>().PresentTime() : DateTime.UtcNow;
			return now.ToString(DAY_FORMAT);
		}

		private string getLocalPlayerId()
		{
			if (Service.IsSet<CPDataEntityCollection>())
			{
				CPDataEntityCollection dataEntityCollection = Service.Get<CPDataEntityCollection>();
				DisplayNameData displayNameData;
				if (!dataEntityCollection.LocalPlayerHandle.IsNull && dataEntityCollection.TryGetComponent(dataEntityCollection.LocalPlayerHandle, out displayNameData) && !string.IsNullOrEmpty(displayNameData.DisplayName))
				{
					return displayNameData.DisplayName.ToLowerInvariant();
				}
			}
			if (Service.IsSet<RememberMeService>())
			{
				string username = Service.Get<RememberMeService>().CurrentUsername;
				if (!string.IsNullOrEmpty(username))
				{
					return username.ToLowerInvariant();
				}
			}
			return null;
		}

		private void hideDailies()
		{
			lastHideFrame = Time.frameCount;
			if (tweener.IsOpen)
			{
				markTasksSeen();
			}
			tweener.Close();
			CloseButton.gameObject.SetActive(false);
			playSound(CLOSE_SOUND);
			playSound(CLOSE_CLICK_SOUND);
			restoreMobileControls();
			if (Service.IsSet<BackButtonController>())
			{
				Service.Get<BackButtonController>().Remove(onBackButtonClicked);
			}
			if (Service.IsSet<TrayNotificationManager>())
			{
				Service.Get<TrayNotificationManager>().DismissAllNotifications();
			}
		}

		private void raiseAboveHud()
		{
			if (raisedAboveHud || rootTransform == null || rootTransform.parent == null)
			{
				return;
			}
			if (sourceCanvas == null)
			{
				sourceCanvas = rootTransform.parent.GetComponentInParent<Canvas>();
			}
			if (sourceCanvas == null)
			{
				return;
			}
			if (overlayCanvas == null)
			{
				GameObject overlayObject = new GameObject("DailyChallengesOverlayCanvas", typeof(RectTransform));
				overlayObject.layer = rootTransform.gameObject.layer;
				overlayObject.transform.SetParent(sourceCanvas.transform.parent, false);
				overlayCanvas = overlayObject.AddComponent<Canvas>();
				overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
				overlayCanvas.sortingOrder = OVERLAY_SORTING_ORDER;
				overlayObject.AddComponent<GraphicRaycaster>();
			}
			overlayCanvas.gameObject.SetActive(true);
			overlayCanvas.scaleFactor = sourceCanvas.scaleFactor;
			originalParent = rootTransform.parent;
			originalSiblingIndex = rootTransform.GetSiblingIndex();
			rootTransform.SetParent(overlayCanvas.transform, false);
			raisedAboveHud = true;
			lastParentWidth = 0f;
		}

		private void lowerToHud()
		{
			if (!raisedAboveHud)
			{
				return;
			}
			raisedAboveHud = false;
			if (rootTransform != null && originalParent != null)
			{
				rootTransform.SetParent(originalParent, false);
				rootTransform.SetSiblingIndex(originalSiblingIndex);
			}
			if (overlayCanvas != null)
			{
				overlayCanvas.gameObject.SetActive(false);
			}
			lastParentWidth = 0f;
		}

		private void onTweenerComplete()
		{
			if (!tweener.IsOpen)
			{
				lowerToHud();
				clearList();
				DisabledWhenClosed.SetActive(false);
				OpenButtonIcon.SetActive(true);
				CloseButtonIcon.SetActive(false);
			}
			else
			{
				OpenButtonIcon.SetActive(false);
				CloseButtonIcon.SetActive(true);
			}
		}

		private void updateCountdownTimer()
		{
			if (CountdownText == null || !Service.IsSet<ContentSchedulerService>())
			{
				return;
			}
			DateTime now = Service.Get<ContentSchedulerService>().PresentTime();
			TimeSpan remaining = now.Date.AddDays(1.0) - now;
			if (remaining < TimeSpan.Zero)
			{
				remaining = TimeSpan.Zero;
			}
			CountdownText.text = string.Format("{0:00}:{1:00}:{2:00}", (int)remaining.TotalHours, remaining.Minutes, remaining.Seconds);
		}

		private void refreshList()
		{
			populateVersion++;
			CoroutineRunner.StopAllForOwner(this);
			CoroutineRunner.Start(populateList(populateVersion), this, "PopulateDailyChallengeList");
		}

		private IEnumerator populateList(int version)
		{
			if (!themesResolved)
			{
				if (!themesRequested && Service.IsSet<CatalogServiceProxy>())
				{
					themesRequested = true;
					Service.Get<CatalogServiceProxy>().GetCurrentThemes();
				}
				float waited = 0f;
				while (!themesResolved && waited < CatalogThemeTimeout)
				{
					waited += Time.unscaledDeltaTime;
					yield return null;
				}
				themesResolved = true;
			}
			if (version != populateVersion)
			{
				yield break;
			}
			clearList();
			TaskService taskService = Service.Get<TaskService>();
			TaskDefinition catalogDefinition = taskService.ClothingCatalogChallenge;
			List<ClubPenguin.Task.Task> solo = new List<ClubPenguin.Task.Task>();
			List<ClubPenguin.Task.Task> community = new List<ClubPenguin.Task.Task>();
			List<ClubPenguin.Task.Task> completed = new List<ClubPenguin.Task.Task>();
			foreach (ClubPenguin.Task.Task task in taskService.Tasks)
			{
				if (IgnoredTaskCategories.Contains(task.Definition.Category))
				{
					continue;
				}
				if (!hasCatalogTheme && catalogDefinition != null && task.Definition == catalogDefinition)
				{
					continue;
				}
				if (task.IsComplete && task.IsRewardClaimed)
				{
					completed.Add(task);
				}
				else if (task.Definition.Group == TaskDefinition.TaskGroup.Individual)
				{
					solo.Add(task);
				}
				else
				{
					community.Add(task);
				}
			}
			sortByRank(solo);
			sortByRank(community);
			List<object> entries = new List<object>();
			entries.Add(SoloChallengesHeader);
			entries.AddRange(solo.ToArray());
			entries.Add(CommunityChallengesHeader);
			entries.AddRange(community.ToArray());
			entries.Add(CompletedTasksHeader);
			entries.AddRange(completed.ToArray());
			Transform listTransform = panel.transform;
			int siblingIndex = 0;
			if (CompletionTaskTemplate != null)
			{
				siblingIndex = CompletionTaskTemplate.transform.GetSiblingIndex() + 1;
				completionTaskInstance = UnityEngine.Object.Instantiate(CompletionTaskTemplate, listTransform, false);
				completionTaskInstance.name = CompletionTaskTemplate.name;
				completionTaskInstance.transform.SetSiblingIndex(siblingIndex++);
				completionTaskInstance.SetActive(true);
			}
			SoloChallengesHeader.SetActive(solo.Count > 0);
			CommunityChallengesHeader.SetActive(community.Count > 0);
			CompletedTasksHeader.SetActive(completed.Count > 0);
			for (int i = 0; i < entries.Count; i++)
			{
				GameObject header = entries[i] as GameObject;
				if (header != null)
				{
					header.transform.SetSiblingIndex(siblingIndex++);
					continue;
				}
				ClubPenguin.Task.Task task = (ClubPenguin.Task.Task)entries[i];
				string subGroup = taskService.GetSubGroupByTaskName(task.Id);
				PrefabContentKey customKey = task.Definition.DailyChallengeItemContentKey;
				bool hasCustomKey = customKey != null && !string.IsNullOrEmpty(customKey.Key);
				GameObject prefab = hasCustomKey ? null : getItemPrefab(ItemPrefabs, subGroup);
				GameObject cardPrefab = (hasCustomKey || prefab != null) ? null : getItemPrefab(CardPrefabs, subGroup);
				GameObject item;
				if (prefab != null)
				{
					item = UnityEngine.Object.Instantiate(prefab, listTransform, false);
				}
				else
				{
					if (cardPrefab == null)
					{
						AssetRequest<GameObject> request = hasCustomKey ? Content.LoadAsync(customKey) : Content.LoadAsync(fallbackItemContentKey, subGroup);
						yield return request;
						if (version != populateVersion)
						{
							yield break;
						}
						cardPrefab = request.Asset;
					}
					if (cardPrefab == null)
					{
						continue;
					}
					item = createFallbackHolder(task.Id, listTransform);
					GameObject card = UnityEngine.Object.Instantiate(cardPrefab, item.transform, false);
					RectTransform cardTransform = card.transform as RectTransform;
					if (cardTransform != null)
					{
						cardTransform.anchorMin = Vector2.zero;
						cardTransform.anchorMax = Vector2.one;
						cardTransform.pivot = new Vector2(0.5f, 0.5f);
						cardTransform.offsetMin = Vector2.zero;
						cardTransform.offsetMax = Vector2.zero;
					}
				}
				item.name = task.Id;
				item.transform.SetSiblingIndex(siblingIndex++);
				spawnedItems.Add(item);
				DailyChallengesListItem listItem = item.GetComponentInChildren<DailyChallengesListItem>(true);
				if (listItem != null)
				{
					listItem.Init(task);
					listItemsByTaskId[task.Id] = listItem;
				}
				yield return null;
				if (version != populateVersion)
				{
					yield break;
				}
			}
			yield return new WaitForEndOfFrame();
			if (version != populateVersion)
			{
				yield break;
			}
			matchFallbackItemSize();
			yield return new WaitForEndOfFrame();
			if (version != populateVersion)
			{
				yield break;
			}
			scrollToFirstClaimable();
		}

		private void scrollToFirstClaimable()
		{
			float scrollPos = 1f;
			DailyChallengesListItem[] items = panel.GetComponentsInChildren<DailyChallengesListItem>();
			if (items.Length > 2)
			{
				float first = 0f - items[0].GetComponent<RectTransform>().anchoredPosition.y;
				float last = 0f - items[items.Length - 1].GetComponent<RectTransform>().anchoredPosition.y;
				float range = last - first;
				for (int i = 0; i < items.Length; i++)
				{
					if (items[i].Task != null && items[i].Task.IsComplete && !items[i].Task.IsRewardClaimed && range > 0f)
					{
						float offset = 0f - items[i].GetComponent<RectTransform>().anchoredPosition.y - first;
						scrollPos = 1f - offset / range;
						break;
					}
				}
			}
			ScrollRect scrollRect = panel.transform.parent.GetComponent<ScrollRect>();
			if (scrollRect != null)
			{
				scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollPos);
			}
		}

		private void sortByRank(List<ClubPenguin.Task.Task> tasks)
		{
			bool isMember = Service.IsSet<CPDataEntityCollection>() && Service.Get<CPDataEntityCollection>().IsLocalPlayerMember();
			int level = Service.IsSet<ProgressionService>() ? Service.Get<ProgressionService>().Level : 0;
			Dictionary<ClubPenguin.Task.Task, int> ranks = new Dictionary<ClubPenguin.Task.Task, int>();
			Dictionary<ClubPenguin.Task.Task, int> order = new Dictionary<ClubPenguin.Task.Task, int>();
			for (int i = 0; i < tasks.Count; i++)
			{
				ranks[tasks[i]] = (int)getRank(tasks[i], isMember, level);
				order[tasks[i]] = i;
			}
			tasks.Sort(delegate(ClubPenguin.Task.Task a, ClubPenguin.Task.Task b)
			{
				int result = ranks[a].CompareTo(ranks[b]);
				return (result != 0) ? result : order[a].CompareTo(order[b]);
			});
		}

		private ItemRank getRank(ClubPenguin.Task.Task task, bool isMember, int level)
		{
			if (task.IsComplete)
			{
				return ItemRank.Claimable;
			}
			int highestCompletedQuest = 0;
			if (Service.IsSet<MascotService>())
			{
				Mascot mascot = Service.Get<MascotService>().GetMascot(Service.Get<TaskService>().GetSubGroupByTaskName(task.Id));
				if (mascot != null)
				{
					highestCompletedQuest = mascot.GetHighestCompletedQuest();
				}
			}
			return task.IsTaskAvailable(isMember, level, highestCompletedQuest) ? ItemRank.Available : ItemRank.Locked;
		}

		private static GameObject getItemPrefab(List<MascotItemPrefab> prefabs, string subGroup)
		{
			if (prefabs == null)
			{
				return null;
			}
			for (int i = 0; i < prefabs.Count; i++)
			{
				if (prefabs[i] != null && prefabs[i].Prefab != null && string.Equals(prefabs[i].SubGroup, subGroup, StringComparison.OrdinalIgnoreCase))
				{
					return prefabs[i].Prefab;
				}
			}
			return null;
		}

		private void matchFallbackItemSize()
		{
			if (fallbackHolders.Count == 0)
			{
				return;
			}
			Vector2 size = new Vector2(FallbackItemWidth, FallbackItemHeight);
			for (int i = 0; i < spawnedItems.Count; i++)
			{
				GameObject spawned = spawnedItems[i];
				if (spawned != null && !fallbackHolders.Contains(spawned.GetComponent<LayoutElement>()))
				{
					RectTransform spawnedTransform = spawned.transform as RectTransform;
					if (spawnedTransform != null && spawnedTransform.rect.width > 0f && spawnedTransform.rect.height > 0f)
					{
						size = spawnedTransform.rect.size;
						break;
					}
				}
			}
			for (int i = 0; i < fallbackHolders.Count; i++)
			{
				LayoutElement holder = fallbackHolders[i];
				if (holder != null)
				{
					holder.preferredWidth = size.x;
					holder.preferredHeight = size.y;
					(holder.transform as RectTransform).sizeDelta = size;
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(panel.transform as RectTransform);
		}

		private GameObject createFallbackHolder(string taskId, Transform parent)
		{
			GameObject holder = new GameObject(taskId, typeof(RectTransform), typeof(LayoutElement));
			holder.layer = gameObject.layer;
			RectTransform holderTransform = holder.GetComponent<RectTransform>();
			holderTransform.SetParent(parent, false);
			holderTransform.sizeDelta = new Vector2(FallbackItemWidth, FallbackItemHeight);
			LayoutElement layoutElement = holder.GetComponent<LayoutElement>();
			layoutElement.preferredWidth = FallbackItemWidth;
			layoutElement.preferredHeight = FallbackItemHeight;
			fallbackHolders.Add(layoutElement);
			return holder;
		}

		private void clearList()
		{
			for (int i = 0; i < spawnedItems.Count; i++)
			{
				if (spawnedItems[i] != null)
				{
					discard(spawnedItems[i]);
				}
			}
			spawnedItems.Clear();
			fallbackHolders.Clear();
			listItemsByTaskId.Clear();
			if (completionTaskInstance != null)
			{
				discard(completionTaskInstance);
				completionTaskInstance = null;
			}
			CompletedTasksHeader.SetActive(false);
			CommunityChallengesHeader.SetActive(false);
			SoloChallengesHeader.SetActive(false);
		}

		private void discard(GameObject target)
		{
			target.SetActive(false);
			target.transform.SetParent(null, false);
			UnityEngine.Object.Destroy(target);
		}

		private void refreshCompletionTask()
		{
			if (completionTaskInstance == null || CompletionTaskTemplate == null)
			{
				return;
			}
			int siblingIndex = completionTaskInstance.transform.GetSiblingIndex();
			discard(completionTaskInstance);
			completionTaskInstance = UnityEngine.Object.Instantiate(CompletionTaskTemplate, panel.transform, false);
			completionTaskInstance.name = CompletionTaskTemplate.name;
			completionTaskInstance.transform.SetSiblingIndex(siblingIndex);
			completionTaskInstance.SetActive(true);
		}

		private void updateAllTasksCompleteObjects()
		{
			updateClaimAvailableObjects();
			if (DisableWhenAllTasksComplete == null || DisableWhenAllTasksComplete.Length == 0 || !Service.IsSet<TaskService>() || !Service.Get<TaskService>().HasLoadedTasks)
			{
				return;
			}
			TaskService taskService = Service.Get<TaskService>();
			TaskDefinition catalogDefinition = taskService.ClothingCatalogChallenge;
			int taskCount = 0;
			bool allComplete = true;
			foreach (ClubPenguin.Task.Task task in taskService.Tasks)
			{
				if (IgnoredTaskCategories.Contains(task.Definition.Category))
				{
					continue;
				}
				if (themesResolved && !hasCatalogTheme && catalogDefinition != null && task.Definition == catalogDefinition)
				{
					continue;
				}
				taskCount++;
				if (!task.IsComplete)
				{
					allComplete = false;
					break;
				}
			}
			bool active = !(allComplete && taskCount > 0);
			for (int i = 0; i < DisableWhenAllTasksComplete.Length; i++)
			{
				GameObject target = DisableWhenAllTasksComplete[i];
				if (target != null && target.activeSelf != active)
				{
					target.SetActive(active);
				}
			}
		}

		private bool onTasksLoaded(TaskServiceEvents.TasksLoaded evt)
		{
			updateAllTasksCompleteObjects();
			if (tweener.IsOpen)
			{
				refreshList();
			}
			return false;
		}

		private bool onTaskCompleted(TaskEvents.TaskCompleted evt)
		{
			updateAllTasksCompleteObjects();
			if (tweener.IsOpen && Service.IsSet<NotificationBreadcrumbController>() && !string.IsNullOrEmpty(BreadcrumbId))
			{
				Service.Get<NotificationBreadcrumbController>().RemoveBreadcrumb(BreadcrumbId);
			}
			return false;
		}

		private bool onTaskUpdated(TaskEvents.TaskUpdated evt)
		{
			updateAllTasksCompleteObjects();
			DailyChallengesListItem listItem;
			if (tweener.IsOpen && evt.Task != null && listItemsByTaskId.TryGetValue(evt.Task.Id, out listItem) && listItem != null)
			{
				listItem.Init(evt.Task);
			}
			return false;
		}

		private void updateClaimAvailableObjects()
		{
			if (DisableWhenClaimAvailable == null || DisableWhenClaimAvailable.Length == 0 || !Service.IsSet<TaskService>() || !Service.Get<TaskService>().HasLoadedTasks)
			{
				return;
			}
			TaskService taskService = Service.Get<TaskService>();
			TaskDefinition catalogDefinition = taskService.ClothingCatalogChallenge;
			bool claimAvailable = false;
			foreach (ClubPenguin.Task.Task task in taskService.Tasks)
			{
				if (themesResolved && !hasCatalogTheme && catalogDefinition != null && task.Definition == catalogDefinition)
				{
					continue;
				}
				if (task.IsComplete && !task.IsRewardClaimed)
				{
					claimAvailable = true;
					break;
				}
			}
			bool active = !claimAvailable;
			for (int i = 0; i < DisableWhenClaimAvailable.Length; i++)
			{
				GameObject target = DisableWhenClaimAvailable[i];
				if (target != null && target.activeSelf != active)
				{
					target.SetActive(active);
				}
			}
		}

		private bool onTaskRewardClaimed(TaskEvents.TaskRewardClaimed evt)
		{
			updateClaimAvailableObjects();
			if (tweener.IsOpen)
			{
				refreshCompletionTask();
			}
			return false;
		}

		private bool onThemesRetrieved(CatalogServiceProxyEvents.ChallengesReponse evt)
		{
			themesResolved = true;
			hasCatalogTheme = evt.Themes != null && evt.Themes.Count > 0;
			if (hasCatalogTheme)
			{
				applyCatalogTheme(evt.Themes[0]);
			}
			updateAllTasksCompleteObjects();
			return false;
		}

		private void applyCatalogTheme(CurrentThemeData currentTheme)
		{
			if (!Service.IsSet<CatalogServiceProxy>() || !Service.IsSet<TaskService>())
			{
				return;
			}
			CatalogThemeDefinition theme = Service.Get<CatalogServiceProxy>().GetThemeByScheduelId(currentTheme.scheduledThemeChallengeId);
			TaskDefinition clothingCatalogChallenge = Service.Get<TaskService>().ClothingCatalogChallenge;
			if (theme == null || clothingCatalogChallenge == null)
			{
				hasCatalogTheme = false;
				return;
			}
			clothingCatalogChallenge.Title = theme.Title;
			clothingCatalogChallenge.CompletionMessage = theme.CompleteMessage;
			clothingCatalogChallenge.Description = theme.Description;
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
