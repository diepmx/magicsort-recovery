using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.Home.UI.Chest.Scripts
{
	// Token: 0x02000718 RID: 1816
	[CreateAssetMenu(fileName = "ChestSpriteConfig", menuName = "Configs/ChestSpriteConfig")]
	public class ChestSpriteConfig : ScriptableObject
	{
		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06003914 RID: 14612 RVA: 0x00012E5F File Offset: 0x0001105F
		// (set) Token: 0x06003915 RID: 14613 RVA: 0x00012E67 File Offset: 0x00011067
		private List<ChestSpriteModel> _chestSpriteModels { get; set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06003916 RID: 14614 RVA: 0x00012E70 File Offset: 0x00011070
		// (set) Token: 0x06003917 RID: 14615 RVA: 0x00012E78 File Offset: 0x00011078
		private List<ChestSpriteLibraryModel> ChestSpriteLibraryModels { get; set; }

		// Token: 0x06003918 RID: 14616 RVA: 0x00012E81 File Offset: 0x00011081
		public Sprite GetSprite(int chestId)
		{
			return null;
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x00012E84 File Offset: 0x00011084
		public SpriteLibraryAsset GetSpriteLibrary(int chestId)
		{
			return null;
		}
	}
}
