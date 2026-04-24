using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x0200034B RID: 843
	public class MagicBottleInGameManager : MonoBehaviour, IDisposable
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x00006757 File Offset: 0x00004957
		// (set) Token: 0x060011B5 RID: 4533 RVA: 0x0000675F File Offset: 0x0000495F
		private BottleCollections BottleCollections { get; set; }

		// Token: 0x060011B6 RID: 4534 RVA: 0x00006768 File Offset: 0x00004968
		public void Initialize(BottleCollections bottleCollections)
		{
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0000676A File Offset: 0x0000496A
		public void AddMagicBottleAndHide()
		{
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0000676C File Offset: 0x0000496C
		public Tween PlayMagicBottleAnimations(int bottleRowCount, int highestBottleCountInOneRow)
		{
			return null;
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0000676F File Offset: 0x0000496F
		public void Dispose()
		{
		}

		// Token: 0x040009D1 RID: 2513
		[SerializeField]
		private PillowView _pillowView;

		// Token: 0x040009D2 RID: 2514
		private BottleItem _magicBottleComponent;
	}
}
