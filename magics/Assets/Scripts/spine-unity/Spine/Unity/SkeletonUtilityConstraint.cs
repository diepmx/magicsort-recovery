using UnityEngine;

namespace Spine.Unity
{
	[ExecuteAlways]
	[RequireComponent(typeof(SkeletonUtilityBone))]
	[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonUtilityConstraint")]
	public abstract class SkeletonUtilityConstraint : MonoBehaviour
	{
		protected SkeletonUtilityBone bone;

		protected SkeletonUtility hierarchy;

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		public abstract void DoUpdate();
	}
}
