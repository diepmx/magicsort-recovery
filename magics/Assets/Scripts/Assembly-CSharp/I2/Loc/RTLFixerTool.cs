using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C77 RID: 3191
	internal class RTLFixerTool
	{
		// Token: 0x06007011 RID: 28689 RVA: 0x00023BEE File Offset: 0x00021DEE
		internal static string RemoveTashkeel(string str, out List<TashkeelLocation> tashkeelLocation)
		{
			tashkeelLocation = null;
			return null;
		}

		// Token: 0x06007012 RID: 28690 RVA: 0x00023BF4 File Offset: 0x00021DF4
		internal static char[] ReturnTashkeel(char[] letters, List<TashkeelLocation> tashkeelLocation)
		{
			return null;
		}

		// Token: 0x06007013 RID: 28691 RVA: 0x00023BF7 File Offset: 0x00021DF7
		internal static string FixLine(string str)
		{
			return null;
		}

		// Token: 0x06007014 RID: 28692 RVA: 0x00023BFA File Offset: 0x00021DFA
		internal static bool IsIgnoredCharacter(char ch)
		{
			return false;
		}

		// Token: 0x06007015 RID: 28693 RVA: 0x00023BFD File Offset: 0x00021DFD
		internal static bool IsLeadingLetter(char[] letters, int index)
		{
			return false;
		}

		// Token: 0x06007016 RID: 28694 RVA: 0x00023C00 File Offset: 0x00021E00
		internal static bool IsFinishingLetter(char[] letters, int index)
		{
			return false;
		}

		// Token: 0x06007017 RID: 28695 RVA: 0x00023C03 File Offset: 0x00021E03
		internal static bool IsMiddleLetter(char[] letters, int index)
		{
			return false;
		}

		// Token: 0x04004006 RID: 16390
		internal static bool showTashkeel;

		// Token: 0x04004007 RID: 16391
		internal static bool useHinduNumbers;
	}
}
