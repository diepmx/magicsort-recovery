using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet
{
	// Token: 0x02000480 RID: 1152
	[Serializable]
	public class CarpetVariant
	{
		// Token: 0x04001122 RID: 4386
		[SerializeField]
		public int VariantId;

		// Token: 0x04001123 RID: 4387
		[SerializeField]
		public Transform RootObject;

		// Token: 0x04001124 RID: 4388
		[SerializeField]
		public CarpetSpriteLibrary CarpetSpriteLibrary;

		// Token: 0x04001125 RID: 4389
		[SerializeField]
		public CarpetAnimationConfig Config;

		// Token: 0x04001126 RID: 4390
		[SerializeField]
		public SortingGroup SortingGroup;

		// Token: 0x04001127 RID: 4391
		[SerializeField]
		public Transform CarpetRoll;

		// Token: 0x04001128 RID: 4392
		[SerializeField]
		public Transform Pivot;

		// Token: 0x04001129 RID: 4393
		[SerializeField]
		public SpriteMask Mask;

		// Token: 0x0400112A RID: 4394
		[SerializeField]
		public SpriteRenderer Shadow;

		// Token: 0x0400112B RID: 4395
		[SerializeField]
		public SpriteRenderer Ellipse;

		// Token: 0x0400112C RID: 4396
		[SerializeField]
		public ParticleSystem CarpetRollFx;

		// Token: 0x0400112D RID: 4397
		[SerializeField]
		public List<SpriteRenderer> FadeOutTargets;

		// Token: 0x0400112E RID: 4398
		[SerializeField]
		public List<Transform> SliceHeadPivots;

		// Token: 0x0400112F RID: 4399
		[SerializeField]
		public List<SpriteRenderer> CarpetSlices;

		// Token: 0x04001130 RID: 4400
		[SerializeField]
		public List<SpriteRenderer> Metals;

		// Token: 0x04001131 RID: 4401
		[SerializeField]
		public List<ParticleSystem> RodFx;
	}
}
