using System;
using Modules.Contexts.GamePlay.Levels.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000310 RID: 784
	public class PlayOnTagView : MonoBehaviour
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x0000563F File Offset: 0x0000383F
		public void PlayAnimation(StuckType stuckType)
		{
		}

		// Token: 0x040007C5 RID: 1989
		[SerializeField]
		private Animator _animator;

		// Token: 0x040007C6 RID: 1990
		[SerializeField]
		private string _shakeAnimationKey;

		// Token: 0x040007C7 RID: 1991
		[SerializeField]
		private Sprite _extraBottleSprite;

		// Token: 0x040007C8 RID: 1992
		[SerializeField]
		private Sprite _timeIsUpSprite;

		// Token: 0x040007C9 RID: 1993
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
