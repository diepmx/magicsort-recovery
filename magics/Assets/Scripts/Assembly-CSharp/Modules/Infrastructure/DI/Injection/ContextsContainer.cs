using System;

namespace Modules.Infrastructure.DI.Injection
{
	// Token: 0x02000142 RID: 322
	public static class ContextsContainer
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00003D3B File Offset: 0x00001F3B
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x00003D42 File Offset: 0x00001F42
		public static SceneContext EditorContext { get; set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00003D4A File Offset: 0x00001F4A
		public static bool IsHomeContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00003D4D File Offset: 0x00001F4D
		public static bool IsGamePlayContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00003D50 File Offset: 0x00001F50
		public static bool IsDailyContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00003D53 File Offset: 0x00001F53
		public static bool IsApplicationContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00003D56 File Offset: 0x00001F56
		public static bool IsEditorContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400043C RID: 1084
		public static SceneContext CurrentContext;

		// Token: 0x0400043D RID: 1085
		public static SceneContext ApplicationContext;

		// Token: 0x0400043E RID: 1086
		public static SceneContext HomeContext;

		// Token: 0x0400043F RID: 1087
		public static SceneContext GamePlayContext;

		// Token: 0x04000440 RID: 1088
		public static SceneContext DailyContext;
	}
}
