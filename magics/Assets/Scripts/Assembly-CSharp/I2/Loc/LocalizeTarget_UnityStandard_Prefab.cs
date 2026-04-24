using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C5A RID: 3162
	public class LocalizeTarget_UnityStandard_Prefab : LocalizeTarget<GameObject>
	{
		// Token: 0x06006F79 RID: 28537 RVA: 0x000239AD File Offset: 0x00021BAD
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void AutoRegister()
		{
		}

		// Token: 0x06006F7A RID: 28538 RVA: 0x000239AF File Offset: 0x00021BAF
		public override bool IsValid(Localize cmp)
		{
			return false;
		}

		// Token: 0x06006F7B RID: 28539 RVA: 0x0002AFCC File Offset: 0x000291CC
		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F7C RID: 28540 RVA: 0x0002AFE4 File Offset: 0x000291E4
		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return eTermType.Text;
		}

		// Token: 0x06006F7D RID: 28541 RVA: 0x000239B2 File Offset: 0x00021BB2
		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		// Token: 0x06006F7E RID: 28542 RVA: 0x000239B5 File Offset: 0x00021BB5
		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F7F RID: 28543 RVA: 0x000239B8 File Offset: 0x00021BB8
		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		// Token: 0x06006F80 RID: 28544 RVA: 0x000239BB File Offset: 0x00021BBB
		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		// Token: 0x06006F81 RID: 28545 RVA: 0x000239C5 File Offset: 0x00021BC5
		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		// Token: 0x06006F82 RID: 28546 RVA: 0x000239C7 File Offset: 0x00021BC7
		private Transform InstantiateNewPrefab(Localize cmp, string mainTranslation)
		{
			return null;
		}
	}
}
