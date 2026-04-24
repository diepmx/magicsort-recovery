using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200054E RID: 1358
	public class BadgeContainerView : BasicView
	{
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x0000DE65 File Offset: 0x0000C065
		// (set) Token: 0x0600290A RID: 10506 RVA: 0x0000DE6D File Offset: 0x0000C06D
		public override int Id { get; set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x0002937C File Offset: 0x0002757C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0000DE76 File Offset: 0x0000C076
		public override void Initialize()
		{
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x0000DE78 File Offset: 0x0000C078
		public override void Recycle()
		{
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0000DE7A File Offset: 0x0000C07A
		public void SetModel(BadgeContainerViewModel viewModel)
		{
		}

		// Token: 0x040015DE RID: 5598
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x040015DF RID: 5599
		[SerializeField]
		private List<BadgeView> _badgeViews;

		// Token: 0x040015E0 RID: 5600
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;
	}
}
