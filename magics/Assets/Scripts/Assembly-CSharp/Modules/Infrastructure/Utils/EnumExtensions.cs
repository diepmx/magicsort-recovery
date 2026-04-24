using System;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000AE RID: 174
	public static class EnumExtensions
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x000030D4 File Offset: 0x000012D4
		public static bool ContainsFlag<TEnum>(this TEnum thisEnum, TEnum flag) where TEnum : struct, Enum
		{
			return false;
		}
	}
}
