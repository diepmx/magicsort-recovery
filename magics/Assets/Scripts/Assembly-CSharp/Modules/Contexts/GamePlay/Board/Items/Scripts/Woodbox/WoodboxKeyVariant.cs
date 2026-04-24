using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Key;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000433 RID: 1075
	[Serializable]
	public class WoodboxKeyVariant
	{
		// Token: 0x04000E75 RID: 3701
		[SerializeField]
		public int WoodBoxKeyVariantId;

		// Token: 0x04000E76 RID: 3702
		[SerializeField]
		public KeyAnimationConfig Config;

		// Token: 0x04000E77 RID: 3703
		[SerializeField]
		public SpriteLibrary KeyLibrary;

		// Token: 0x04000E78 RID: 3704
		[SerializeField]
		public bool HasSeparateGlow;

		// Token: 0x04000E79 RID: 3705
		[SerializeField]
		public Transform KeyGlow;
	}
}
