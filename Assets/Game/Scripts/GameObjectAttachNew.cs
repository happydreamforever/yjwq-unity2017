using UnityEngine;
using Nirvana;
using System.Collections.Generic;

namespace Game
{

    [ExecuteInEditMode]
    public class GameObjectAttachNew : MonoBehaviour
    {
        public string BundleName;
        public string AssetName;
        public bool IsSyncLayer = false;

#if UNITY_EDITOR
        private GameObject previewGameObj;
#endif

        private void OnDestroy()
        {
            //if (EventDispatcher.Instance != null)
            //{
            //    EventDispatcher.Instance.OnGameObjAttachDestroyed(this);
            //}
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            DestroyAttachObj();
#endif

            //if (EventDispatcher.Instance != null)
            //{
            //    EventDispatcher.Instance.OnGameObjAttachDisable(this);
            //}
        }

        private void OnEnable()
        {
#if UNITY_EDITOR
            CreateAttachObj();
#endif

            //if (EventDispatcher.Instance != null)
            //{
            //    EventDispatcher.Instance.OnGameObjAttachEnable(this);
            //}
        }

#if UNITY_EDITOR

        private bool dirty = false;

        private void OnValidate()
        {
            dirty = true;
        }

        private void Update()
        {
            if (GameRoot.Instance != null)
            {
                return;
            }

            if (dirty)
            {
                dirty = false;
                CreateAttachObj();
            }
        }

        private void DestroyAttachObj()
        {
            var previewObject = this.gameObject.GetComponent<Nirvana.PreviewObject>();
            if (previewObject)
            {
                previewObject.ClearPreview();
            }

            if (previewGameObj != null)
            {
                Destroy(previewGameObj);
                previewGameObj = null;
            }
        }

        private void CreateAttachObj()
        {
            DestroyAttachObj();

            if (GameRoot.Instance == null)
            {
                if (!string.IsNullOrEmpty(BundleName) &&
                    !string.IsNullOrEmpty(AssetName))
                {
                    //var asset = EditorResourceMgr.LoadGameObject(BundleName, AssetName);
                    //if (asset != null)
                    //{
                    //    var go = Instantiate<GameObject>(asset);
                    //    if (Application.isPlaying)
                    //    {
                    //        go.transform.SetParent(this.transform, false);
                    //        previewGameObj = go;
                    //    }
                    //    else
                    //    {
                    //        var previewObj = this.gameObject.GetComponent<Nirvana.PreviewObject>() ?? this.gameObject.AddComponent<Nirvana.PreviewObject>();
                    //        previewObj.SimulateInEditMode = true;
                    //        previewObj.SetPreview(go);
                    //    }
                    //}
                }
            }
        }

#endif

    }
}
