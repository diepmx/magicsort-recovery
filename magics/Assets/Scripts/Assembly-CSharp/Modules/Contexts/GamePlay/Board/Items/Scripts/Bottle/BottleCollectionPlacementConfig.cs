using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Bottle
{
	// Token: 0x02000482 RID: 1154
	[CreateAssetMenu(fileName = "Configs/BottleCollectionPlacementConfig", menuName = "Configs/BottleCollectionPlacementConfig")]
	public class BottleCollectionPlacementConfig : ScriptableObject
	{
		// Token: 0x04001135 RID: 4405
		public int DefaultBottleHeight;

		// Token: 0x04001136 RID: 4406
		public int DistanceBetweenRowsAsUnit;
	}
}
