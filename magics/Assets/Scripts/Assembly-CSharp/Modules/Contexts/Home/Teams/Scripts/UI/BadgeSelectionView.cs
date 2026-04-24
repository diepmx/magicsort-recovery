using System;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000552 RID: 1362
	public class BadgeSelectionView : MonoBehaviour
	{
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x0600291F RID: 10527 RVA: 0x0000DECE File Offset: 0x0000C0CE
		// (remove) Token: 0x06002920 RID: 10528 RVA: 0x0000DED0 File Offset: 0x0000C0D0
		public event Action OnClosed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0000DED2 File Offset: 0x0000C0D2
		private void Awake()
		{
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x0000DED4 File Offset: 0x0000C0D4
		private void OnDestroy()
		{
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x0000DED6 File Offset: 0x0000C0D6
		public void Show(int selectedBadgeId = -1)
		{
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x0000DEDA File Offset: 0x0000C0DA
		private void InitializeScrollView(int selectedBadgeId = -1)
		{
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x0000DEDC File Offset: 0x0000C0DC
		public void Hide()
		{
		}

		// Token: 0x040015E6 RID: 5606
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x040015E7 RID: 5607
		[SerializeField]
		private Button[] _closeButtons;

		// Token: 0x040015E8 RID: 5608
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040015E9 RID: 5609
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040015EA RID: 5610
		[SerializeField]
		private BadgeContainerViewAdapter _containerViewAdapter;

		// Token: 0x040015EB RID: 5611
		private const int ItemPerLine = 4;
	}
}
