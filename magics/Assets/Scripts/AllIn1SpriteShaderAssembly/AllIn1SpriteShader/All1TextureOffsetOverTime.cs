using UnityEngine;

namespace AllIn1SpriteShader
{
	public class All1TextureOffsetOverTime : MonoBehaviour
	{
		[SerializeField]
		private string texturePropertyName;

		[SerializeField]
		private Vector2 offsetSpeed;

		[SerializeField]
		[Header("If missing will search object Sprite Renderer or UI Image")]
		private Material mat;

		private int textureShaderId;

		private Vector2 currOffset;

		private void Start()
		{
		}

		public void Update()
		{
		}

		private void DestroyComponentAndLogError(string logError)
		{
		}
	}
}
