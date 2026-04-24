using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000585 RID: 1413
	public class TeamSummaryView : BasicView
	{
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		// (set) Token: 0x06002AA5 RID: 10917 RVA: 0x0000E3AC File Offset: 0x0000C5AC
		public override int Id { get; set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002AA6 RID: 10918 RVA: 0x00029484 File Offset: 0x00027684
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0000E3B5 File Offset: 0x0000C5B5
		public override void Initialize()
		{
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x0000E3B7 File Offset: 0x0000C5B7
		public override void Recycle()
		{
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x0000E3B9 File Offset: 0x0000C5B9
		public void SetModel(TeamViewModel teamData)
		{
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0000E3BB File Offset: 0x0000C5BB
		private void Awake()
		{
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x0000E3BD File Offset: 0x0000C5BD
		private void OnDestroy()
		{
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0000E3BF File Offset: 0x0000C5BF
		private void OnInfoButtonSelected()
		{
		}

		// Token: 0x0400174E RID: 5966
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x0400174F RID: 5967
		[SerializeField]
		private TMP_Text _nameText;

		// Token: 0x04001750 RID: 5968
		[SerializeField]
		private SpriteRenderer _teamIcon;

		// Token: 0x04001751 RID: 5969
		[SerializeField]
		private TMP_Text _capacityText;

		// Token: 0x04001752 RID: 5970
		[SerializeField]
		private Button _infoButton;

		// Token: 0x04001753 RID: 5971
		[SerializeField]
		private TeamsBadgeConfig _badgeConfig;

		// Token: 0x04001754 RID: 5972
		[SerializeField]
		private GameObject _pendingContainer;

		// Token: 0x04001756 RID: 5974
		private TeamViewModel _team;
	}
}
