using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Factories
{
	// Token: 0x0200009E RID: 158
	[CreateAssetMenu(fileName = "EditorItemPairs", menuName = "Factory/EditorItemPairs")]
	public class EditorItemPairs : ScriptableObject
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x00002ED8 File Offset: 0x000010D8
		public static EditorAItem GenerateItem(ItemType itemType)
		{
			return null;
		}

		// Token: 0x0400024C RID: 588
		[SerializeField]
		public List<EditorItemPair> _pairs;
	}
}
