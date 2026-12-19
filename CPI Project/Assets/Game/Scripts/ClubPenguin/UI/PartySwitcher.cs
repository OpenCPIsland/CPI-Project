using System.Collections.Generic;
using ClubPenguin.Accessibility;
using DevonLocalization.Core;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PartySwitcher : MonoBehaviour
	{
		private const string AUTOMATIC_KEY = "automatic";

		private const string EVERGREEN_KEY = "evergreen";

		private const string AUTOMATIC_NAME_TOKEN = "GlobalUI.Settings.PartySwitcher.Automatic";

		private const string AUTOMATIC_DESCRIPTION_TOKEN = "GlobalUI.Settings.PartySwitcher.Automatic.Description";

		private const string EVERGREEN_NAME_TOKEN = "GlobalUI.Settings.PartySwitcher.Evergreen";

		private const string EVERGREEN_DESCRIPTION_TOKEN = "GlobalUI.Settings.PartySwitcher.Evergreen.Description";

		private const string SOURCE_TOKEN_PREFIX = "GlobalUI.Settings.PartySwitcher.Source.";

		private const string LOCKED_LAN_TOKEN = "GlobalUI.Settings.PartySwitcher.LockedLan";

		private const string LOCKED_SERVER_TOKEN = "GlobalUI.Settings.PartySwitcher.LockedServer";

		public TMP_Text CurrentPartyText;

		public TMP_Text CurrentPartySourceText;

		public TMP_Text CurrentPartyTitle;

		public LayoutElement CurrentPartyTitleLayout;

		public LayoutElement IconLayout;

		public RectTransform RowContainer;

		public PartySwitcherRow RowTemplate;

		public ToggleGroup Group;

		public GameObject LockedBanner;

		public TMP_Text LockedBannerText;

		public Color ColorOne = new Color32(0x71, 0xC3, 0xFF, 0xFF);

		public Color ColorTwo = new Color32(0x9C, 0xD5, 0xFF, 0xFF);

		private readonly List<PartySwitcherRow> rows = new List<PartySwitcherRow>();

		private AnnualEventsController3000 controller;

		private bool refreshing;

		private string measuredTitle;

		private sealed class ScaledText
		{
			public TMP_Text Text;

			public float Size;

			public float Min;

			public float Max;
		}

		private readonly List<ScaledText> scaledTexts = new List<ScaledText>();

		private bool textsCollected;

		private float baseIconWidth;

		private float baseIconHeight;

		private float accessibilityScale = 1f;

		private void OnEnable()
		{
			controller = AnnualEventsController3000.Instance;
			if (RowTemplate != null)
			{
				RowTemplate.gameObject.SetActive(false);
			}
			if (controller != null)
			{
				controller.PartyChanged += onPartyChanged;
			}
			collectScaledElements();
			accessibilityScale = Mathf.Clamp(PlayerPrefs.GetFloat(getPlatformKey(AccessibilityConstants.SCALE_PLAYERPREFS_KEY), AccessibilityConstants.SCALE_MEDIUM), AccessibilityConstants.SCALE_SMALL, AccessibilityConstants.SCALE_LARGE);
			if (Service.IsSet<EventDispatcher>())
			{
				Service.Get<EventDispatcher>().AddListener<AccessibilityEvents.AccessibilityScaleUpdated>(onAccessibilityScaleUpdated);
			}
			buildRows();
			applyScale();
			refresh();
		}

		private void OnDisable()
		{
			if (controller != null)
			{
				controller.PartyChanged -= onPartyChanged;
			}
			if (Service.IsSet<EventDispatcher>())
			{
				Service.Get<EventDispatcher>().RemoveListener<AccessibilityEvents.AccessibilityScaleUpdated>(onAccessibilityScaleUpdated);
			}
		}

		private void LateUpdate()
		{
			if (CurrentPartyTitle != null && CurrentPartyTitleLayout != null && CurrentPartyTitle.text != measuredTitle)
			{
				measuredTitle = CurrentPartyTitle.text;
				CurrentPartyTitleLayout.minWidth = CurrentPartyTitle.preferredWidth;
			}
		}

		private bool onAccessibilityScaleUpdated(AccessibilityEvents.AccessibilityScaleUpdated evt)
		{
			accessibilityScale = Mathf.Clamp(evt.Scale, AccessibilityConstants.SCALE_SMALL, AccessibilityConstants.SCALE_LARGE);
			applyScale();
			return false;
		}

		private void collectScaledElements()
		{
			if (textsCollected)
			{
				return;
			}
			textsCollected = true;
			TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
			for (int i = 0; i < texts.Length; i++)
			{
				if (RowTemplate != null && texts[i].transform.IsChildOf(RowTemplate.transform))
				{
					continue;
				}
				scaledTexts.Add(new ScaledText
				{
					Text = texts[i],
					Size = texts[i].fontSize,
					Min = texts[i].fontSizeMin,
					Max = texts[i].fontSizeMax
				});
			}
			if (IconLayout != null)
			{
				baseIconWidth = IconLayout.preferredWidth;
				baseIconHeight = IconLayout.preferredHeight;
			}
		}

		private void applyScale()
		{
			for (int i = 0; i < scaledTexts.Count; i++)
			{
				ScaledText scaled = scaledTexts[i];
				if (scaled.Text == null)
				{
					continue;
				}
				if (scaled.Text.enableAutoSizing)
				{
					scaled.Text.fontSizeMin = scaled.Min * accessibilityScale;
					scaled.Text.fontSizeMax = scaled.Max * accessibilityScale;
				}
				scaled.Text.fontSize = scaled.Size * accessibilityScale;
			}
			if (IconLayout != null && baseIconWidth > 0f)
			{
				IconLayout.minWidth = baseIconWidth * accessibilityScale;
				IconLayout.preferredWidth = baseIconWidth * accessibilityScale;
				IconLayout.minHeight = baseIconHeight * accessibilityScale;
				IconLayout.preferredHeight = baseIconHeight * accessibilityScale;
			}
			for (int i = 0; i < rows.Count; i++)
			{
				if (rows[i] != null)
				{
					rows[i].ApplyScale(accessibilityScale);
				}
			}
			measuredTitle = null;
			if (RowContainer != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(RowContainer);
			}
		}

		private static string getPlatformKey(string key)
		{
#if UNITY_STANDALONE_LINUX || UNITY_EDITOR_LINUX
			if (Application.isEditor)
			{
				return "Editor_" + key;
			}
#endif
			return key;
		}

		private void onPartyChanged()
		{
			refresh();
		}

		private void buildRows()
		{
			for (int i = 0; i < rows.Count; i++)
			{
				if (rows[i] != null)
				{
					Destroy(rows[i].gameObject);
				}
			}
			rows.Clear();
			if (RowTemplate == null)
			{
				return;
			}
			addRow(AUTOMATIC_KEY, translate(AUTOMATIC_NAME_TOKEN), AUTOMATIC_DESCRIPTION_TOKEN);
			addRow(EVERGREEN_KEY, translate(EVERGREEN_NAME_TOKEN), EVERGREEN_DESCRIPTION_TOKEN);
			if (controller == null || controller.events == null)
			{
				return;
			}
			foreach (AnnualEventsController3000.EventInfo eventInfo in controller.events)
			{
				if (eventInfo == null)
				{
					continue;
				}
				string key = controller.GetEventKey(eventInfo);
				if (string.IsNullOrEmpty(eventInfo.eventID) && string.IsNullOrEmpty(eventInfo.eventName))
				{
					continue;
				}
				addRow(key, getPartyName(eventInfo), null);
			}
		}

		private void addRow(string key, string displayName, string descriptionToken)
		{
			Transform parent = (RowContainer != null) ? RowContainer : RowTemplate.transform.parent;
			PartySwitcherRow row = Instantiate(RowTemplate, parent, false);
			row.gameObject.SetActive(true);
			row.Setup(key, displayName, descriptionToken);
			row.ApplyScale(accessibilityScale);
			row.SetColor((rows.Count % 2 == 0) ? ColorTwo : ColorOne);
			if (row.Toggle != null)
			{
				row.Toggle.group = Group;
				row.Toggle.onValueChanged.AddListener(delegate(bool isOn)
				{
					onRowToggled(row, isOn);
				});
			}
			rows.Add(row);
		}

		private void refresh()
		{
			refreshing = true;
			bool locked = controller == null || controller.IsPartySwitchLocked;
			string selectedKey = getSelectedKey(locked);
			if (Group != null)
			{
				Group.allowSwitchOff = true;
			}
			for (int i = 0; i < rows.Count; i++)
			{
				PartySwitcherRow row = rows[i];
				if (row.Toggle == null)
				{
					continue;
				}
				row.Toggle.SetIsOnWithoutNotify(row.PartyKey == selectedKey);
				row.Toggle.interactable = !locked;
				row.UpdateToggleText();
			}
			if (CurrentPartyText != null)
			{
				CurrentPartyText.text = getActivePartyNames();
			}
			if (CurrentPartySourceText != null)
			{
				string source = "Manual";
				string origin = string.Empty;
				if (controller != null)
				{
					if (controller.IsEffectiveAutomatic)
					{
						source = (controller.ActiveParties.Count > 0) ? "Scheduled" : "NoneScheduled";
					}
					else if (controller.ActiveParties.Count == 0)
					{
						source = "Off";
					}
					if (controller.IsLanPartyActive)
					{
						origin = "Lan.";
					}
					else if (controller.ServerControlsParties)
					{
						origin = "Server.";
					}
				}
				CurrentPartySourceText.text = translate(SOURCE_TOKEN_PREFIX + origin + source);
			}
			if (LockedBanner != null)
			{
				LockedBanner.SetActive(locked && controller != null);
			}
			if (LockedBannerText != null && controller != null)
			{
				LockedBannerText.text = translate(controller.IsLanPartyActive ? LOCKED_LAN_TOKEN : LOCKED_SERVER_TOKEN);
			}
			refreshing = false;
		}

		private string getSelectedKey(bool locked)
		{
			if (controller == null)
			{
				return null;
			}
			if (locked)
			{
				AnnualEventsController3000.EventInfo active = controller.ActiveParty;
				return (active != null) ? controller.GetEventKey(active) : EVERGREEN_KEY;
			}
			if (controller.IsLocalAutomatic)
			{
				return AUTOMATIC_KEY;
			}
			if (controller.IsLocalRegular)
			{
				return EVERGREEN_KEY;
			}
			return controller.LocalForcedPartyKey;
		}

		private void onRowToggled(PartySwitcherRow row, bool isOn)
		{
			if (refreshing || controller == null || controller.IsPartySwitchLocked)
			{
				return;
			}
			if (!isOn)
			{
				if (Group != null && Group.AnyTogglesOn())
				{
					return;
				}
				if (row.PartyKey != EVERGREEN_KEY)
				{
					controller.ForceEndParty();
				}
				refresh();
				return;
			}
			if (row.PartyKey == AUTOMATIC_KEY)
			{
				controller.SetDefaultMode();
			}
			else if (row.PartyKey == EVERGREEN_KEY)
			{
				controller.ForceEndParty();
			}
			else
			{
				controller.ForcePartyKey(row.PartyKey);
			}
			refresh();
		}

		private string getActivePartyNames()
		{
			if (controller == null || controller.ActiveParties.Count == 0)
			{
				return translate(EVERGREEN_NAME_TOKEN);
			}
			string names = string.Empty;
			for (int i = 0; i < controller.ActiveParties.Count; i++)
			{
				if (i > 0)
				{
					names += " & ";
				}
				names += getPartyName(controller.ActiveParties[i]);
			}
			return names;
		}

		private static string getPartyName(AnnualEventsController3000.EventInfo eventInfo)
		{
			return string.IsNullOrEmpty(eventInfo.displayName) ? eventInfo.eventName : eventInfo.displayName;
		}

		private static string translate(string token)
		{
			return Service.IsSet<Localizer>() ? Service.Get<Localizer>().GetTokenTranslation(token) : token;
		}
	}
}
