using UnityEngine;

namespace AllIn1SpriteShader
{
	public class AllIn1ScrollProperty : MonoBehaviour
	{
		[SerializeField]
		private string numericPropertyName;

		[SerializeField]
		private float scrollSpeed;

		[Space]
		[SerializeField]
		private bool applyModulo;

		[SerializeField]
		private float modulo;

		[Space]
		[Header("If missing will search object Sprite Renderer or UI Image")]
		[SerializeField]
		private Material mat;

		private int propertyShaderID;

		private float currValue;

		public void Start()
		{
		}

		private void Update()
		{
		}

		private void DestroyComponentAndLogError(string logError)
		{
		}
	}
}
