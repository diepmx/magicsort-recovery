using System;
using System.Collections.Generic;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.WeeklyTournament.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075E RID: 1886
	public class PermanentLeaderboardElementView : BasicView
	{
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06003B5A RID: 15194 RVA: 0x00013919 File Offset: 0x00011B19
		// (set) Token: 0x06003B5B RID: 15195 RVA: 0x0001391C File Offset: 0x00011B1C
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06003B5C RID: 15196 RVA: 0x00029B44 File Offset: 0x00027D44
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x0001391E File Offset: 0x00011B1E
		public override void Initialize()
		{
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x00013920 File Offset: 0x00011B20
		public void Awake()
		{
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x00013922 File Offset: 0x00011B22
		public void SetModel(PermanentLeaderboardPlayerViewModel model)
		{
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x00013924 File Offset: 0x00011B24
		private void SetBackgrounds(bool isUser)
		{
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x00013926 File Offset: 0x00011B26
		private void ApplyUserSprites()
		{
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x00013928 File Offset: 0x00011B28
		private void ApplyCompetitorSprites()
		{
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x0001392A File Offset: 0x00011B2A
		public void OnDestroy()
		{
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x0001392C File Offset: 0x00011B2C
		public override void Recycle()
		{
		}

		// Token: 0x04002217 RID: 8727
		[SerializeField]
		private int _id;

		// Token: 0x04002218 RID: 8728
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04002219 RID: 8729
		[SerializeField]
		private RankView _rankView;

		// Token: 0x0400221A RID: 8730
		[SerializeField]
		private LeaderboardElementNameView _nameView;

		// Token: 0x0400221B RID: 8731
		[SerializeField]
		private TextMeshPro _nameText;

		// Token: 0x0400221C RID: 8732
		[SerializeField]
		private TextMeshPro _teamText;

		// Token: 0x0400221D RID: 8733
		[SerializeField]
		private TextMeshPro _score;

		// Token: 0x0400221E RID: 8734
		[SerializeField]
		private TextMeshPro _myScore;

		// Token: 0x0400221F RID: 8735
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002220 RID: 8736
		[SerializeField]
		private List<GameObject> _userObjects;

		// Token: 0x04002221 RID: 8737
		[SerializeField]
		private List<GameObject> _otherObjects;

		// Token: 0x04002222 RID: 8738
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x04002223 RID: 8739
		private string _publicId;
	}
}
