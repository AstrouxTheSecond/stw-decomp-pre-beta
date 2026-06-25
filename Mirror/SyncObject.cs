using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200006F RID: 111
	[Token(Token = "0x2000054")]
	public abstract class SyncObject
	{
		// Token: 0x06000364 RID: 868
		[Token(Token = "0x6000325")]
		[Address(Slot = "4")]
		public abstract void ClearChanges();

		// Token: 0x06000365 RID: 869
		[Token(Token = "0x6000326")]
		[Address(Slot = "5")]
		public abstract void OnSerializeAll(NetworkWriter writer);

		// Token: 0x06000366 RID: 870
		[Token(Token = "0x6000327")]
		[Address(Slot = "6")]
		public abstract void OnSerializeDelta(NetworkWriter writer);

		// Token: 0x06000367 RID: 871
		[Token(Token = "0x6000328")]
		[Address(Slot = "7")]
		public abstract void OnDeserializeAll(NetworkReader reader);

		// Token: 0x06000368 RID: 872
		[Token(Token = "0x6000329")]
		[Address(Slot = "8")]
		public abstract void OnDeserializeDelta(NetworkReader reader);

		// Token: 0x06000369 RID: 873
		[Token(Token = "0x600032A")]
		[Address(Slot = "9")]
		public abstract void Reset();

		// Token: 0x0600036A RID: 874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600032B")]
		[Address(RVA = "0x62A3B0", Offset = "0x6297B0", VA = "0x1062A3B0")]
		protected SyncObject()
		{
		}

		// Token: 0x0400013C RID: 316
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000101")]
		public Action OnDirty;

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000102")]
		public Func<bool> IsRecording;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000103")]
		public Func<bool> IsWritable;

		// Token: 0x02000070 RID: 112
		[Token(Token = "0x2000088")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x0600036B RID: 875 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600040B")]
			[Address(RVA = "0x62A960", Offset = "0x629D60", VA = "0x1062A960")]
			static <>c()
			{
			}

			// Token: 0x0600036C RID: 876 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600040C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x0600036D RID: 877 RVA: 0x00003318 File Offset: 0x00001518
			[Token(Token = "0x600040D")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			internal bool <.ctor>b__9_0()
			{
				return default(bool);
			}

			// Token: 0x0600036E RID: 878 RVA: 0x00003330 File Offset: 0x00001530
			[Token(Token = "0x600040E")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160")]
			internal bool <.ctor>b__9_1()
			{
				return default(bool);
			}

			// Token: 0x0400013F RID: 319
			[Token(Token = "0x400017B")]
			public static readonly SyncObject.<>c <>9;

			// Token: 0x04000140 RID: 320
			[Token(Token = "0x400017C")]
			public static Func<bool> <>9__9_0;

			// Token: 0x04000141 RID: 321
			[Token(Token = "0x400017D")]
			public static Func<bool> <>9__9_1;
		}
	}
}
