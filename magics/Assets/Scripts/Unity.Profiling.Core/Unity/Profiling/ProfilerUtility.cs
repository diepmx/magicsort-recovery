using System.Runtime.InteropServices;

namespace Unity.Profiling
{
	[StructLayout((LayoutKind)0, Size = 1)]
	internal struct ProfilerUtility
	{
		public static byte GetProfilerMarkerDataType<T>()
		{
			return 0;
		}
	}
}
