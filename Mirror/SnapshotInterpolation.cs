using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000063 RID: 99
	[Token(Token = "0x200004F")]
	public static class SnapshotInterpolation
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x629BC0", Offset = "0x628FC0", VA = "0x10629BC0")]
		public static double Timescale(double drift, double catchupSpeed, double slowdownSpeed, double catchupNegativeThreshold, double catchupPositiveThreshold)
		{
			return 0.0;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x629B70", Offset = "0x628F70", VA = "0x10629B70")]
		public static double DynamicAdjustment(double sendInterval, double jitterStandardDeviation, double dynamicAdjustmentTolerance)
		{
			return 0.0;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0xB82E20", Offset = "0xB82220", VA = "0x10B82E20")]
		public static bool InsertIfNotExists<T>(SortedList<double, T> buffer, T snapshot) where T : Snapshot
		{
			return default(bool);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x2ED470", Offset = "0x2EC870", VA = "0x102ED470")]
		public static void InsertAndAdjust<T>(SortedList<double, T> buffer, T snapshot, ref double localTimeline, ref double localTimescale, float sendInterval, double bufferTime, double catchupSpeed, double slowdownSpeed, ref ExponentialMovingAverage driftEma, float catchupNegativeThreshold, float catchupPositiveThreshold, ref ExponentialMovingAverage deliveryTimeEma) where T : Snapshot
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x2ED8C0", Offset = "0x2ECCC0", VA = "0x102ED8C0")]
		public static void Sample<T>(SortedList<double, T> buffer, double localTimeline, out int from, out int to, out double t) where T : Snapshot
		{
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x629BA0", Offset = "0x628FA0", VA = "0x10629BA0")]
		public static void StepTime(double deltaTime, ref double localTimeline, double localTimescale)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x2EDE00", Offset = "0x2ED200", VA = "0x102EDE00")]
		public static void StepInterpolation<T>(SortedList<double, T> buffer, double localTimeline, out T fromSnapshot, out T toSnapshot, out double t) where T : Snapshot
		{
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x2EE080", Offset = "0x2ED480", VA = "0x102EE080")]
		public static void Step<T>(SortedList<double, T> buffer, double deltaTime, ref double localTimeline, double localTimescale, out T fromSnapshot, out T toSnapshot, out double t) where T : Snapshot
		{
		}
	}
}
