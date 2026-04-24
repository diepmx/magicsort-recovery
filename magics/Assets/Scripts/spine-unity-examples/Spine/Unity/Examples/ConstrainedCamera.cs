using UnityEngine;

namespace Spine.Unity.Examples
{
	public class ConstrainedCamera : MonoBehaviour
	{
		public Transform target;

		public Vector3 offset;

		public Vector3 min;

		public Vector3 max;

		public float smoothing;

		private void LateUpdate()
		{
		}
	}
}
