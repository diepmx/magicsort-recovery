using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Plaster
{
	// Token: 0x020003DE RID: 990
	public class PlasterItem : ABlockerItem
	{
		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x00007E8A File Offset: 0x0000608A
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00007E8D File Offset: 0x0000608D
		protected override void OnInitialize()
		{
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x00007E8F File Offset: 0x0000608F
		protected override void OnSpawn()
		{
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00007E91 File Offset: 0x00006091
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottleItem, int blockerVariant, bool isNewParticleEnabled)
		{
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00007E93 File Offset: 0x00006093
		protected override void OnRecycle()
		{
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00007E95 File Offset: 0x00006095
		public override void Show()
		{
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00007E97 File Offset: 0x00006097
		public override void Hide()
		{
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00007E99 File Offset: 0x00006099
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00007E9C File Offset: 0x0000609C
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00007E9F File Offset: 0x0000609F
		public override void OnNeighbourBottleCompleted()
		{
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00007EA1 File Offset: 0x000060A1
		private void Complete(bool isDelayed)
		{
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00007EA3 File Offset: 0x000060A3
		private void PlayCompleteAnimation(float delay)
		{
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00007EA5 File Offset: 0x000060A5
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00007EA8 File Offset: 0x000060A8
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00007EAB File Offset: 0x000060AB
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0002884C File Offset: 0x00026A4C
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00007EAD File Offset: 0x000060AD
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x00007EB0 File Offset: 0x000060B0
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000C45 RID: 3141
		private PlasterView _plasterView;

		// Token: 0x04000C46 RID: 3142
		private BottleItem _belongingBottle;

		// Token: 0x04000C47 RID: 3143
		private bool _isNewParticleEnabled;
	}
}
