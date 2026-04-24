using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000436 RID: 1078
	[Serializable]
	public class WoodboxVariant
	{
		// Token: 0x04000E87 RID: 3719
		[SerializeField]
		public Transform RootObject;

		// Token: 0x04000E88 RID: 3720
		[SerializeField]
		public int VariantIndex;

		// Token: 0x04000E89 RID: 3721
		[SerializeField]
		public Transform KeyTargetPosition;

		// Token: 0x04000E8A RID: 3722
		[SerializeField]
		public KeyAnimationConfig Config;

		// Token: 0x04000E8B RID: 3723
		[SerializeField]
		public SortingGroup _sortingGroup;

		// Token: 0x04000E8C RID: 3724
		[SerializeField]
		public SortingGroup _backSortingGroup;

		// Token: 0x04000E8D RID: 3725
		[SerializeField]
		public SpriteLibrary _lockLibrary;

		// Token: 0x04000E8E RID: 3726
		[SerializeField]
		public Transform _bottomPivot;

		// Token: 0x04000E8F RID: 3727
		[SerializeField]
		public List<WoodboxSizeContainer> _containers;

		// Token: 0x04000E90 RID: 3728
		[SerializeField]
		public List<ParticleSystem> _lockFxContainers;

		// Token: 0x04000E91 RID: 3729
		[SerializeField]
		public ParticleSystem _leftTrailParticle;

		// Token: 0x04000E92 RID: 3730
		[SerializeField]
		public ParticleSystem _rightTrailParticle;

		// Token: 0x04000E93 RID: 3731
		[SerializeField]
		public Transform _snitchPivot;

		// Token: 0x04000E94 RID: 3732
		[SerializeField]
		public WoodBoxAnimationConfig woodboxConfig;

		// Token: 0x04000E95 RID: 3733
		[SerializeField]
		public Vector3 DoorScale;
	}
}
