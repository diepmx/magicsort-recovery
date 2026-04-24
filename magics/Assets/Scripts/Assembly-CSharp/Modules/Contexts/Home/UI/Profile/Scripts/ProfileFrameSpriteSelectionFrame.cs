using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000729 RID: 1833
	public class ProfileFrameSpriteSelectionFrame : MonoBehaviour
	{
		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06003994 RID: 14740 RVA: 0x000130AE File Offset: 0x000112AE
		// (set) Token: 0x06003995 RID: 14741 RVA: 0x000130B6 File Offset: 0x000112B6
		public ProfileFrameInfo FrameInfo { get; private set; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06003996 RID: 14742 RVA: 0x000130BF File Offset: 0x000112BF
		// (set) Token: 0x06003997 RID: 14743 RVA: 0x000130C7 File Offset: 0x000112C7
		public bool IsLocked { get; private set; }

		// Token: 0x06003998 RID: 14744 RVA: 0x000130D0 File Offset: 0x000112D0
		public void Initialize(ProfileFrameInfo frameInfo, bool isLocked)
		{
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x000130D2 File Offset: 0x000112D2
		private void Awake()
		{
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x000130D4 File Offset: 0x000112D4
		private void OnDestroy()
		{
		}

		// Token: 0x0600399B RID: 14747 RVA: 0x000130D6 File Offset: 0x000112D6
		private void OnFrameClicked()
		{
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x000130D8 File Offset: 0x000112D8
		public void SetFrameActive(bool isActive)
		{
		}

		// Token: 0x040020D9 RID: 8409
		[SerializeField]
		private Button _button;

		// Token: 0x040020DA RID: 8410
		[SerializeField]
		private ProfileFrameView _frameView;

		// Token: 0x040020DB RID: 8411
		[SerializeField]
		private SpriteRenderer _selectionFrameSpriteRenderer;

		// Token: 0x040020DC RID: 8412
		[SerializeField]
		private Transform _lock;

		// Token: 0x040020DD RID: 8413
		[SerializeField]
		private Transform _timer;

		// Token: 0x040020E0 RID: 8416
		public Action<ProfileFrameInfo> OnFrameSelected;
	}
}
