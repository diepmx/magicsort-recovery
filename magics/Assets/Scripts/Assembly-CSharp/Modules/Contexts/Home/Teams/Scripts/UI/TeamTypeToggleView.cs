using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000589 RID: 1417
	public class TeamTypeToggleView : MonoBehaviour
	{
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002ABB RID: 10939 RVA: 0x0000E405 File Offset: 0x0000C605
		// (set) Token: 0x06002ABC RID: 10940 RVA: 0x0000E40D File Offset: 0x0000C60D
		public bool IsTeamOpen { get; private set; }

		// Token: 0x06002ABD RID: 10941 RVA: 0x0000E416 File Offset: 0x0000C616
		public void Initialize()
		{
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x0000E418 File Offset: 0x0000C618
		public void Dispose()
		{
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x0000E41A File Offset: 0x0000C61A
		private void OnTeamTypeToggleSelected()
		{
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x0000E41C File Offset: 0x0000C61C
		public void SetTeamType(bool isOpen, bool animate = true)
		{
		}

		// Token: 0x0400175A RID: 5978
		[SerializeField]
		private Button _teamTypeToggle;

		// Token: 0x0400175B RID: 5979
		[SerializeField]
		private Transform _teamTypeToggleTransform;

		// Token: 0x0400175C RID: 5980
		[SerializeField]
		private Transform _teamTypeOpenTransform;

		// Token: 0x0400175D RID: 5981
		[SerializeField]
		private Transform _teamTypeClosedTransform;

		// Token: 0x0400175E RID: 5982
		[SerializeField]
		private SpriteRenderer _toggleSpriteOpen;

		// Token: 0x0400175F RID: 5983
		[SerializeField]
		private SpriteRenderer _toggleSpriteClosed;

		// Token: 0x04001760 RID: 5984
		[SerializeField]
		private TMP_Text _openText;

		// Token: 0x04001761 RID: 5985
		[SerializeField]
		private TMP_Text _closedText;
	}
}
