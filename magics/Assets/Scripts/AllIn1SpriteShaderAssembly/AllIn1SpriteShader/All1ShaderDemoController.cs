using UnityEngine;
using UnityEngine.UI;

namespace AllIn1SpriteShader
{
	public class All1ShaderDemoController : MonoBehaviour
	{
		[SerializeField]
		private DemoCircleExpositor[] expositors;

		[SerializeField]
		private Text expositorsTitle;

		[SerializeField]
		private Text expositorsTitleOutline;

		public float expositorDistance;

		private int currExpositor;

		[SerializeField]
		private GameObject background;

		private Material backgroundMat;

		[SerializeField]
		private float colorLerpSpeed;

		private Color[] targetColors;

		private Color[] currentColors;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void GetInput()
		{
		}

		private void ChangeExpositor(int offset)
		{
		}

		private void SetExpositorText()
		{
		}

		public int GetCurrExpositor()
		{
			return 0;
		}
	}
}
