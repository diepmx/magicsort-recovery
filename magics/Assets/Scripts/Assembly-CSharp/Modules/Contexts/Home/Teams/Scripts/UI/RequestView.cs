using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200056D RID: 1389
	public class RequestView : BasicView
	{
		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x0000E145 File Offset: 0x0000C345
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x0000E14D File Offset: 0x0000C34D
		public override int Id { get; set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060029F2 RID: 10738 RVA: 0x00029454 File Offset: 0x00027654
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x0000E156 File Offset: 0x0000C356
		public override void Initialize()
		{
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x0000E158 File Offset: 0x0000C358
		public override void Recycle()
		{
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x0000E15A File Offset: 0x0000C35A
		public void SetRequest(TeamJoinRequestInfo request)
		{
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x0000E15C File Offset: 0x0000C35C
		private void OnEnable()
		{
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x0000E15E File Offset: 0x0000C35E
		private void OnDisable()
		{
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x0000E160 File Offset: 0x0000C360
		private void OnAcceptButtonSelected()
		{
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x0000E162 File Offset: 0x0000C362
		private void OnRejectButtonSelected()
		{
		}

		// Token: 0x0400169E RID: 5790
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x0400169F RID: 5791
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x040016A0 RID: 5792
		[SerializeField]
		private TMP_Text _name;

		// Token: 0x040016A1 RID: 5793
		[SerializeField]
		private TMP_Text _level;

		// Token: 0x040016A2 RID: 5794
		[SerializeField]
		private Button _acceptButton;

		// Token: 0x040016A3 RID: 5795
		[SerializeField]
		private Button _rejectButton;

		// Token: 0x040016A4 RID: 5796
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x040016A5 RID: 5797
		[SerializeField]
		private ProfileNameStyleView _profileNameStyleView;

		// Token: 0x040016A6 RID: 5798
		private TeamJoinRequestInfo _request;
	}
}
