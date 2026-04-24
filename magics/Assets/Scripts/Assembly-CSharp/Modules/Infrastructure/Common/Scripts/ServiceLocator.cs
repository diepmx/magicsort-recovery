using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts
{
	// Token: 0x020001BA RID: 442
	public static class ServiceLocator
	{
		// Token: 0x06000AD4 RID: 2772 RVA: 0x00004635 File Offset: 0x00002835
		public static bool Add<T>(T obj)
		{
			return false;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00004638 File Offset: 0x00002838
		public static bool Add<TInterface, TClass>() where TClass : TInterface, new()
		{
			return false;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0000463B File Offset: 0x0000283B
		public static bool Add<TInterface, T>(T obj) where T : TInterface, new()
		{
			return false;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x000280E4 File Offset: 0x000262E4
		public static T Get<T>() where T : class
		{
			return default(T);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x000280FC File Offset: 0x000262FC
		public static TInterface Get<TInterface, TClass>() where TClass : TInterface, new()
		{
			return default(TInterface);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0000463E File Offset: 0x0000283E
		public static bool Remove<T>()
		{
			return false;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00004641 File Offset: 0x00002841
		public static void Clear()
		{
		}

		// Token: 0x040005AE RID: 1454
		private static readonly Dictionary<Type, object> Services;
	}
}
