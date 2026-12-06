using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Takes one static scene photo for the win card. A throwaway camera renders
    /// into a temporary RenderTexture so the live gameplay camera is never
    /// disturbed, then the pixels are copied into a Sprite.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResultPhoto : MonoBehaviour
    {
        public const int PhotoWidth = 512;
        public const int PhotoHeight = 288;

        private Texture2D _texture;
        private Sprite _sprite;

        /// <summary>The last captured photo, or null when capture failed.</summary>
        public Sprite Sprite => _sprite;

        /// <summary>
        /// Captures the source camera into a fresh sprite. Any previous texture
        /// held by this component is destroyed first, so repeated wins do not
        /// leak render textures.
        /// </summary>
        public Sprite Capture(Camera source, int width, int height)
        {
            source = source != null ? source : Camera.main;
            if (source == null)
            {
                return null;
            }

            width = Mathf.Max(4, width);
            height = Mathf.Max(2, height);

            Release();

            RenderTexture renderTexture = RenderTexture.GetTemporary(
                width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            GameObject cameraObject = new GameObject("ResultPhotoCamera")
            {
                hideFlags = HideFlags.HideAndDontSave
            };

            Texture2D texture = null;
            try
            {
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.CopyFrom(source);
                camera.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
                camera.aspect = width / (float)height;
                camera.rect = new Rect(0f, 0f, 1f, 1f);
                camera.enabled = false;
                camera.allowHDR = false;
                camera.allowMSAA = false;
                camera.targetTexture = renderTexture;

                int uiLayer = LayerMask.NameToLayer("UI");
                if (uiLayer >= 0)
                {
                    camera.cullingMask &= ~(1 << uiLayer);
                }

                camera.Render();

                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = renderTexture;
                try
                {
                    texture = new Texture2D(width, height, TextureFormat.RGB24, false, false)
                    {
                        name = "ResultPhotoTexture"
                    };
                    texture.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                    texture.Apply(false, false);
                }
                finally
                {
                    RenderTexture.active = previous;
                }

                camera.targetTexture = null;
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"ZooChaos: result photo capture failed. {exception.Message}");
            }
            finally
            {
                Destroy(cameraObject);
                RenderTexture.ReleaseTemporary(renderTexture);
            }

            if (texture == null)
            {
                return null;
            }

            _texture = texture;
            _sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f), 100f);
            _sprite.name = "ResultPhoto";
            return _sprite;
        }

        /// <summary>Destroys the captured texture and sprite.</summary>
        public void Release()
        {
            if (_sprite != null)
            {
                Destroy(_sprite);
                _sprite = null;
            }

            if (_texture != null)
            {
                Destroy(_texture);
                _texture = null;
            }
        }

        private void OnDestroy()
        {
            Release();
        }
    }
}
