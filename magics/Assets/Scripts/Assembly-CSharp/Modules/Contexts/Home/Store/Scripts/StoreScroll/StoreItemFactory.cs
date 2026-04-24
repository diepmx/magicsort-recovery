using System;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x02000645 RID: 1605
	[CreateAssetMenu(fileName = "StoreItemFactory", menuName = "Factory/StoreItemFactory")]
	public class StoreItemFactory : ScriptableObject
	{
		// Token: 0x06003036 RID: 12342 RVA: 0x0000FEB4 File Offset: 0x0000E0B4
		public GameObject GetBasicBundlePrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x0000FEB7 File Offset: 0x0000E0B7
		public GameObject GetBasicBundleHeaderPrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x0000FEBA File Offset: 0x0000E0BA
		public GameObject GetSpecialBundlePrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x0000FEBD File Offset: 0x0000E0BD
		public GameObject GetSpecialBundleHeaderPrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		public GameObject GetCoinBundlePrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x0600303B RID: 12347 RVA: 0x0000FEC3 File Offset: 0x0000E0C3
		public GameObject GetCoinBundleHeaderPrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x0000FEC6 File Offset: 0x0000E0C6
		public GameObject GetMoreOffersPrefab(Transform transform)
		{
			return null;
		}

		// Token: 0x04001B54 RID: 6996
		[SerializeField]
		private GameObject _basicBundlePrefab;

		// Token: 0x04001B55 RID: 6997
		[SerializeField]
		private GameObject _basicBundleHeaderPrefab;

		// Token: 0x04001B56 RID: 6998
		[SerializeField]
		private GameObject _specialBundlePrefab;

		// Token: 0x04001B57 RID: 6999
		[SerializeField]
		private GameObject _specialBundleHeaderPrefab;

		// Token: 0x04001B58 RID: 7000
		[SerializeField]
		private GameObject _coinBundlePrefab;

		// Token: 0x04001B59 RID: 7001
		[SerializeField]
		private GameObject _coinBundleHeaderPrefab;

		// Token: 0x04001B5A RID: 7002
		[SerializeField]
		private GameObject _moreOffersPrefab;
	}
}
