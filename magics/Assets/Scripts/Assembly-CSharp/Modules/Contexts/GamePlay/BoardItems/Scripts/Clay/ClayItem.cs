using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Clay
{
	// Token: 0x020003EE RID: 1006
	public class ClayItem : ABlockerItem
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x0000837D File Offset: 0x0000657D
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x00008380 File Offset: 0x00006580
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00008382 File Offset: 0x00006582
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00008384 File Offset: 0x00006584
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, int blockerVariant, bool isNewParticleEnabled)
		{
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00008386 File Offset: 0x00006586
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00008388 File Offset: 0x00006588
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x0000838B File Offset: 0x0000658B
		public override void Show()
		{
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x0000838D File Offset: 0x0000658D
		public override void Hide()
		{
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x0000838F File Offset: 0x0000658F
		public override void OnBottleCompleted()
		{
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00008391 File Offset: 0x00006591
		private void Complete(bool isDelayed)
		{
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00008393 File Offset: 0x00006593
		private void PlayCompleteAnimation(float delay)
		{
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00008395 File Offset: 0x00006595
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00008398 File Offset: 0x00006598
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0000839B File Offset: 0x0000659B
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00028924 File Offset: 0x00026B24
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0000839D File Offset: 0x0000659D
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x000083A0 File Offset: 0x000065A0
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000CC0 RID: 3264
		private ClayView _clayView;

		// Token: 0x04000CC1 RID: 3265
		private BottleItem _belongingBottle;

		// Token: 0x04000CC2 RID: 3266
		private bool _isNewParticleEnabled;
	}
}
