using System;
using Modules.Contexts.Home.Journey.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.Scaler;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x02000951 RID: 2385
	public class JourneyCloudElementView : JourneyElementView
	{
		// Token: 0x06004FB6 RID: 20406 RVA: 0x00019FFE File Offset: 0x000181FE
		public override void Initialize()
		{
		}

		// Token: 0x06004FB7 RID: 20407 RVA: 0x0001A000 File Offset: 0x00018200
		private void Awake()
		{
		}

		// Token: 0x06004FB8 RID: 20408 RVA: 0x0001A002 File Offset: 0x00018202
		public override void SetModel(IJourneyItemViewModel journeyItemViewModel)
		{
		}

		// Token: 0x04002DCF RID: 11727
		[SerializeField]
		private UIElementScaler _uiElementScaler;
	}
}
