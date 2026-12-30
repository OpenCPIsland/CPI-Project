using System;
using System.Collections.Generic;
using ClubPenguin.Audio;
using Disney.MobileNetwork;
using UnityEngine;
using UnityEngine.Rendering;

namespace ClubPenguin.Puffles
{
	[RequireComponent(typeof(Animator))]
	public class PuffleSpecialIdle : MonoBehaviour
	{
		[Serializable]
		public class SpecialProp
		{
			public GameObject Prefab;

			public AnimationClip StartClip;

			public AnimationClip LoopClip;

			public AnimationClip EndClip;
		}

		private enum Stage
		{
			None,
			Start,
			Loop,
			End
		}

		private class PropInstance
		{
			public GameObject GameObject;

			public SpecialProp Source;

			public Vector3 Center;

			public float Age;

			public bool Leaving;

			public float LeaveAge;

			public float LeaveDuration;

			public bool Frozen;
		}

		private static readonly int specialParam = Animator.StringToHash("Special");

		private static readonly int movingParam = Animator.StringToHash("Moving");

		private static readonly int idleState = Animator.StringToHash("Idle");

		private static readonly int startState = Animator.StringToHash("SpecialStart");

		private static readonly int loopState = Animator.StringToHash("SpecialLoop");

		private static readonly int endState = Animator.StringToHash("SpecialEnd");

		[SerializeField]
		private Animator animator;

		[SerializeField]
		private AudioSource templateSource;

		[SerializeField]
		[Range(0f, 1f)]
		private float chance = 0.15f;

		[SerializeField]
		private AudioClip startSound;

		[SerializeField]
		private AudioClip loopSound;

		[SerializeField]
		private float volume = 0.5f;

		[SerializeField]
		private SpecialProp[] props = new SpecialProp[0];

		[SerializeField]
		private float popInDuration = 0.18f;

		[SerializeField]
		private float popOutDuration = 0.18f;

		[SerializeField]
		private float interruptPopOutDuration = 0.1f;

		private readonly List<PropInstance> propInstances = new List<PropInstance>();

		private AudioSource source;

		private Stage stage;

		private bool pending;

		public bool IsPlaying
		{
			get
			{
				return pending || stage != Stage.None;
			}
		}

		private void Awake()
		{
			if (animator == null)
			{
				animator = GetComponent<Animator>();
			}
		}

		private void OnDisable()
		{
			stopSound();
			destroyProps();
			stage = Stage.None;
			pending = false;
		}

		public bool TryPlay()
		{
			if (animator == null || !animator.isActiveAndEnabled || IsPlaying || UnityEngine.Random.value >= chance)
			{
				return false;
			}
			if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash != idleState || animator.IsInTransition(0) || animator.GetBool(movingParam))
			{
				return false;
			}
			animator.SetTrigger(specialParam);
			pending = true;
			return true;
		}

		public void Cancel()
		{
			if (!pending)
			{
				return;
			}
			pending = false;
			if (animator != null)
			{
				animator.ResetTrigger(specialParam);
			}
		}

		private void LateUpdate()
		{
			if (animator == null || !animator.isActiveAndEnabled)
			{
				return;
			}
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			Stage current = getStage(info.shortNameHash);
			bool interrupted = false;
			if (animator.IsInTransition(0))
			{
				AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(0);
				Stage nextStage = getStage(next.shortNameHash);
				if (nextStage != Stage.None)
				{
					info = next;
					current = nextStage;
				}
				else if (current != Stage.None && !(next.shortNameHash == idleState && current == Stage.End))
				{
					current = Stage.None;
					interrupted = true;
				}
			}
			if (pending)
			{
				if (current != Stage.None)
				{
					pending = false;
				}
				else if (animator.GetBool(movingParam) || info.shortNameHash != idleState)
				{
					Cancel();
				}
			}
			if (current != stage)
			{
				if (current == Stage.None)
				{
					stopSound();
					leaveProps(interrupted ? interruptPopOutDuration : popOutDuration, true);
				}
				else
				{
					if (stage == Stage.None)
					{
						begin();
					}
					if (current == Stage.Loop)
					{
						startLoop();
					}
					else if (stage == Stage.Loop)
					{
						stopLoop();
					}
				}
				stage = current;
			}
			float time = info.normalizedTime * info.length;
			if (stage == Stage.End && time >= info.length - popOutDuration)
			{
				leaveProps(Mathf.Max(0.01f, info.length - time), false);
			}
			updateProps(time);
		}

		private static Stage getStage(int hash)
		{
			if (hash == startState)
			{
				return Stage.Start;
			}
			if (hash == loopState)
			{
				return Stage.Loop;
			}
			if (hash == endState)
			{
				return Stage.End;
			}
			return Stage.None;
		}

		private void begin()
		{
			leaveProps(interruptPopOutDuration, true);
			spawnProps();
			if (startSound != null && ensureSource())
			{
				source.PlayOneShot(startSound, getVolume());
			}
		}

		private void startLoop()
		{
			if (loopSound == null || !ensureSource())
			{
				return;
			}
			source.clip = loopSound;
			source.loop = true;
			source.volume = getVolume();
			source.Play();
		}

		private void stopLoop()
		{
			if (source != null && source.clip == loopSound && source.isPlaying)
			{
				source.Stop();
			}
		}

		private void stopSound()
		{
			if (source != null)
			{
				source.Stop();
			}
		}

