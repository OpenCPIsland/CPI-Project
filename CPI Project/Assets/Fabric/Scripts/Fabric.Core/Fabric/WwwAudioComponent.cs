using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Fabric
{
    [AddComponentMenu("Fabric/Components/WwwAudioComponent")]
    public class WwwAudioComponent : AudioComponent
    {
        [SerializeField]
        [HideInInspector]
        public wwwFileLocation _fileLocation;

        [SerializeField]
        [HideInInspector]
        public AudioType _audioType = AudioType.WAV;

        [HideInInspector]
        public bool _is3D;

        [SerializeField]
        [HideInInspector]
        public bool _isStreaming = true;

        [SerializeField]
        [HideInInspector]
        public bool _languageSupported;

        [HideInInspector]
        [SerializeField]
        public bool _loadOnStart;

        [SerializeField]
        [HideInInspector]
        public bool _ignoreUnloadUnusedAssets;

        [HideInInspector]
        [SerializeField]
        private string _audioClipReference;

        private UnityWebRequest www;

        private bool _isLoading;

        public string AudioClipReference
        {
            get { return _audioClipReference; }
            set { _audioClipReference = value; }
        }

        protected override void OnInitialise(bool inPreviewMode = false)
        {
            AudioSource component = base.gameObject.GetComponent<AudioSource>();
            if ((bool)component)
            {
                Debug.LogWarning("Fabric: Adding an AudioSource and AudioComponent [" + base.name + "] in the same gameObject will impact performance, move AudioSource in a new gameObject underneath");
            }
            base.OnInitialise(inPreviewMode);
            if (_loadOnStart)
            {
                Load();
            }
        }

        private string GetLocalisedFilename()
        {
            string text = GetAudioClipReferenceFilename();

            if (_languageSupported)
            {
                int languageIndex = FabricManager.Instance.GetLanguageIndex();
                if (languageIndex >= 0)
                {
                    LanguageProperties languagePropertiesByIndex = FabricManager.Instance.GetLanguagePropertiesByIndex(languageIndex);
                    if (languagePropertiesByIndex != null)
                    {
                        text = text.Replace("LANGUAGE", languagePropertiesByIndex._languageFolder);
                    }
                }
            }

            return text;
        }

        private void Load()
        {
            if (_isLoading)
            {
                return;
            }

            if (!Application.isPlaying)
            {
                using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(GetLocalisedFilename(), _audioType))
                {
                    UnityWebRequestAsyncOperation operation = request.SendWebRequest();
                    while (!operation.isDone)
                    {
                    }
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        base.AudioClip = DownloadHandlerAudioClip.GetContent(request);
                    }
                }
                return;
            }

            StartCoroutine(LoadCoroutine());
        }

        private IEnumerator LoadCoroutine()
        {
            _isLoading = true;

            UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(GetLocalisedFilename(), _audioType);
            www = request;
            yield return request.SendWebRequest();

            if (www == request)
            {
                if (request.result == UnityWebRequest.Result.Success)
                {
                    base.AudioClip = DownloadHandlerAudioClip.GetContent(request);
                }
                request.Dispose();
                www = null;
            }

            _isLoading = false;
        }

        private IEnumerator LoadPlayCoroutine(ComponentInstance zComponentInstance, float target, float curve, bool dontPlayComponents)
        {
            UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(GetLocalisedFilename(), _audioType);
            www = request;
            yield return request.SendWebRequest();

            if (www != request)
            {
                yield break;
            }

            bool success = request.result == UnityWebRequest.Result.Success;
            if (success)
            {
                base.AudioClip = DownloadHandlerAudioClip.GetContent(request);
            }

            request.Dispose();
            www = null;

            if (success)
            {
                PlayInternalWait(zComponentInstance, target, curve, dontPlayComponents);
            }
            else
            {
                _currentState = AudioComponentState.Stopped;
                SetComponentActive(false);
            }
        }

        private IEnumerator WaitForLoadThenPlay(ComponentInstance zComponentInstance, float target, float curve, bool dontPlayComponents)
        {
            while (_isLoading)
            {
                yield return null;
            }

            if (base.AudioClip != null)
            {
                PlayInternalWait(zComponentInstance, target, curve, dontPlayComponents);
            }
            else
            {
                _currentState = AudioComponentState.Stopped;
                SetComponentActive(false);
            }
        }

        protected bool UnLoad()
        {
            base.AudioClip = null;

            if (base.AudioSource != null)
            {
                base.AudioSource.clip = null;
            }

            if (www != null)
            {
                www.Dispose();
                www = null;
            }

            _isLoading = false;

            if (!_ignoreUnloadUnusedAssets)
            {
                Resources.UnloadUnusedAssets();
            }

            return true;
        }

        private string GetAudioClipReferenceFilename()
        {
            if (_fileLocation == wwwFileLocation.Http)
                return _audioClipReference;

            string root = Application.streamingAssetsPath;
            if (_fileLocation == wwwFileLocation.DataPath)
                root = Application.dataPath;
            else if (_fileLocation == wwwFileLocation.PersistentDataPath)
                root = Application.persistentDataPath;

            return BuildFileUri(root, _audioClipReference);
        }

        public override void PlayInternal(ComponentInstance zComponentInstance, float target, float curve, bool dontPlayComponents)
        {
            if (CheckMIDI(zComponentInstance))
            {
                if (!_loadOnStart)
                {
                    SetComponentActive(true);
                    _currentState = AudioComponentState.WaitingToPlay;
                    StartCoroutine(LoadPlayCoroutine(zComponentInstance, target, curve, dontPlayComponents));
                }
                else if (_isLoading)
                {
                    SetComponentActive(true);
                    _currentState = AudioComponentState.WaitingToPlay;
                    StartCoroutine(WaitForLoadThenPlay(zComponentInstance, target, curve, dontPlayComponents));
                }
                else
                {
                    PlayInternalWait(zComponentInstance, target, curve, dontPlayComponents);
                }
            }
        }

        protected override void StopAudioComponent(bool notifyParent)
        {
            base.StopAudioComponent(notifyParent);
            if (!_loadOnStart)
            {
                UnLoad();
            }
        }

        public override void StopInternal(bool stopInstances, bool forceStop, float target, float curve, double scheduledEnd)
        {
            base.StopInternal(stopInstances, forceStop, target, curve, scheduledEnd);
            if (forceStop && !_loadOnStart)
            {
                UnLoad();
            }
        }

        public override void SetAudioClip(AudioClip audioClip, GameObject parentGameObject)
        {
            if (!_loadOnStart)
            {
                UnLoad();
            }
            base.SetAudioClip(audioClip, parentGameObject);
        }
    }
}