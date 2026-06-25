using System;
using System.Threading;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000621 RID: 1569
	[Token(Token = "0x2000621")]
	internal class ActivityTracker
	{
		// Token: 0x06002D07 RID: 11527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D07")]
		[Address(RVA = "0x421880", Offset = "0x420C80", VA = "0x10421880")]
		public void OnStart(string providerName, string activityName, int task, ref Guid activityId, ref Guid relatedActivityId, EventActivityOptions options)
		{
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D08")]
		[Address(RVA = "0x421D40", Offset = "0x421140", VA = "0x10421D40")]
		public void OnStop(string providerName, string activityName, int task, ref Guid activityId)
		{
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D09")]
		[Address(RVA = "0x4216F0", Offset = "0x420AF0", VA = "0x104216F0")]
		public void Enable()
		{
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002D0A RID: 11530 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006CA")]
		public static ActivityTracker Instance
		{
			[Token(Token = "0x6002D0A")]
			[Address(RVA = "0x422090", Offset = "0x421490", VA = "0x10422090")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D0B")]
		[Address(RVA = "0x421770", Offset = "0x420B70", VA = "0x10421770")]
		private ActivityTracker.ActivityInfo FindActiveActivity(string name, ActivityTracker.ActivityInfo startLocation)
		{
			return null;
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002D0C")]
		[Address(RVA = "0x4217B0", Offset = "0x420BB0", VA = "0x104217B0")]
		private string NormalizeActivityName(string providerName, string activityName, int task)
		{
			return null;
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D0D")]
		[Address(RVA = "0x421600", Offset = "0x420A00", VA = "0x10421600")]
		private void ActivityChanging(AsyncLocalValueChangedArgs<ActivityTracker.ActivityInfo> args)
		{
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D0E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ActivityTracker()
		{
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002D0F")]
		[Address(RVA = "0x422030", Offset = "0x421430", VA = "0x10422030")]
		static ActivityTracker()
		{
		}

		// Token: 0x04001919 RID: 6425
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001919")]
		private AsyncLocal<ActivityTracker.ActivityInfo> m_current;

		// Token: 0x0400191A RID: 6426
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400191A")]
		private bool m_checkedForEnable;

		// Token: 0x0400191B RID: 6427
		[Token(Token = "0x400191B")]
		private static ActivityTracker s_activityTrackerInstance;

		// Token: 0x0400191C RID: 6428
		[Token(Token = "0x400191C")]
		private static long m_nextId;

		// Token: 0x02000622 RID: 1570
		[Token(Token = "0x2000622")]
		private class ActivityInfo
		{
			// Token: 0x06002D10 RID: 11536 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D10")]
			[Address(RVA = "0x421500", Offset = "0x420900", VA = "0x10421500")]
			public ActivityInfo(string name, long uniqueId, ActivityTracker.ActivityInfo creator, Guid activityIDToRestore, EventActivityOptions options)
			{
			}

			// Token: 0x170006CB RID: 1739
			// (get) Token: 0x06002D11 RID: 11537 RVA: 0x00017808 File Offset: 0x00015A08
			[Token(Token = "0x170006CB")]
			public Guid ActivityId
			{
				[Token(Token = "0x6002D11")]
				[Address(RVA = "0x4215E0", Offset = "0x4209E0", VA = "0x104215E0")]
				get
				{
					return default(Guid);
				}
			}

			// Token: 0x06002D12 RID: 11538 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002D12")]
			[Address(RVA = "0x421220", Offset = "0x420620", VA = "0x10421220")]
			public static string Path(ActivityTracker.ActivityInfo activityInfo)
			{
				return null;
			}

			// Token: 0x06002D13 RID: 11539 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002D13")]
			[Address(RVA = "0x4212A0", Offset = "0x4206A0", VA = "0x104212A0", Slot = "3")]
			public override string ToString()
			{
				return null;
			}

			// Token: 0x06002D14 RID: 11540 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002D14")]
			[Address(RVA = "0x4211B0", Offset = "0x4205B0", VA = "0x104211B0")]
			public static string LiveActivities(ActivityTracker.ActivityInfo list)
			{
				return null;
			}

			// Token: 0x06002D15 RID: 11541 RVA: 0x00017820 File Offset: 0x00015A20
			[Token(Token = "0x6002D15")]
			[Address(RVA = "0x4210B0", Offset = "0x4204B0", VA = "0x104210B0")]
			public bool CanBeOrphan()
			{
				return default(bool);
			}

			// Token: 0x06002D16 RID: 11542 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D16")]
			[Address(RVA = "0x4210C0", Offset = "0x4204C0", VA = "0x104210C0")]
			private void CreateActivityPathGuid(out Guid idRet, out int activityPathGuidOffset)
			{
			}

			// Token: 0x06002D17 RID: 11543 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D17")]
			[Address(RVA = "0x421160", Offset = "0x420560", VA = "0x10421160")]
			private unsafe void CreateOverflowGuid(Guid* outPtr)
			{
			}

			// Token: 0x06002D18 RID: 11544 RVA: 0x00017838 File Offset: 0x00015A38
			[Token(Token = "0x6002D18")]
			[Address(RVA = "0x420FA0", Offset = "0x4203A0", VA = "0x10420FA0")]
			private unsafe static int AddIdToGuid(Guid* outPtr, int whereToAddId, uint id, bool overflow = false)
			{
				return 0;
			}

			// Token: 0x06002D19 RID: 11545 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002D19")]
			[Address(RVA = "0x4214D0", Offset = "0x4208D0", VA = "0x104214D0")]
			private unsafe static void WriteNibble(ref byte* ptr, byte* endPtr, uint value)
			{
			}

			// Token: 0x0400191D RID: 6429
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400191D")]
			internal readonly string m_name;

			// Token: 0x0400191E RID: 6430
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400191E")]
			private readonly long m_uniqueId;

			// Token: 0x0400191F RID: 6431
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400191F")]
			internal readonly Guid m_guid;

			// Token: 0x04001920 RID: 6432
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4001920")]
			internal readonly int m_activityPathGuidOffset;

			// Token: 0x04001921 RID: 6433
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4001921")]
			internal readonly int m_level;

			// Token: 0x04001922 RID: 6434
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4001922")]
			internal readonly EventActivityOptions m_eventOptions;

			// Token: 0x04001923 RID: 6435
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4001923")]
			internal long m_lastChildID;

			// Token: 0x04001924 RID: 6436
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4001924")]
			internal int m_stopped;

			// Token: 0x04001925 RID: 6437
			[FieldOffset(Offset = "0x44")]
			[Token(Token = "0x4001925")]
			internal readonly ActivityTracker.ActivityInfo m_creator;

			// Token: 0x04001926 RID: 6438
			[FieldOffset(Offset = "0x48")]
			[Token(Token = "0x4001926")]
			internal readonly Guid m_activityIdToRestore;
		}
	}
}
