using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085C RID: 2140
	[CreateAssetMenu(fileName = "MiniGameBoardConfig", menuName = "Configs/MiniGameBoardConfig")]
	public class MiniGameBoardConfig : ScriptableObject
	{
		// Token: 0x06004538 RID: 17720 RVA: 0x00016B91 File Offset: 0x00014D91
		public MiniGameBoard GetBoardPrefabBySize(Vector2Int boardSize)
		{
			return null;
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x00029E8C File Offset: 0x0002808C
		public Vector3 GetBoardItemScaleBySize(Vector2Int boardSize)
		{
			return default(Vector3);
		}

		// Token: 0x0400278B RID: 10123
		public List<MiniGameBoardConfig.MiniGameBoardData> Boards;

		// Token: 0x02001022 RID: 4130
		[Serializable]
		public class MiniGameBoardData
		{
			// Token: 0x04004C0B RID: 19467
			public Vector2Int Size;

			// Token: 0x04004C0C RID: 19468
			public MiniGameBoard BoardPrefab;

			// Token: 0x04004C0D RID: 19469
			public float BoardItemScale;
		}
	}
}
