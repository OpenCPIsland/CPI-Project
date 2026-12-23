using System;
using System.Collections.Generic;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_World : MonoBehaviour
	{
		private const double START_X = 900.0;

		private const double BELT_START_Y = 480.0;

		private const double THROW_START_Y = 300.0;

		private const double CLOCK_START_Y = 100.0;

		private const double CUSTOMER_X = 52.0;

		private const double CUSTOMER_Y = 430.0;

		private const double DROP_FRAMES = 60.0;

		private const double BELT_STEP = -3.0;

		private const int FRUIT_KINDS = 12;

		private const int COUNTDOWN_SECONDS = 5;

		public mg_sc_Config Config;

		public mg_sc_Belt Belt;

		public mg_sc_Player Player;

		public mg_sc_Hud NormalHud;

		public mg_sc_Hud SurvivalHud;

		public RectTransform ItemLayer;

		public RectTransform ClockLayer;

		public RectTransform PopupLayer;

		private readonly List<mg_sc_Actor> m_actors = new List<mg_sc_Actor>();

		private readonly List<mg_sc_Item> m_items = new List<mg_sc_Item>();

		private mg_sc_Audio m_audio;

		private mg_sc_Input m_input;

		private Color m_penguinColor;

		private mg_sc_Customer m_customer;

		private int m_recipe;

		private int m_nextRecipe;

		private int m_step;

		private int m_drop;

		private int m_orderedDrops;

		private int m_lastOrderedDrops;

		private int m_hazardsLeft;

		private int m_combo;

		private int m_health;

		private int m_frame;

		private int m_frameLimit;

		private int m_scoreFrames;

		private int m_speedFrames;

		private int m_clockFrames;

		private int m_lastCountdown;

		private double m_dropFrames;

		private double m_dropDelay;

		private double m_speedOffset;

		private bool m_neededIsVisible;

		private bool m_interrupted;

		private mg_sc_Item m_bouncer;

		public double GroundY
		{
			get
			{
				return 380.0;
			}
		}

		public double BeltSpeed
		{
			get;
			private set;
		}

		public mg_sc_EMode Mode
		{
			get;
			private set;
		}

		public int Score
		{
			get;
			private set;
		}

		public bool IsRunning
		{
			get;
			private set;
		}

		public bool IsOver
		{
			get;
			private set;
		}

		public mg_sc_Hud Hud
		{
			get
			{
				return (Mode == mg_sc_EMode.NORMAL) ? NormalHud : SurvivalHud;
			}
		}

		private bool IsNormal
		{
			get
			{
				return Mode == mg_sc_EMode.NORMAL;
			}
		}

		private mg_sc_EItem[] Recipe
		{
			get
			{
				return Config.Recipes[m_recipe].Fruit;
			}
		}

		private mg_sc_EItem[] NextRecipe
		{
			get
			{
				return Config.Recipes[m_nextRecipe].Fruit;
			}
		}

		public void Init(mg_sc_Audio _audio, mg_sc_Input _input, Color _penguinColor)
		{
			m_audio = _audio;
			m_input = _input;
			m_penguinColor = _penguinColor;
			NormalHud.Init();
			SurvivalHud.Init();
			base.gameObject.SetActive(false);
		}

		public double Random()
		{
			return UnityEngine.Random.Range(0, 1 << 24) / (double)(1 << 24);
		}

		private int Roll(int _count)
		{
			return UnityEngine.Random.Range(0, _count);
		}

		public void Open(mg_sc_EMode _mode)
		{
			Close();
			Mode = _mode;
			base.gameObject.SetActive(true);
			Hud.Open();
			Score = 0;
			m_step = 0;
			m_drop = 0;
			m_orderedDrops = Roll(3) + 1;
			m_lastOrderedDrops = m_orderedDrops;
			m_hazardsLeft = 0;
			m_combo = 0;
			m_health = Config.Health;
			m_frame = 0;
			m_frameLimit = Config.NormalSeconds * mg_sc_Constants.FPS;
			m_scoreFrames = mg_sc_Constants.FPS;
			m_speedFrames = Config.SurvivalSpeedUpSeconds * mg_sc_Constants.FPS;
			m_clockFrames = Config.ClockEverySeconds * mg_sc_Constants.FPS;
			m_lastCountdown = -1;
			m_dropFrames = 0.0;
			m_speedOffset = 0.0;
			m_neededIsVisible = false;
			SetSpeed();
			Belt.Begin();
			Player.Init(this, m_input, m_penguinColor);
			Hud.ShowScore(0);
			Hud.ShowCombo(0);
			Hud.ShowHealth(m_health, Config.Health);
			ShowTime();
			if (IsNormal)
			{
				m_nextRecipe = PickRecipe(0);
				StartRecipe();
			}
			IsOver = false;
			IsRunning = true;
			Draw();
		}

		public void Close()
		{
			IsRunning = false;
			IsOver = false;
			foreach (mg_sc_Actor actor in m_actors)
			{
				Destroy(actor.gameObject);
			}
			m_actors.Clear();
			m_items.Clear();
			m_customer = null;
			NormalHud.Close();
			SurvivalHud.Close();
			base.gameObject.SetActive(false);
		}

		public void Tick()
		{
			if (!IsRunning || IsOver)
			{
				return;
			}
			TickArt();
			if (m_dropFrames > 0.0)
			{
				m_dropFrames -= 1.0;
			}
			else
			{
				m_dropFrames = m_dropDelay;
				if (IsNormal)
				{
					DropRecipeFruit();
				}
				else
				{
					DropSurvivalItem();
				}
			}
			MarkNeededFruit();
			ShowTime();
			MoveActors();
			m_frame++;
			if (IsNormal)
			{
				IsOver = m_frame > m_frameLimit;
			}
			else
			{
				TickSurvival();
			}
			if (m_combo >= Config.ClockCombo && m_clockFrames > 0)
			{
				m_clockFrames--;
			}
			Draw();
		}

		private void TickArt()
		{
			Belt.Tick();
			Player.TickArt();
			foreach (mg_sc_Actor actor in m_actors)
			{
				actor.TickArt();
			}
		}

		private void MoveActors()
		{
			m_interrupted = false;
			Player.Tick();
			for (int i = 0; i < m_actors.Count && !m_interrupted; i++)
			{
				m_actors[i].Tick();
			}
			for (int num = m_actors.Count - 1; num >= 0; num--)
			{
				mg_sc_Actor mg_sc_Actor = m_actors[num];
				if (mg_sc_Actor.IsGone)
				{
					m_actors.RemoveAt(num);
					m_items.Remove(mg_sc_Actor as mg_sc_Item);
					Destroy(mg_sc_Actor.gameObject);
				}
			}
		}

		private void Draw()
		{
			Player.Draw();
			foreach (mg_sc_Actor actor in m_actors)
			{
				actor.Draw();
			}
		}

		private void TickSurvival()
		{
			if (m_scoreFrames > 1)
			{
				m_scoreFrames--;
			}
			else
			{
				m_scoreFrames = mg_sc_Constants.FPS;
				AddScore(Config.SurvivalPointsPerSecond);
			}
			if (m_speedFrames > 0)
			{
				m_speedFrames--;
			}
			else
			{
				m_speedFrames = Config.SurvivalSpeedUpSeconds * mg_sc_Constants.FPS;
				m_speedOffset += Config.SurvivalSpeedUp;
				SetSpeed();
			}
			IsOver = m_health <= 0;
		}

		private void ShowTime()
		{
			int num = (IsNormal ? (m_frameLimit - m_frame) : m_frame) / mg_sc_Constants.FPS;
			Hud.ShowTime(num, IsNormal);
			if (IsNormal && num <= COUNTDOWN_SECONDS && num != m_lastCountdown)
			{
				m_lastCountdown = num;
				m_audio.Play(mg_sc_ESound.COUNTDOWN);
			}
		}

		private void SetSpeed()
		{
			double num = Math.Min(Math.Max((double)Config.StartSpeed + m_speedOffset, Config.MinSpeed), IsNormal ? Config.MaxNormalSpeed : Config.MaxSurvivalSpeed);
			m_dropDelay = DROP_FRAMES / num;
			BeltSpeed = BELT_STEP * num;
		}

		private void AddScore(int _points)
		{
			Score += _points;
			Hud.ShowScore(Score);
		}

		private int PickRecipe(int _current)
		{
			int num = Roll(Config.SpecialRecipeOdds);
			List<int> list = new List<int>();
			for (int i = 0; i < Config.Recipes.Length; i++)
			{
				if (Config.Recipes[i].Special)
				{
					if (num-- == 0 && i != _current)
					{
						return i;
					}
				}
				else if (i != _current)
				{
					list.Add(i);
				}
			}
			return list[Roll(list.Count)];
		}

		private void StartRecipe()
		{
			m_recipe = m_nextRecipe;
			m_step = 0;
			Hud.ShowRecipe(Recipe);
			m_customer = Instantiate(Config.Recipes[m_recipe].Customer, Hud.CustomerLayer, false);
			m_customer.transform.SetAsFirstSibling();
			m_customer.Init(this, CUSTOMER_X, CUSTOMER_Y, Config.CustomerColors[Roll(Config.CustomerColors.Length)]);
			m_actors.Add(m_customer);
			m_nextRecipe = PickRecipe(m_recipe);
		}

		private void DropRecipeFruit()
		{
			mg_sc_EItem[] recipe = Recipe;
			mg_sc_EItem[] nextRecipe = NextRecipe;
			bool flag = m_drop >= recipe.Length;
			mg_sc_EItem[] array = flag ? nextRecipe : recipe;
			if (m_orderedDrops > 0)
			{
				m_orderedDrops--;
				int num = flag ? (m_drop - recipe.Length) : m_drop;
				PlaceItem(array[Mathf.Min(num, array.Length - 1)], BELT_START_Y, 0.0);
				m_drop++;
				if (m_drop >= recipe.Length + nextRecipe.Length)
				{
					m_drop = recipe.Length + 1;
				}
				if (!m_neededIsVisible && (num >= recipe.Length || recipe[num] != recipe[m_step]))
				{
					m_drop = Array.LastIndexOf(recipe, recipe[m_step]);
				}
			}
			else
			{
				m_orderedDrops = (m_lastOrderedDrops == 1) ? (Roll(2) + 2) : (Roll(3) + 1);
				m_lastOrderedDrops = m_orderedDrops;
				PlaceItem(array[Roll(array.Length)], BELT_START_Y, 0.0);
			}
			if (m_clockFrames < 1 && m_frameLimit - m_frame < Config.NormalSeconds * mg_sc_Constants.FPS)
			{
				m_clockFrames = Config.ClockEverySeconds * mg_sc_Constants.FPS;
				mg_sc_Clock mg_sc_Clock = Instantiate(Config.Clock, ClockLayer, false);
				mg_sc_Clock.Init(this, START_X, CLOCK_START_Y);
				m_actors.Add(mg_sc_Clock);
			}
		}

		private void DropSurvivalItem()
		{
			if (m_orderedDrops > 0)
			{
				m_orderedDrops--;
				PlaceItem((mg_sc_EItem)Roll(FRUIT_KINDS), BELT_START_Y, 0.0);
				return;
			}
			if (m_hazardsLeft > 0)
			{
				m_hazardsLeft--;
			}
			else
			{
				mg_sc_Config.HazardStep mg_sc_HazardStep = Config.Hazards[0];
				foreach (mg_sc_Config.HazardStep hazard in Config.Hazards)
				{
					if (hazard.AfterSeconds == 0 || HasPlayedFor(hazard.AfterSeconds))
					{
						mg_sc_HazardStep = hazard;
					}
				}
				m_hazardsLeft = mg_sc_HazardStep.ExtraHazards;
				m_orderedDrops = Roll(mg_sc_HazardStep.MaxFruit) + 1;
			}
			int num = Roll(4);
			if (num == 1)
			{
				return;
			}
			if (num == 2 && HasPlayedFor(Config.ThrownHazardsAfterSeconds))
			{
				PlaceItem(PickHazard(), THROW_START_Y, 0.0 - (15.0 + (double)Roll(20)));
			}
			else
			{
				PlaceItem(PickHazard(), BELT_START_Y, 0.0);
			}
		}

		private bool HasPlayedFor(int _seconds)
		{
			return m_frame > _seconds * mg_sc_Constants.FPS;
		}

		private mg_sc_EItem PickHazard()
		{
			int num = Roll(8) - 1;
			return (num >= 0 && num < Config.BombSeconds.Length && HasPlayedFor(Config.BombSeconds[num])) ? mg_sc_EItem.BOMB : mg_sc_EItem.ANVIL;
		}

		private void PlaceItem(mg_sc_EItem _type, double _y, double _motionY)
		{
			foreach (mg_sc_Item item in Config.Items)
			{
				if (item.Type == _type)
				{
					mg_sc_Item mg_sc_Item = Instantiate(item, ItemLayer, false);
					mg_sc_Item.Init(this, START_X, _y, _motionY);
					m_items.Add(mg_sc_Item);
					m_actors.Add(mg_sc_Item);
					return;
				}
			}
		}

		private void MarkNeededFruit()
		{
			m_neededIsVisible = false;
			if (!IsNormal)
			{
				return;
			}
			foreach (mg_sc_Item item in m_items)
			{
				bool flag = item.IsWhole && item.Type == Recipe[m_step];
				m_neededIsVisible |= flag;
				item.SetGlow(flag);
			}
		}

		public void Slam()
		{
			m_interrupted = true;
			m_bouncer = null;
			for (int i = 0; i < m_items.Count; i++)
			{
				if (m_items[i].Slam())
				{
					m_bouncer = m_items[i];
				}
			}
			if (m_bouncer != null)
			{
				Player.Bounce(m_bouncer);
				return;
			}
			Player.KnockOff();
			m_audio.Play(mg_sc_ESound.SLIP);
			if (IsNormal)
			{
				LoseCombo();
			}
			Belt.Bump();
			foreach (mg_sc_Item item in m_items)
			{
				item.ShakeOff();
			}
		}

		public void HitHazard(mg_sc_Item _item)
		{
			m_audio.Play(_item.SmashSound);
			Hurt();
			if (_item.ClearsBelt)
			{
				m_interrupted = true;
				foreach (mg_sc_Item item in m_items)
				{
					item.Blast();
				}
			}
		}

		public void FallOff()
		{
			m_audio.Play(mg_sc_ESound.FALL);
			Hurt();
		}

		private void Hurt()
		{
			SetHealth(m_health - Config.HitDamage);
		}

		public void Heal()
		{
			SetHealth(m_health + Config.FruitHealing);
		}

		private void SetHealth(int _health)
		{
			m_health = Mathf.Clamp(_health, 0, Config.Health);
			Hud.ShowHealth(m_health, Config.Health);
		}

		public bool Smash(mg_sc_Item _item)
		{
			if (IsNormal && _item.Type == Recipe[m_step])
			{
				FillCard();
				m_combo++;
				int num = Mathf.Min(m_combo, Config.ComboPoints.Length) - 1;
				Hud.ShowCombo(m_combo);
				AddScore(Config.ComboPoints[num]);
				mg_sc_ScorePopup mg_sc_ScorePopup = Instantiate(Config.ScorePopups[num], PopupLayer, false);
				mg_sc_ScorePopup.Init(this, _item.X, _item.Y, BeltSpeed);
				m_actors.Add(mg_sc_ScorePopup);
				m_audio.Play((mg_sc_ESound)((int)mg_sc_ESound.COMBO_1 + num));
				m_speedOffset += Config.SmashSpeedUp;
				SetSpeed();
				return true;
			}
			m_audio.Play(_item.SmashSound);
			if (IsNormal)
			{
				LoseCombo();
			}
			return false;
		}

		private void FillCard()
		{
			Hud.ShowCard(m_step, mg_sc_ECard.FULL);
			m_step++;
			if (m_step < Recipe.Length)
			{
				Hud.SetCurrentCard(m_step);
				return;
			}
			m_customer.Drink();
			if (m_drop > Recipe.Length)
			{
				m_drop -= Recipe.Length;
			}
			StartRecipe();
		}

		private void LoseCombo()
		{
			m_combo = 0;
			Hud.ShowCombo(0);
			m_speedOffset = 0.0;
			SetSpeed();
			m_clockFrames = Config.ClockEverySeconds * mg_sc_Constants.FPS;
		}

		public void AddTime()
		{
			m_audio.Play(mg_sc_ESound.CLOCK);
			m_frameLimit += Config.ClockSeconds * mg_sc_Constants.FPS;
		}
	}
}
