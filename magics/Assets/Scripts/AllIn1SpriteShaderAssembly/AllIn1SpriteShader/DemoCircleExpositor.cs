using UnityEngine;

namespace AllIn1SpriteShader
{
	public class DemoCircleExpositor : MonoBehaviour
	{
		[SerializeField]
		private float radius;

		[SerializeField]
		private float rotateSpeed;

		private float zOffset;

		private Transform[] items;

		private int count;

		private int currentTarget;

		private float offsetRotation;

		private float iniY;

		private Quaternion dummyRotation;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void ChangeTarget(int offset)
		{
		}
	}
}
