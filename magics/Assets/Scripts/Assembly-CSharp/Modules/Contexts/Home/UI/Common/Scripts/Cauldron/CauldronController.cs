using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x02000711 RID: 1809
	public class CauldronController : MonoBehaviour
	{
		// Token: 0x060038EF RID: 14575 RVA: 0x00012DA9 File Offset: 0x00010FA9
		public void Initialize()
		{
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x00012DAB File Offset: 0x00010FAB
		public Sequence PlayLevelTextChangeAnimations(int level, LevelDifficultyType levelDifficulty)
		{
			return null;
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x00012DAE File Offset: 0x00010FAE
		public void Prepare(int level, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x04002063 RID: 8291
		[SerializeField]
		private CauldronLevelText _cauldronLevelText;
	}
}
