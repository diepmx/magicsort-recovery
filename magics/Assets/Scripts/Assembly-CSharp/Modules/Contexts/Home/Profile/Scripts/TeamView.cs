using System;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000748 RID: 1864
	public class TeamView : MonoBehaviour
	{
		// Token: 0x06003A73 RID: 14963 RVA: 0x00013406 File Offset: 0x00011606
		private void Awake()
		{
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x00013408 File Offset: 0x00011608
		public void OnEnable()
		{
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x0001340A File Offset: 0x0001160A
		private void OnDestroy()
		{
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x0001340C File Offset: 0x0001160C
		private void OnTeamsButtonSelected()
		{
		}

		// Token: 0x0400218A RID: 8586
		[SerializeField]
		private TMP_Text _teamNameText;

		// Token: 0x0400218B RID: 8587
		[SerializeField]
		private SpriteRenderer _teamBadge;

		// Token: 0x0400218C RID: 8588
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x0400218D RID: 8589
		[SerializeField]
		private Sprite _noTeamBadgeSprite;

		// Token: 0x0400218E RID: 8590
		[SerializeField]
		private Button _teamsButton;

		// Token: 0x0400218F RID: 8591
		private TeamsService _teamsService;
	}
}
