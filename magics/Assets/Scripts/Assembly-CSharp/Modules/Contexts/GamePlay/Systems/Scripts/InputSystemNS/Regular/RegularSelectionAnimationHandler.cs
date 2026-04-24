using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS.Regular
{
	// Token: 0x02000338 RID: 824
	public class RegularSelectionAnimationHandler : ISelectionAnimationHandler
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x00005A4D File Offset: 0x00003C4D
		// (set) Token: 0x06000FB1 RID: 4017 RVA: 0x00005A55 File Offset: 0x00003C55
		private Tween OriginBottleUpTween { get; set; }

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00005A5E File Offset: 0x00003C5E
		public void OnSelectAsOrigin(Selection selection)
		{
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00005A60 File Offset: 0x00003C60
		public void OnSelectAsTarget(BottleItem targetBottle, Selection selection)
		{
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00005A62 File Offset: 0x00003C62
		public void OnDeselect(Selection selection)
		{
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00005A64 File Offset: 0x00003C64
		public void ApplySelection(Selection selection)
		{
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00005A66 File Offset: 0x00003C66
		public void OnSelectionCompleted()
		{
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00005A68 File Offset: 0x00003C68
		public Tween ReverseSelection(Selection selection, BottleItem originBottle, BottleItem targetBottle, SelectionResult selectionResult)
		{
			return null;
		}

		// Token: 0x0400089B RID: 2203
		private Vector3 _originBottleInitialPosition;
	}
}
