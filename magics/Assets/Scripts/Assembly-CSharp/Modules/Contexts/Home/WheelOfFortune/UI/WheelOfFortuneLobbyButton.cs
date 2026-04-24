using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.WheelOfFortune.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.UI
{
	// Token: 0x020004C6 RID: 1222
	public class WheelOfFortuneLobbyButton : MonoBehaviour
	{
		// Token: 0x06002329 RID: 9001 RVA: 0x0000BE89 File Offset: 0x0000A089
		private void Awake()
		{
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x0000BE8B File Offset: 0x0000A08B
		private void OnDestroy()
		{
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x0000BE8D File Offset: 0x0000A08D
		private void OnEnable()
		{
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x0000BE8F File Offset: 0x0000A08F
		private void OnButtonClick()
		{
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x0000BE91 File Offset: 0x0000A091
		public void UpdateState()
		{
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x0000BE93 File Offset: 0x0000A093
		private void SetWheelLastSeenValue()
		{
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x0000BE95 File Offset: 0x0000A095
		private void ResetAllViews()
		{
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x0000BE97 File Offset: 0x0000A097
		private void SetWheelCurrentValue()
		{
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x0000BE99 File Offset: 0x0000A099
		private void SetProgressTextLastSeenValue()
		{
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x0000BE9B File Offset: 0x0000A09B
		private void SetProgressTextCurrentValue()
		{
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x0000BE9D File Offset: 0x0000A09D
		[Button]
		public Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		private Tween ShowSpinAlertAnimation()
		{
			return null;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x0000BEA3 File Offset: 0x0000A0A3
		private Tween ProgressAnimation(int previous, int current, int max)
		{
			return null;
		}

		// Token: 0x040012CA RID: 4810
		[SerializeField]
		private Button _button;

		// Token: 0x040012CB RID: 4811
		[SerializeField]
		private Timer _timer;

		// Token: 0x040012CC RID: 4812
		[SerializeField]
		private Transform _spinAlertView;

		// Token: 0x040012CD RID: 4813
		[SerializeField]
		private Transform _wheelProgressView;

		// Token: 0x040012CE RID: 4814
		[SerializeField]
		private WheelOfFortuneLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x040012CF RID: 4815
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x040012D0 RID: 4816
		[SerializeField]
		private List<Transform> _wheelsIcons;

		// Token: 0x040012D1 RID: 4817
		[SerializeField]
		private GameObject _root;

		// Token: 0x040012D2 RID: 4818
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x040012D3 RID: 4819
		private WheelOfFortuneService _service;

		// Token: 0x040012D4 RID: 4820
		private Transform _currentWheel;
	}
}
