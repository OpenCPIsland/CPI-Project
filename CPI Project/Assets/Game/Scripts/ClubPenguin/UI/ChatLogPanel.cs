using ClubPenguin.Chat;
using ClubPenguin.Core;
using ClubPenguin.Net;
using Disney.Kelowna.Common;
using Disney.Kelowna.Common.DataModel;
using Disney.Kelowna.Common.SEDFSM;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.UI
{
	[AutoStaticsCleanup]
	public partial class ChatLogPanel : MonoBehaviour
	{
		[SerializeField]
		private Button toggleButton;

		[SerializeField]
		private GameObject panel;

		[SerializeField]
		private Animator panelAnimator;

		[SerializeField]
		private string openParameter = "IsOpen";

		[SerializeField]
		private string openState = "ToolTipOn";

		[SerializeField]
		private string closedState = "ToolTipOff";

		[SerializeField]
		private ScrollRect scrollRect;

		[SerializeField]
		private RectTransform content;

		[SerializeField]
		private GameObject entryTemplate;

		[SerializeField]
		private string nameTextName = "NameRow/NameText";

		[SerializeField]
		private string friendIconName = "NameRow/FriendIcon";

		[SerializeField]
		private string messageTextName = "MessageText";

		[SerializeField]
		private Color localNameColor = new Color(0.04705882f, 0.29803923f, 0.72156864f, 1f);

		[SerializeField]
		private Color remoteNameColor = new Color(0.09f, 0.25f, 0.6f, 1f);

		[SerializeField]
		private Button quickChatButton;

		[SerializeField]
		private Button quickEmoteButton;

		[SerializeField]
		private string chatPanelStateMachine = "ChatScreenPanel";

		[SerializeField]
		private string chatPanelInstantState = "Instant";

		[SerializeField]
		private string chatPanelEmoteState = "Emote";

		[SerializeField]
		private string chatPanelNoneEvent = "none";

		[SerializeField]
		private string closeChatTarget = "Root";

		[SerializeField]
		private string closeChatEvent = "chat_close";

		[SerializeField]
		private OnOffSpriteSelector toggleSprite;

		[SerializeField]
		private string matchSizeTargetName = "ChatInstantContent";

		[SerializeField]
		private string pointerName = "Pointer";

		[SerializeField]
		private string menuPointerName = "ArrowImage";

		[SerializeField]
		[Range(0.1f, 1f)]
		private float matchWidthScale = 0.5f;

		[SerializeField]
		private string chatPanelInstantEvent = "instant";

		[SerializeField]
		private string chatPanelEmoteEvent = "emote";

		[SerializeField]
		private string inputBarStateMachine = "InputBarChat";

		[SerializeField]
		private string inputBarInstantState = "Instant";

		[SerializeField]
		private string inputBarEmoteState = "EmoteInstant";

		[SerializeField]
		private bool showInChatMenu;

		[SerializeField]
		private string chatMenuContainerName = "ChatInstantContent";

		[SerializeField]
		private string chatMenuContentName = "Content";

		[SerializeField]
		private string chatMenuBackgroundName = "BGImage";

		[SerializeField]
		private string openChatMenuTarget = "Root";

		[SerializeField]
		private string openChatMenuEvent = "chat_instant";

		private static bool pendingChatMenuOpen;

		[SerializeField]
		private string inputBarTypingState = "Default";

		[SerializeField]
		private string inputBarEmoteTypingState = "EmoteInput";

		[SerializeField]
		private string keyboardOpenEvent = "keyboardOpen";

		private bool buttonHiddenForTyping;

		private float raisedScrollAreaAmount;

		private bool openInChatMenu;

		private RectTransform chatMenuContent;

		private Transform originalPanelParent;

		private int originalPanelSiblingIndex;

		private Vector2 originalAnchorMin;

		private Vector2 originalAnchorMax;

		private Vector2 originalPivot;

		private Vector2 originalAnchoredPosition;

		private Vector2 originalSizeDelta;

		private RectTransform matchSizeTarget;

		private ChatBarController chatBarController;

		[SerializeField]
		private float localEchoWindow = 3f;

		private struct LogRecord
		{
			public readonly long SessionId;

			public readonly string Message;

			public readonly string DisplayName;

			public readonly bool IsLocal;

			public LogRecord(long sessionId, string message, string displayName, bool isLocal)
			{
				SessionId = sessionId;
				Message = message;
				DisplayName = displayName;
				IsLocal = isLocal;
			}
		}

		private static readonly List<LogRecord> sharedRecords = new List<LogRecord>();

		private static EventDispatcher sharedDispatcher;

		private static readonly List<KeyValuePair<string, float>> pendingLocalEchoes = new List<KeyValuePair<string, float>>();

		private static float sharedEchoWindow = 3f;

		private static event System.Action<LogRecord> recordAdded;

		[SerializeField]
		private string inputBarExitState = "Exit";

		private bool buttonsHiddenForExit;

		private static int activeTypingBarCount;

		private bool isTypingBar;

		private bool countedAsTypingBar;

		private bool buttonsHiddenForTypingBar;

		private readonly List<Graphic> hiddenButtonGraphics = new List<Graphic>();

		private readonly List<GameObject> entries = new List<GameObject>();

		private StateMachineContext smc;

		private string lastChatPanelState;

		private CPDataEntityCollection dataEntityCollection;


		private bool isOpen;

		private bool settling;

		private bool stickToBottom = true;

		private void Awake()
		{
			if (entryTemplate != null)
			{
				entryTemplate.SetActive(false);
			}
			if (panelAnimator != null)
			{
				panelAnimator.fireEvents = false;
			}
			if (panel != null)
			{
				panel.SetActive(false);
			}
			if (toggleButton != null)
			{
				toggleButton.onClick.AddListener(togglePanel);
			}
			if (quickChatButton != null)
			{
				quickChatButton.onClick.AddListener(onQuickChatClicked);
			}
			if (quickEmoteButton != null)
			{
				quickEmoteButton.onClick.AddListener(onQuickEmoteClicked);
			}
		}

		private void Start()
		{
			dataEntityCollection = Service.Get<CPDataEntityCollection>();
			ensureSharedLog(dataEntityCollection, localEchoWindow);
			for (int i = 0; i < sharedRecords.Count; i++)
			{
				addEntry(sharedRecords[i]);
			}
			recordAdded += onRecordAdded;
		}

		private static void ensureSharedLog(CPDataEntityCollection collection, float echoWindow)
		{
			sharedEchoWindow = echoWindow;
			EventDispatcher dispatcher = Service.Get<EventDispatcher>();
			if (dispatcher == null || dispatcher == sharedDispatcher)
			{
				return;
			}
			if (sharedDispatcher != null)
			{
				sharedDispatcher.RemoveListener<ChatServiceEvents.ChatMessageReceived>(onSharedMessageReceived);
			}
			sharedDispatcher = dispatcher;
			sharedRecords.Clear();
			pendingLocalEchoes.Clear();
			ChatHistoryData history;
			if (collection != null && collection.TryGetComponent(collection.LocalPlayerHandle, out history) && history.MessageHistory != null)
			{
				var messages = history.MessageHistory;
				for (int i = 0; i < messages.Count; i++)
				{
					var message = messages[i];
					if (!isLoggable(message.Message))
					{
						continue;
					}
					bool isLocal = collection.IsLocalPlayer(message.PlayerId);
					if (isLocal && sharedRecords.Count > 0)
					{
						LogRecord previous = sharedRecords[sharedRecords.Count - 1];
						if (previous.IsLocal && previous.Message == message.Message)
						{
							continue;
						}
					}
					sharedRecords.Add(new LogRecord(message.PlayerId, message.Message, lookupDisplayName(collection, message.PlayerId), isLocal));
				}
			}
			dispatcher.AddListener<ChatServiceEvents.ChatMessageReceived>(onSharedMessageReceived);
		}

		private static bool onSharedMessageReceived(ChatServiceEvents.ChatMessageReceived evt)
		{
			if (!isLoggable(evt.Message))
			{
				return false;
			}
			CPDataEntityCollection collection = Service.Get<CPDataEntityCollection>();
			bool isLocal = collection != null && collection.IsLocalPlayer(evt.SessionId);
			if (isLocal)
			{
				float now = Time.unscaledTime;
				pendingLocalEchoes.RemoveAll((KeyValuePair<string, float> pending) => now - pending.Value > sharedEchoWindow);
				if (ChatService.DispatchingVerifiedMessage)
				{
					pendingLocalEchoes.Add(new KeyValuePair<string, float>(evt.Message, now));
				}
				else
				{
					int echoIndex = pendingLocalEchoes.FindIndex((KeyValuePair<string, float> pending) => pending.Key == evt.Message);
					if (echoIndex >= 0)
					{
						pendingLocalEchoes.RemoveAt(echoIndex);
						return false;
					}
				}
			}
			LogRecord record = new LogRecord(evt.SessionId, evt.Message, lookupDisplayName(collection, evt.SessionId), isLocal);
			sharedRecords.Add(record);
			if (recordAdded != null)
			{
				recordAdded(record);
			}
			return false;
		}

		private static bool isLoggable(string message)
		{
			if (string.IsNullOrEmpty(message) || ChatMessageSender.IsHiddenAdminCommand(message))
			{
				return false;
			}
			if (message[0] == WorldSpeechBubble.SystemMessagePrefix)
			{
				return false;
			}
			string trimmed = message.TrimStart();
			return trimmed.Length > 0 && trimmed[0] != ':' && trimmed[0] != '/' && trimmed[0] != '!';
		}

		private static string lookupDisplayName(CPDataEntityCollection collection, long sessionId)
		{
			if (collection == null)
			{
				return string.Empty;
			}
			DataEntityHandle handle = collection.FindEntity<SessionIdData, long>(sessionId);
			DisplayNameData displayName;
			if (!handle.IsNull && collection.TryGetComponent(handle, out displayName) && displayName != null)
			{
				return displayName.DisplayName;
			}
			return string.Empty;
		}

		private void LateUpdate()
		{
			string state = getChatPanelState();
			if (isOpen && openInChatMenu)
			{
				if (state != lastChatPanelState)
				{
					setOpen(false);
				}
			}
			else if (isOpen && isChatMenuState(state) && !isChatMenuState(lastChatPanelState))
			{
				setOpen(false);
			}
			if (showInChatMenu && isTypingBar && pendingChatMenuOpen && !isOpen && isChatMenuState(state))
			{
				pendingChatMenuOpen = false;
				openInsideChatMenu();
			}
			lastChatPanelState = state;
			updateTypingVisibility();
			syncQuickButtonSprites(state);
			updateExitVisibility();
		}

		private void OnEnable()
		{
			restorePanelParent();
			isTypingBar = GetComponentInParent<ChatBarController>(true) != null;
			if (isTypingBar && !countedAsTypingBar)
			{
				countedAsTypingBar = true;
				activeTypingBarCount++;
			}
		}

		private void updateTypingBarOverlap()
		{
			if (isTypingBar)
			{
				return;
			}
			bool hide = activeTypingBarCount > 0;
			if (hide == buttonsHiddenForTypingBar)
			{
				return;
			}
			buttonsHiddenForTypingBar = hide;
			if (hide && isOpen)
			{
				setOpen(false);
			}
			if (hide)
			{
				hideButtonGraphics(toggleButton);
				hideButtonGraphics(quickChatButton);
				hideButtonGraphics(quickEmoteButton);
			}
			else
			{
				for (int i = 0; i < hiddenButtonGraphics.Count; i++)
				{
					if (hiddenButtonGraphics[i] != null)
					{
						hiddenButtonGraphics[i].enabled = true;
					}
				}
				hiddenButtonGraphics.Clear();
			}
		}

		private void hideButtonGraphics(Button button)
		{
			if (button == null)
			{
				return;
			}
			Graphic[] graphics = button.GetComponentsInChildren<Graphic>();
			for (int i = 0; i < graphics.Length; i++)
			{
				if (graphics[i].enabled)
				{
					graphics[i].enabled = false;
					hiddenButtonGraphics.Add(graphics[i]);
				}
			}
		}

		private void updateTypingVisibility()
		{
			if (!showInChatMenu || !isTypingBar || toggleButton == null)
			{
				return;
			}
			if (chatBarController == null)
			{
				chatBarController = GetComponentInParent<ChatBarController>();
			}
			string inputState = chatBarController != null ? chatBarController.CurrentState.ToString() : getInputBarState();
			if ((inputState == inputBarInstantState || inputState == inputBarEmoteState) && isInputFieldSelected())
			{
				sendEvent(inputBarStateMachine, keyboardOpenEvent);
				return;
			}
			bool typing = inputState == inputBarTypingState || inputState == inputBarEmoteTypingState;
			if (typing == buttonHiddenForTyping)
			{
				return;
			}
			buttonHiddenForTyping = typing;
			if (typing && isOpen)
			{
				setOpen(false);
			}
			LayoutElement layoutElement = toggleButton.GetComponent<LayoutElement>();
			if (layoutElement != null)
			{
				layoutElement.ignoreLayout = typing;
			}
			Graphic[] graphics = toggleButton.GetComponentsInChildren<Graphic>(true);
			for (int i = 0; i < graphics.Length; i++)
			{
				graphics[i].enabled = !typing;
			}
			toggleButton.interactable = !typing;
		}

		private void sendOnEnterKey()
		{
			if (!showInChatMenu || !isTypingBar || chatBarController == null || chatBarController.InputBarField == null)
			{
				return;
			}
			Keyboard keyboard = Keyboard.current;
			if (keyboard == null || (!keyboard.enterKey.wasPressedThisFrame && !keyboard.numpadEnterKey.wasPressedThisFrame))
			{
				return;
			}
			string state = chatBarController.CurrentState.ToString();
			if (state != inputBarTypingState && state != inputBarEmoteTypingState)
			{
				return;
			}
			string text = chatBarController.InputBarField.Text;
			if (string.IsNullOrEmpty(text) || text.Trim().Length == 0)
			{
				return;
			}
			chatBarController.OnSendButtonClicked();
		}

		private bool isInputFieldSelected()
		{
			if (chatBarController == null || chatBarController.InputBarField == null || EventSystem.current == null)
			{
				return false;
			}
			GameObject selected = EventSystem.current.currentSelectedGameObject;
			return selected != null && selected.transform.IsChildOf(chatBarController.InputBarField.transform);
		}

		private void updateExitVisibility()
		{
			updateTypingBarOverlap();
			if (chatBarController == null)
			{
				return;
			}
			bool exiting = getInputBarState() == inputBarExitState;
			if (exiting == buttonsHiddenForExit)
			{
				return;
			}
			buttonsHiddenForExit = exiting;
			if (exiting && isOpen)
			{
				setOpen(false);
			}
		}


		private void syncQuickButtonSprites(string state)
		{
			if (chatBarController == null)
			{
				chatBarController = GetComponentInParent<ChatBarController>();
				if (chatBarController == null)
				{
					return;
				}
			}
			bool instantOn = state == chatPanelInstantState && !(isOpen && openInChatMenu);
			bool emoteOn = state == chatPanelEmoteState && !(isOpen && openInChatMenu);
			if (chatBarController.InstantButton != null && chatBarController.InstantButton.IsOn != instantOn)
			{
				chatBarController.InstantButton.IsOn = instantOn;
			}
			if (chatBarController.EmoteButton != null && chatBarController.EmoteButton.IsOn != emoteOn)
			{
				chatBarController.EmoteButton.IsOn = emoteOn;
			}
		}

		private string getInputBarState()
		{
			StateMachineContext context = getStateMachineContext();
			if (context == null || !context.ContainsStateMachine(inputBarStateMachine))
			{
				return null;
			}
			return context.GetStateMachineState(inputBarStateMachine);
		}

		private IEnumerator reopenChatMenuNextFrame(string eventName)
		{
			yield return null;
			if (!isChatMenuState(getChatPanelState()))
			{
				sendEvent(chatPanelStateMachine, eventName);
			}
		}

		private void Update()
		{
			sendOnEnterKey();
			closeOnOutsidePress();
			deactivateWhenClosed();
			settleScroll();
		}

		private void OnDisable()
		{
			if (countedAsTypingBar)
			{
				countedAsTypingBar = false;
				activeTypingBarCount--;
			}
			isOpen = false;
			settling = false;
			if (panel != null)
			{
				panel.SetActive(false);
			}
		}

		private void OnDestroy()
		{
			recordAdded -= onRecordAdded;
			if (panel != null && openInChatMenu && panel.transform.parent != originalPanelParent)
			{
				Destroy(panel);
			}
			if (toggleButton != null)
			{
				toggleButton.onClick.RemoveListener(togglePanel);
			}
			if (quickChatButton != null)
			{
				quickChatButton.onClick.RemoveListener(onQuickChatClicked);
			}
			if (quickEmoteButton != null)
			{
				quickEmoteButton.onClick.RemoveListener(onQuickEmoteClicked);
			}
		}

		private StateMachineContext getStateMachineContext()
		{
			if (smc == null)
			{
				smc = GetComponentInParent<StateMachineContext>();
			}
			return smc;
		}

		private string getChatPanelState()
		{
			StateMachineContext context = getStateMachineContext();
			if (context == null || !context.ContainsStateMachine(chatPanelStateMachine))
			{
				return null;
			}
			return context.GetStateMachineState(chatPanelStateMachine);
		}

		private bool isChatMenuState(string state)
		{
			return state == chatPanelInstantState || state == chatPanelEmoteState;
		}

		private void sendEvent(string target, string eventName)
		{
			StateMachineContext context = getStateMachineContext();
			if (context != null && context.ContainsStateMachine(target))
			{
				context.SendEvent(new ExternalEvent(target, eventName));
			}
		}

		private void onQuickChatClicked()
		{
			if (isOpen && openInChatMenu)
			{
				if (lastChatPanelState == chatPanelInstantState)
				{
					setOpen(false);
				}
				return;
			}
			if (lastChatPanelState == chatPanelInstantState)
			{
				StartCoroutine(sendEventNextFrame(closeChatTarget, closeChatEvent));
			}
			else if (!isChatMenuState(lastChatPanelState) && getInputBarState() == inputBarInstantState)
			{
				StartCoroutine(reopenChatMenuNextFrame(chatPanelInstantEvent));
			}
		}

		private void onQuickEmoteClicked()
		{
			if (isOpen && openInChatMenu)
			{
				if (lastChatPanelState == chatPanelEmoteState)
				{
					setOpen(false);
				}
				return;
			}
			if (lastChatPanelState == chatPanelEmoteState)
			{
				StartCoroutine(sendEventNextFrame(closeChatTarget, closeChatEvent));
			}
			else if (!isChatMenuState(lastChatPanelState) && getInputBarState() == inputBarEmoteState)
			{
				StartCoroutine(reopenChatMenuNextFrame(chatPanelEmoteEvent));
			}
		}

		private IEnumerator sendEventNextFrame(string target, string eventName)
		{
			yield return null;
			sendEvent(chatPanelStateMachine, chatPanelNoneEvent);
			sendEvent(target, eventName);
			clearSelection();
		}

		private void clearSelection()
		{
			EventSystem eventSystem = EventSystem.current;
			if (eventSystem == null)
			{
				return;
			}
			GameObject selected = eventSystem.currentSelectedGameObject;
			if (selected == null)
			{
				return;
			}
			if ((quickChatButton != null && selected == quickChatButton.gameObject) || (quickEmoteButton != null && selected == quickEmoteButton.gameObject) || (toggleButton != null && selected == toggleButton.gameObject))
			{
				eventSystem.SetSelectedGameObject(null);
			}
		}

		private void onRecordAdded(LogRecord record)
		{
			bool wasAtBottom = isAtBottom();
			addEntry(record);
			if (isOpen && !settling && wasAtBottom)
			{
				StartCoroutine(scrollToBottomNextFrame());
			}
		}

		private void addEntry(LogRecord record)
		{
			long sessionId = record.SessionId;
			string message = record.Message;
			if (entryTemplate == null || content == null || string.IsNullOrEmpty(message))
			{
				return;
			}
			GameObject entry = Object.Instantiate(entryTemplate, content, false);
			entry.SetActive(true);
			entries.Add(entry);
			bool isLocal = record.IsLocal;
			Text nameText = findText(entry, nameTextName);
			if (nameText != null)
			{
				nameText.text = string.IsNullOrEmpty(record.DisplayName) ? lookupDisplayName(dataEntityCollection, sessionId) : record.DisplayName;
				nameText.color = isLocal ? localNameColor : remoteNameColor;
				Button nameButton = nameText.GetComponent<Button>();
				if (nameButton != null)
				{
					nameButton.onClick.RemoveAllListeners();
					nameButton.interactable = true;
					long senderId = sessionId;
					string senderName = nameText.text;
					bool senderIsLocal = isLocal;
					nameButton.onClick.AddListener(delegate
					{
						openPlayerCard(senderId, senderName, senderIsLocal);
					});
				}
			}
			Transform friendIcon = entry.transform.Find(friendIconName);
			if (friendIcon != null)
			{
				friendIcon.gameObject.SetActive(!isLocal && isFriend(sessionId, (nameText != null) ? nameText.text : record.DisplayName));
			}
			Text messageText = findText(entry, messageTextName);
			if (messageText != null)
			{
				messageText.text = message;
			}
		}

		private DataEntityHandle findSender(long sessionId, string displayName)
		{
			DataEntityHandle handle = dataEntityCollection.FindEntity<SessionIdData, long>(sessionId);
			if (handle.IsNull && !string.IsNullOrEmpty(displayName))
			{
				handle = dataEntityCollection.FindEntity<DisplayNameData, string>(displayName);
			}
			return handle;
		}

		private void openPlayerCard(long sessionId, string displayName, bool isLocal)
		{
			if (dataEntityCollection == null)
			{
				return;
			}
			DataEntityHandle handle = isLocal ? dataEntityCollection.LocalPlayerHandle : findSender(sessionId, displayName);
			if (handle.IsNull)
			{
				return;
			}
			setOpen(false);
			new OpenPlayerCardCommand(handle).Execute();
		}

		private static Text findText(GameObject entry, string childName)
		{
			Transform child = entry.transform.Find(childName);
			return (child != null) ? child.GetComponent<Text>() : null;
		}

		private bool isFriend(long sessionId, string displayName)
		{
			if (dataEntityCollection == null)
			{
				return false;
			}
			DataEntityHandle handle = findSender(sessionId, displayName);
			if (handle.IsNull)
			{
				return false;
			}
			List<DataEntityHandle> friendsList = FriendsDataModelService.FriendsList;
			if (friendsList == null)
			{
				return false;
			}
			for (int i = 0; i < friendsList.Count; i++)
			{
				if (friendsList[i] == handle)
				{
					return true;
				}
			}
			return false;
		}

		private void togglePanel()
		{
			if (!showInChatMenu)
			{
				setOpen(!isOpen);
				return;
			}
			if (isOpen)
			{
				setOpen(false);
				sendEvent(chatPanelStateMachine, chatPanelNoneEvent);
				return;
			}
			if (isTypingBar && isChatMenuState(lastChatPanelState))
			{
				openInsideChatMenu();
				return;
			}
			pendingChatMenuOpen = true;
			if (isTypingBar)
			{
				sendEvent(chatPanelStateMachine, chatPanelInstantEvent);
			}
			else
			{
				sendEvent(openChatMenuTarget, openChatMenuEvent);
			}
		}

		private RectTransform findChatMenuContent()
		{
			if (chatMenuContent != null)
			{
				return chatMenuContent;
			}
			RectTransform[] rects = FindObjectsByType<RectTransform>(FindObjectsInactive.Include);
			for (int i = 0; i < rects.Length; i++)
			{
				if (rects[i].name == chatMenuContentName && rects[i].parent != null && rects[i].parent.name == chatMenuContainerName && rects[i].gameObject.scene.IsValid())
				{
					chatMenuContent = rects[i];
					break;
				}
			}
			return chatMenuContent;
		}

		private void openInsideChatMenu()
		{
			RectTransform content = findChatMenuContent();
			RectTransform panelRect = panel != null ? panel.transform as RectTransform : null;
			if (content == null || panelRect == null)
			{
				return;
			}
			if (!openInChatMenu)
			{
				originalPanelParent = panelRect.parent;
				originalPanelSiblingIndex = panelRect.GetSiblingIndex();
				originalAnchorMin = panelRect.anchorMin;
				originalAnchorMax = panelRect.anchorMax;
				originalPivot = panelRect.pivot;
				originalAnchoredPosition = panelRect.anchoredPosition;
				originalSizeDelta = panelRect.sizeDelta;
			}
			openInChatMenu = true;
			panelRect.SetParent(content, false);
			panelRect.SetAsLastSibling();
			panelRect.anchorMin = Vector2.zero;
			panelRect.anchorMax = Vector2.one;
			panelRect.pivot = new Vector2(0.5f, 0.5f);
			panelRect.anchoredPosition = Vector2.zero;
			panelRect.sizeDelta = Vector2.zero;
			panelRect.localScale = Vector3.one;
			fitToChatMenuBackground(content, panelRect);
			Transform pointer = panel.transform.Find(pointerName);
			if (pointer != null)
			{
				pointer.gameObject.SetActive(false);
			}
			setOpen(true);
		}

		private void fitToChatMenuBackground(RectTransform content, RectTransform panelRect)
		{
			if (content.parent == null || string.IsNullOrEmpty(chatMenuBackgroundName))
			{
				return;
			}
			RectTransform background = content.parent.Find(chatMenuBackgroundName) as RectTransform;
			if (background == null)
			{
				return;
			}
			Canvas.ForceUpdateCanvases();
			Vector3[] corners = new Vector3[4];
			background.GetWorldCorners(corners);
			Vector2 min = content.InverseTransformPoint(corners[0]);
			Vector2 max = content.InverseTransformPoint(corners[2]);
			Canvas canvas = content.GetComponentInParent<Canvas>();
			if (canvas != null && canvas.rootCanvas != null)
			{
				Vector3[] canvasCorners = new Vector3[4];
				(canvas.rootCanvas.transform as RectTransform).GetWorldCorners(canvasCorners);
				min.y = Mathf.Min(min.y, content.InverseTransformPoint(canvasCorners[0]).y);
			}
			Rect rect = content.rect;
			if (max.x - min.x < 1f || max.y - min.y < 1f)
			{
				return;
			}
			panelRect.offsetMin = min - rect.min;
			panelRect.offsetMax = max - rect.max;
			raiseScrollArea(Mathf.Max(0f, rect.min.y - min.y));
		}

		private void raiseScrollArea(float amount)
		{
			restoreScrollArea();
			if (amount <= 0f)
			{
				return;
			}
			raisedScrollAreaAmount = amount;
			raiseRect(scrollRect != null ? scrollRect.viewport : null, amount);
			raiseRect(scrollRect != null && scrollRect.verticalScrollbar != null ? scrollRect.verticalScrollbar.transform as RectTransform : null, amount);
		}

		private void restoreScrollArea()
		{
			if (raisedScrollAreaAmount <= 0f)
			{
				return;
			}
			raiseRect(scrollRect != null ? scrollRect.viewport : null, -raisedScrollAreaAmount);
			raiseRect(scrollRect != null && scrollRect.verticalScrollbar != null ? scrollRect.verticalScrollbar.transform as RectTransform : null, -raisedScrollAreaAmount);
			raisedScrollAreaAmount = 0f;
		}

		private static void raiseRect(RectTransform rect, float amount)
		{
			if (rect == null)
			{
				return;
			}
			Vector2 offsetMin = rect.offsetMin;
			offsetMin.y += amount;
			rect.offsetMin = offsetMin;
		}

		private void restorePanelParent()
		{
			if (!openInChatMenu || panel == null)
			{
				return;
			}
			openInChatMenu = false;
			restoreScrollArea();
			RectTransform panelRect = panel.transform as RectTransform;
			if (originalPanelParent != null)
			{
				panelRect.SetParent(originalPanelParent, false);
				panelRect.SetSiblingIndex(originalPanelSiblingIndex);
			}
			panelRect.anchorMin = originalAnchorMin;
			panelRect.anchorMax = originalAnchorMax;
			panelRect.pivot = originalPivot;
			panelRect.anchoredPosition = originalAnchoredPosition;
			panelRect.sizeDelta = originalSizeDelta;
			Transform pointer = panel.transform.Find(pointerName);
			if (pointer != null)
			{
				pointer.gameObject.SetActive(true);
			}
		}

		private RectTransform findMatchSizeTarget()
		{
			if (matchSizeTarget != null || string.IsNullOrEmpty(matchSizeTargetName))
			{
				return matchSizeTarget;
			}
			RectTransform[] rects = FindObjectsByType<RectTransform>(FindObjectsInactive.Include);
			for (int i = 0; i < rects.Length; i++)
			{
				if (rects[i].name == matchSizeTargetName && rects[i].gameObject.scene.IsValid())
				{
					matchSizeTarget = rects[i];
					break;
				}
			}
			return matchSizeTarget;
		}

		private void matchMenuSize()
		{
			RectTransform target = findMatchSizeTarget();
			RectTransform panelRect = panel.transform as RectTransform;
			if (target == null || panelRect == null)
			{
				return;
			}
			RectTransform parentRect = panelRect.parent as RectTransform;
			if (parentRect == null)
			{
				return;
			}
			Vector3[] corners = new Vector3[4];
			target.GetWorldCorners(corners);
			Vector2 min = parentRect.InverseTransformPoint(corners[0]);
			Vector2 max = parentRect.InverseTransformPoint(corners[2]);
			Vector2 size = max - min;
			if (size.x < 1f || size.y < 1f)
			{
				return;
			}
			size.x *= matchWidthScale;
			Vector2 pivot = panelRect.pivot;
			if (toggleButton != null)
			{
				Vector2 buttonLocal = parentRect.InverseTransformPoint(toggleButton.transform.position);
				pivot.x = Mathf.Clamp01((buttonLocal.x - min.x) / size.x);
			}
			panelRect.pivot = pivot;
			panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
			panelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
			Vector2 pivotLocal = min + Vector2.Scale(size, pivot);
			panelRect.localPosition = new Vector3(pivotLocal.x, pivotLocal.y, panelRect.localPosition.z);
			Transform pointer = panel.transform.Find(pointerName);
			matchPointerSize(target, pointer as RectTransform);
			if (pointer != null && toggleButton != null)
			{
				Vector3 pointerPosition = pointer.position;
				pointerPosition.x = toggleButton.transform.position.x;
				pointer.position = pointerPosition;
			}
		}

		private void matchPointerSize(RectTransform target, RectTransform pointer)
		{
			if (target == null || pointer == null || pointer.parent == null || string.IsNullOrEmpty(menuPointerName))
			{
				return;
			}
			RectTransform[] rects = target.GetComponentsInChildren<RectTransform>(true);
			for (int i = 0; i < rects.Length; i++)
			{
				if (rects[i].name != menuPointerName)
				{
					continue;
				}
				Vector3[] corners = new Vector3[4];
				rects[i].GetWorldCorners(corners);
				Vector3 width = pointer.parent.InverseTransformVector(corners[3] - corners[0]);
				Vector3 height = pointer.parent.InverseTransformVector(corners[1] - corners[0]);
				if (width.magnitude >= 1f && height.magnitude >= 1f)
				{
					pointer.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width.magnitude);
					pointer.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height.magnitude);
				}
				return;
			}
		}

		private void setOpen(bool open)
		{
			if (panel == null)
			{
				return;
			}
			isOpen = open;
			if (toggleSprite != null)
			{
				toggleSprite.IsOn = open;
			}
			if (open && !openInChatMenu && isChatMenuState(lastChatPanelState))
			{
				sendEvent(chatPanelStateMachine, chatPanelNoneEvent);
				clearSelection();
			}
			if (open)
			{
				if (!openInChatMenu)
				{
					matchMenuSize();
				}
				if (!panel.activeSelf)
				{
					panel.SetActive(true);
				}
				stickToBottom = true;
				settling = true;
				settleScroll();
			}
			else if (scrollRect != null)
			{
				scrollRect.StopMovement();
				scrollRect.enabled = false;
			}
			if (panelAnimator == null)
			{
				panel.SetActive(open);
				if (!open)
				{
					restorePanelParent();
				}
				return;
			}
			if (panel.activeInHierarchy)
			{
				panelAnimator.SetBool(openParameter, open);
			}
			else if (!open)
			{
				panel.SetActive(false);
			}
		}

		private void deactivateWhenClosed()
		{
			if (isOpen || panel == null || panelAnimator == null || !panel.activeSelf || panelAnimator.IsInTransition(0))
			{
				return;
			}
			if (panelAnimator.GetCurrentAnimatorStateInfo(0).IsName(closedState))
			{
				panel.SetActive(false);
			}
		}

		private void settleScroll()
		{
			if (!settling)
			{
				return;
			}
			if (!isOpen)
			{
				settling = false;
				return;
			}
			bool settled = panelAnimator == null || (!panelAnimator.IsInTransition(0) && panelAnimator.GetCurrentAnimatorStateInfo(0).IsName(openState));
			if (scrollRect != null)
			{
				scrollRect.enabled = settled;
			}
			if (stickToBottom)
			{
				pinContentToBottom();
				if (settled && scrollRect != null)
				{
					scrollRect.StopMovement();
					scrollRect.verticalNormalizedPosition = 0f;
				}
			}
			if (settled)
			{
				settling = false;
			}
		}

		private void pinContentToBottom()
		{
			if (content == null || scrollRect == null)
			{
				return;
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			RectTransform viewport = (scrollRect.viewport != null) ? scrollRect.viewport : (RectTransform)scrollRect.transform;
			float overflow = Mathf.Max(0f, content.rect.height - viewport.rect.height);
			content.anchoredPosition = new Vector2(content.anchoredPosition.x, overflow);
		}

		private bool isAtBottom()
		{
			if (scrollRect == null || content == null)
			{
				return true;
			}
			RectTransform viewport = (scrollRect.viewport != null) ? scrollRect.viewport : (RectTransform)scrollRect.transform;
			float overflow = content.rect.height - viewport.rect.height;
			return overflow <= 0f || content.anchoredPosition.y >= overflow - 10f;
		}

		private IEnumerator scrollToBottomNextFrame()
		{
			yield return null;
			if (isOpen && !settling)
			{
				pinContentToBottom();
				if (scrollRect != null)
				{
					scrollRect.StopMovement();
					scrollRect.verticalNormalizedPosition = 0f;
				}
			}
		}

		private void closeOnOutsidePress()
		{
			if (!isOpen || panel == null || openInChatMenu)
			{
				return;
			}
			Vector2 position;
			if (!tryGetPressPosition(out position))
			{
				return;
			}
			if (isPointerOver(panel.transform as RectTransform, position) || (toggleButton != null && isPointerOver(toggleButton.transform as RectTransform, position)))
			{
				return;
			}
			setOpen(false);
		}

		private static bool tryGetPressPosition(out Vector2 position)
		{
			position = Vector2.zero;
			if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
			{
				position = Mouse.current.position.ReadValue();
				return true;
			}
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
			{
				position = Touchscreen.current.primaryTouch.position.ReadValue();
				return true;
			}
			return false;
		}

		private static bool isPointerOver(RectTransform rect, Vector2 position)
		{
			if (rect == null)
			{
				return false;
			}
			Canvas canvas = rect.GetComponentInParent<Canvas>();
			Camera eventCamera = null;
			if (canvas != null && canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				eventCamera = canvas.rootCanvas.worldCamera;
			}
			return RectTransformUtility.RectangleContainsScreenPoint(rect, position, eventCamera);
		}
	}
}
