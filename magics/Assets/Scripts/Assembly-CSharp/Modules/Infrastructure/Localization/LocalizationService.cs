using System;
using System.Globalization;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Localization
{
	// Token: 0x0200014F RID: 335
	public class LocalizationService : IService, IInitializable, IDisposable
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00003D9D File Offset: 0x00001F9D
		// (set) Token: 0x06000805 RID: 2053 RVA: 0x00003DA5 File Offset: 0x00001FA5
		public Language Language { get; private set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00003DAE File Offset: 0x00001FAE
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00003DB6 File Offset: 0x00001FB6
		public CultureInfo CultureInfo { get; private set; }

		// Token: 0x06000808 RID: 2056 RVA: 0x00003DBF File Offset: 0x00001FBF
		public void Initialize()
		{
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00003DC1 File Offset: 0x00001FC1
		public void Dispose()
		{
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00027B44 File Offset: 0x00025D44
		private Language GetLanguage(string languageCode)
		{
			return Language.English;
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00003DC3 File Offset: 0x00001FC3
		private string GetCultureCode(Language language)
		{
			return null;
		}
	}
}
