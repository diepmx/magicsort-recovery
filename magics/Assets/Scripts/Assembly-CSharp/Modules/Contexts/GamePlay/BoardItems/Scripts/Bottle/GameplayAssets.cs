using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x02000405 RID: 1029
	[CreateAssetMenu(fileName = "GameplayAssets", menuName = "Configs/GameplayAssets")]
	public class GameplayAssets : ScriptableObject
	{
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x0000898D File Offset: 0x00006B8D
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x00008995 File Offset: 0x00006B95
		public BasicGameObject BasicGameObjectPrefab { get; private set; }
	}
}
