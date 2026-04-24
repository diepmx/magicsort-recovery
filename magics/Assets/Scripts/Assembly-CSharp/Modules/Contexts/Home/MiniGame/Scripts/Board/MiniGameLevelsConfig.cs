using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000867 RID: 2151
	[CreateAssetMenu(fileName = "MiniGameLevelsConfig", menuName = "Configs/MiniGameLevelsConfig")]
	public class MiniGameLevelsConfig : ScriptableObject
	{
		// Token: 0x060045B2 RID: 17842 RVA: 0x00016D7C File Offset: 0x00014F7C
		public MiniGameStageLevelsData GetStageLevelsData(int stage)
		{
			return null;
		}

		// Token: 0x040027DC RID: 10204
		public List<MiniGameStageLevelsData> StageLevels;
	}
}