		private void destroyProps()
		{
			for (int i = 0; i < propInstances.Count; i++)
			{
				if (propInstances[i].GameObject != null)
				{
					Destroy(propInstances[i].GameObject);
				}
			}
			propInstances.Clear();
		}

		private void leaveProps(float duration, bool freeze)
		{
			for (int i = 0; i < propInstances.Count; i++)
			{
				PropInstance prop = propInstances[i];
				if (freeze)
				{
					prop.Frozen = true;
				}
				if (!prop.Leaving)
				{
					prop.Leaving = true;
					prop.LeaveAge = 0f;
					prop.LeaveDuration = Mathf.Max(0.01f, duration);
				}
				else if (duration < prop.LeaveDuration - prop.LeaveAge)
				{
					prop.LeaveDuration = prop.LeaveAge + Mathf.Max(0.01f, duration);
				}
			}
		}

		private float getVolume()
		{
			if (!Service.IsSet<AudioController>())
			{
				return 0f;
			}
			return Mathf.Clamp01(volume * Service.Get<AudioController>().SFXVolume);
		}

		private bool ensureSource()
		{
			if (source != null)
			{
				return true;
			}
			if (!Service.IsSet<AudioController>())
			{
				return false;
			}
			source = gameObject.AddComponent<AudioSource>();
			source.playOnAwake = false;
			if (templateSource != null)
			{
				source.outputAudioMixerGroup = templateSource.outputAudioMixerGroup;
				source.spatialBlend = templateSource.spatialBlend;
				source.rolloffMode = templateSource.rolloffMode;
				source.minDistance = templateSource.minDistance;
				source.maxDistance = templateSource.maxDistance;
				source.dopplerLevel = templateSource.dopplerLevel;
				source.spread = templateSource.spread;
				source.priority = templateSource.priority;
			}
			return true;
		}

		private void spawnProps()
		{
			Transform model = animator.transform;
			Renderer template = model.GetComponentInChildren<Renderer>();
			for (int i = 0; i < props.Length; i++)
			{
				if (props[i] == null || props[i].Prefab == null)
				{
					continue;
				}
				GameObject instance = Instantiate(props[i].Prefab, model.parent, false);
				Transform[] children = instance.GetComponentsInChildren<Transform>(true);
				for (int j = 0; j < children.Length; j++)
				{
					children[j].gameObject.layer = model.gameObject.layer;
				}
				Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
				for (int j = 0; j < renderers.Length; j++)
				{
					if (template != null)
					{
						renderers[j].shadowCastingMode = template.shadowCastingMode;
						renderers[j].receiveShadows = template.receiveShadows;
					}
					SkinnedMeshRenderer skinned = renderers[j] as SkinnedMeshRenderer;
					if (skinned != null)
					{
						skinned.updateWhenOffscreen = true;
					}
				}
				PropInstance prop = new PropInstance();
				prop.GameObject = instance;
				prop.Source = props[i];
				if (props[i].StartClip != null)
				{
					props[i].StartClip.SampleAnimation(instance, 0f);
				}
				prop.Center = getCenter(instance.transform);
				propInstances.Add(prop);
			}
		}

		private static Vector3 getCenter(Transform root)
		{
			Transform[] children = root.GetComponentsInChildren<Transform>(true);
			Vector3 sum = Vector3.zero;
			int count = 0;
			for (int i = 0; i < children.Length; i++)
			{
				if (children[i] == root || children[i].parent == root)
				{
					continue;
				}
				sum += root.InverseTransformPoint(children[i].position);
				count++;
			}
			return count > 0 ? sum / count : Vector3.zero;
		}

		private void updateProps(float time)
		{
			Transform model = animator.transform;
			for (int i = propInstances.Count - 1; i >= 0; i--)
			{
				PropInstance prop = propInstances[i];
				if (prop.GameObject == null)
				{
					propInstances.RemoveAt(i);
					continue;
				}
				float deltaTime = Time.deltaTime;
				prop.Age += deltaTime;
				float scale = popInDuration > 0f ? easeOutBack(Mathf.Clamp01(prop.Age / popInDuration)) : 1f;
				if (prop.Leaving)
				{
					prop.LeaveAge += deltaTime;
					float leave = Mathf.Clamp01(prop.LeaveAge / prop.LeaveDuration);
					if (leave >= 1f)
					{
						Destroy(prop.GameObject);
						propInstances.RemoveAt(i);
						continue;
					}
					scale *= 1f - leave * leave;
				}
				if (!prop.Frozen && stage != Stage.None)
				{
					AnimationClip clip = getClip(prop.Source);
					if (clip != null)
					{
						float clipTime = clip.isLooping ? Mathf.Repeat(time, clip.length) : Mathf.Min(time, clip.length);
						clip.SampleAnimation(prop.GameObject, clipTime);
					}
				}
				Transform root = prop.GameObject.transform;
				float safeScale = Mathf.Max(scale, 0.001f);
				root.localRotation = model.localRotation;
				root.localScale = model.localScale * safeScale;
				root.localPosition = model.localPosition + model.localRotation * Vector3.Scale(model.localScale, prop.Center) * (1f - safeScale);
			}
		}

		private static float easeOutBack(float t)
		{
			float c = 1.70158f;
			float u = t - 1f;
			return 1f + (c + 1f) * u * u * u + c * u * u;
		}

		private AnimationClip getClip(SpecialProp prop)
		{
			switch (stage)
			{
			case Stage.Start:
				return prop.StartClip;
			case Stage.Loop:
				return prop.LoopClip;
			case Stage.End:
				return prop.EndClip;
			default:
				return null;
			}
		}
	}
}
