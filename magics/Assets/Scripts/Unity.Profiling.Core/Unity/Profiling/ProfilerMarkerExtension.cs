using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Unity.Profiling
{
	public static class ProfilerMarkerExtension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, int metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, uint metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, long metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, ulong metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, float metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, double metadata)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Conditional("ENABLE_PROFILER")]
		public static void Begin(this ProfilerMarker marker, string metadata)
		{
		}
	}
}
