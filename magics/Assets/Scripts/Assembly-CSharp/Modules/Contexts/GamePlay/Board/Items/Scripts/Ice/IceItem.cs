using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ice
{
	// Token: 0x0200045D RID: 1117
	public class IceItem : ABlockerItem
	{
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x00009FC5 File Offset: 0x000081C5
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00009FC8 File Offset: 0x000081C8
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x00009FCA File Offset: 0x000081CA
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x00009FCC File Offset: 0x000081CC
		public void Prepare(Vector3 viewOffset, Sorting sorting, int width, int id, BottleItem rootBottle, List<BottleItem> belongingBottles, bool useShadow, bool isNewParticleEnabled)
		{
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x00009FCE File Offset: 0x000081CE
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x00009FD0 File Offset: 0x000081D0
		public int GetId()
		{
			return 0;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00009FD3 File Offset: 0x000081D3
		public override void Show()
		{
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x00009FD5 File Offset: 0x000081D5
		public override void Hide()
		{
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x00009FD7 File Offset: 0x000081D7
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x00009FDA File Offset: 0x000081DA
		public void OnPreBottleComplete(BottleItem bottleItem)
		{
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x00009FDC File Offset: 0x000081DC
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00009FDE File Offset: 0x000081DE
		private void Complete(bool startImmediately = false)
		{
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x00009FE0 File Offset: 0x000081E0
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00009FE2 File Offset: 0x000081E2
		public void MarkAsBeingFilled(BottleItem bottleItem)
		{
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x00009FE4 File Offset: 0x000081E4
		public void UnmarkAsBeingFilled(BottleItem bottleItem)
		{
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00009FE6 File Offset: 0x000081E6
		private void PlayRevealAnimationOrdered(bool startImmediately = false)
		{
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00009FE8 File Offset: 0x000081E8
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00009FEB File Offset: 0x000081EB
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x00009FEE File Offset: 0x000081EE
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x00009FF0 File Offset: 0x000081F0
		public int GetBelongingBottleCount()
		{
			return 0;
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x00028E24 File Offset: 0x00027024
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x00009FF3 File Offset: 0x000081F3
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x00009FF6 File Offset: 0x000081F6
		public override void OnRevealSelected()
		{
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x00009FF8 File Offset: 0x000081F8
		public override void OnRevealDeselected()
		{
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x00009FFA File Offset: 0x000081FA
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000FE3 RID: 4067
		private IceView _iceView;

		// Token: 0x04000FE4 RID: 4068
		private BottleItem _rootBottle;

		// Token: 0x04000FE5 RID: 4069
		private List<BottleItem> _belongingBottles;

		// Token: 0x04000FE6 RID: 4070
		private int _id;

		// Token: 0x04000FE7 RID: 4071
		private int _width;

		// Token: 0x04000FE8 RID: 4072
		private int _completedBottleIndex;

		// Token: 0x04000FE9 RID: 4073
		private IceConfig _iceConfig;

		// Token: 0x04000FEA RID: 4074
		private List<BottleItem> _activeBottleFillers;

		// Token: 0x04000FEB RID: 4075
		private SortingService _sortingService;

		// Token: 0x04000FEC RID: 4076
		private bool _isNewParticleEnabled;
	}
}
