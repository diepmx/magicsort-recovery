using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200072C RID: 1836
	public class ProfileNameStyleSelectionFrame : MonoBehaviour
	{
		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060039AE RID: 14766 RVA: 0x0001311E File Offset: 0x0001131E
		// (set) Token: 0x060039AF RID: 14767 RVA: 0x00013126 File Offset: 0x00011326
		public ProfileNameStyleInfo NameStyleInfo { get; private set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060039B0 RID: 14768 RVA: 0x0001312F File Offset: 0x0001132F
		// (set) Token: 0x060039B1 RID: 14769 RVA: 0x00013137 File Offset: 0x00011337
		public bool IsLocked { get; private set; }

		// Token: 0x060039B2 RID: 14770 RVA: 0x00013140 File Offset: 0x00011340
		public void Initialize(ProfileNameStyleInfo nameStyleInfo, bool isLocked, string playerName)
		{
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x00013142 File Offset: 0x00011342
		private void Awake()
		{
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x00013144 File Offset: 0x00011344
		private void OnDestroy()
		{
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x00013146 File Offset: 0x00011346
		private void OnFrameClicked()
		{
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x00013148 File Offset: 0x00011348
		public void SetFrameActive(bool isActive)
		{
		}

		// Token: 0x040020E6 RID: 8422
		[SerializeField]
		private Button _button;

		// Token: 0x040020E7 RID: 8423
		[SerializeField]
		private ProfileNameStyleView _nameStyleView;

		// Token: 0x040020E8 RID: 8424
		[SerializeField]
		private SpriteRenderer _selectionFrameSpriteRenderer;

		// Token: 0x040020E9 RID: 8425
		[SerializeField]
		private Transform _lock;

		// Token: 0x040020EA RID: 8426
		[SerializeField]
		private Transform _timer;

		// Token: 0x040020ED RID: 8429
		public Action<ProfileNameStyleInfo> OnFrameSelected;
	}
}
