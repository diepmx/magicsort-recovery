using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C5 RID: 965
	public class ShuffleOrRevealBoosterView : MonoBehaviour
	{
		// Token: 0x0600158A RID: 5514 RVA: 0x00007860 File Offset: 0x00005A60
		private void OnEnable()
		{
		}

		// Token: 0x04000BA0 RID: 2976
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000BA1 RID: 2977
		[SerializeField]
		private Sprite _shuffleSprite;

		// Token: 0x04000BA2 RID: 2978
		[SerializeField]
		private Sprite _revealSprite;
	}
}
