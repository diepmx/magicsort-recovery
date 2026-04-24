using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200056A RID: 1386
	public class TeamLeaderboardView : BasicView
	{
		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		// (set) Token: 0x060029DB RID: 10715 RVA: 0x0000E0FC File Offset: 0x0000C2FC
		public override int Id { get; set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x00029424 File Offset: 0x00027624
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x0000E105 File Offset: 0x0000C305
		public override void Initialize()
		{
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x0000E107 File Offset: 0x0000C307
		public override void Recycle()
		{
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x0000E109 File Offset: 0x0000C309
		public void SetTeamData(LeaderboardTeam data, int rank)
		{
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x0000E10B File Offset: 0x0000C30B
		private void Awake()
		{
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x0000E10D File Offset: 0x0000C30D
		private void OnDestroy()
		{
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x0000E10F File Offset: 0x0000C30F
		private void OnButtonSelected()
		{
		}

		// Token: 0x0400168F RID: 5775
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x04001690 RID: 5776
		[SerializeField]
		private TMP_Text _rankText;

		// Token: 0x04001691 RID: 5777
		[SerializeField]
		private TMP_Text _nameText;

		// Token: 0x04001692 RID: 5778
		[SerializeField]
		private TMP_Text _capacityText;

		// Token: 0x04001693 RID: 5779
		[SerializeField]
		private TMP_Text _scoreText;

		// Token: 0x04001694 RID: 5780
		[SerializeField]
		private SpriteRenderer _teamBadge;

		// Token: 0x04001695 RID: 5781
		[SerializeField]
		private GameObject[] _rankBgs;

		// Token: 0x04001696 RID: 5782
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x04001697 RID: 5783
		[SerializeField]
		private Button _button;

		// Token: 0x04001698 RID: 5784
		private TeamsService _teamsService;

		// Token: 0x04001699 RID: 5785
		private string _teamId;
	}
}
