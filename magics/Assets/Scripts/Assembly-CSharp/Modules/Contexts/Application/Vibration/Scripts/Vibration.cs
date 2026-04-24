using System;
using UnityEngine;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B4A RID: 2890
	[CreateAssetMenu(fileName = "Vibration", menuName = "Configs/Vibration")]
	public class Vibration : ScriptableObject
	{
		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060063A4 RID: 25508 RVA: 0x000206E3 File Offset: 0x0001E8E3
		public AndroidFeedbackConfig AndroidFeedbackConfig
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x060063A5 RID: 25509 RVA: 0x000206E6 File Offset: 0x0001E8E6
		public IosFeedbackConfig IosFeedbackConfig
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400397D RID: 14717
		[SerializeField]
		private AndroidFeedbackConfig _androidFeedbackConfig;

		// Token: 0x0400397E RID: 14718
		[SerializeField]
		private IosFeedbackConfig _iosFeedbackConfig;
	}
}
