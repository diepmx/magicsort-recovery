using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.InLevelSettings.Scripts
{
	// Token: 0x02000306 RID: 774
	public class SpriteSetterByDifficultyType : MonoBehaviour
	{
		// Token: 0x06000E37 RID: 3639 RVA: 0x000055A1 File Offset: 0x000037A1
		public void SetSpriteByDifficultyType(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x04000739 RID: 1849
		[SerializeField]
		private Sprite _regularSprite;

		// Token: 0x0400073A RID: 1850
		[SerializeField]
		private Sprite _hardSprite;

		// Token: 0x0400073B RID: 1851
		[SerializeField]
		private Sprite _superHardSprite;

		// Token: 0x0400073C RID: 1852
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
