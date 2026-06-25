using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200061C RID: 1564
	[Token(Token = "0x200061C")]
	internal class TraceLoggingMetadataCollector
	{
		// Token: 0x06002CDE RID: 11486 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CDE")]
		[Address(RVA = "0x3EA480", Offset = "0x3E9880", VA = "0x103EA480")]
		internal TraceLoggingMetadataCollector()
		{
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CDF")]
		[Address(RVA = "0x3EA520", Offset = "0x3E9920", VA = "0x103EA520")]
		private TraceLoggingMetadataCollector(TraceLoggingMetadataCollector other, FieldMetadata group)
		{
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002CE0 RID: 11488 RVA: 0x00017718 File Offset: 0x00015918
		// (set) Token: 0x06002CE1 RID: 11489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006BE")]
		internal EventFieldTags Tags
		{
			[Token(Token = "0x6002CE0")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return EventFieldTags.None;
			}
			[Token(Token = "0x6002CE1")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002CE2 RID: 11490 RVA: 0x00017730 File Offset: 0x00015930
		[Token(Token = "0x170006BF")]
		internal int ScratchSize
		{
			[Token(Token = "0x6002CE2")]
			[Address(RVA = "0x3EA5B0", Offset = "0x3E99B0", VA = "0x103EA5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x00017748 File Offset: 0x00015948
		[Token(Token = "0x170006C0")]
		internal int DataCount
		{
			[Token(Token = "0x6002CE3")]
			[Address(RVA = "0x3EA570", Offset = "0x3E9970", VA = "0x103EA570")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06002CE4 RID: 11492 RVA: 0x00017760 File Offset: 0x00015960
		[Token(Token = "0x170006C1")]
		internal int PinCount
		{
			[Token(Token = "0x6002CE4")]
			[Address(RVA = "0x3EA590", Offset = "0x3E9990", VA = "0x103EA590")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06002CE5 RID: 11493 RVA: 0x00017778 File Offset: 0x00015978
		[Token(Token = "0x170006C2")]
		private bool BeginningBufferedArray
		{
			[Token(Token = "0x6002CE5")]
			[Address(RVA = "0x3EA560", Offset = "0x3E9960", VA = "0x103EA560")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CE6")]
		[Address(RVA = "0x3EA110", Offset = "0x3E9510", VA = "0x103EA110")]
		public TraceLoggingMetadataCollector AddGroup(string name)
		{
			return null;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CE7")]
		[Address(RVA = "0x3EA1D0", Offset = "0x3E95D0", VA = "0x103EA1D0")]
		public void AddScalar(string name, TraceLoggingDataType type)
		{
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CE8")]
		[Address(RVA = "0x3E9F50", Offset = "0x3E9350", VA = "0x103E9F50")]
		public void AddBinary(string name, TraceLoggingDataType type)
		{
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CE9")]
		[Address(RVA = "0x3E9E10", Offset = "0x3E9210", VA = "0x103E9E10")]
		public void AddArray(string name, TraceLoggingDataType type)
		{
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CEA")]
		[Address(RVA = "0x3EA300", Offset = "0x3E9700", VA = "0x103EA300")]
		public void BeginBufferedArray()
		{
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CEB")]
		[Address(RVA = "0x3EA390", Offset = "0x3E9790", VA = "0x103EA390")]
		public void EndBufferedArray()
		{
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CEC")]
		[Address(RVA = "0x3EA410", Offset = "0x3E9810", VA = "0x103EA410")]
		internal byte[] GetMetadata()
		{
			return null;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CED")]
		[Address(RVA = "0x3EA040", Offset = "0x3E9440", VA = "0x103EA040")]
		private void AddField(FieldMetadata fieldMetadata)
		{
		}

		// Token: 0x04001902 RID: 6402
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001902")]
		private readonly TraceLoggingMetadataCollector.Impl impl;

		// Token: 0x04001903 RID: 6403
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001903")]
		private readonly FieldMetadata currentGroup;

		// Token: 0x04001904 RID: 6404
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001904")]
		private int bufferedArrayFieldCount;

		// Token: 0x04001905 RID: 6405
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001905")]
		[CompilerGenerated]
		private EventFieldTags <Tags>k__BackingField;

		// Token: 0x0200061D RID: 1565
		[Token(Token = "0x200061D")]
		private class Impl
		{
			// Token: 0x06002CEE RID: 11502 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CEE")]
			[Address(RVA = "0x3E10F0", Offset = "0x3E04F0", VA = "0x103E10F0")]
			public void AddScalar(int size)
			{
			}

			// Token: 0x06002CEF RID: 11503 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CEF")]
			[Address(RVA = "0x3E1050", Offset = "0x3E0450", VA = "0x103E1050")]
			public void AddNonscalar()
			{
			}

			// Token: 0x06002CF0 RID: 11504 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CF0")]
			[Address(RVA = "0x3E11B0", Offset = "0x3E05B0", VA = "0x103E11B0")]
			public void BeginBuffered()
			{
			}

			// Token: 0x06002CF1 RID: 11505 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CF1")]
			[Address(RVA = "0x3E1320", Offset = "0x3E0720", VA = "0x103E1320")]
			public void EndBuffered()
			{
			}

			// Token: 0x06002CF2 RID: 11506 RVA: 0x00017790 File Offset: 0x00015990
			[Token(Token = "0x6002CF2")]
			[Address(RVA = "0x3E11E0", Offset = "0x3E05E0", VA = "0x103E11E0")]
			public int Encode(byte[] metadata)
			{
				return 0;
			}

			// Token: 0x06002CF3 RID: 11507 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002CF3")]
			[Address(RVA = "0x3E1330", Offset = "0x3E0730", VA = "0x103E1330")]
			public Impl()
			{
			}

			// Token: 0x04001906 RID: 6406
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001906")]
			internal readonly List<FieldMetadata> fields;

			// Token: 0x04001907 RID: 6407
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001907")]
			internal short scratchSize;

			// Token: 0x04001908 RID: 6408
			[FieldOffset(Offset = "0xE")]
			[Token(Token = "0x4001908")]
			internal sbyte dataCount;

			// Token: 0x04001909 RID: 6409
			[FieldOffset(Offset = "0xF")]
			[Token(Token = "0x4001909")]
			internal sbyte pinCount;

			// Token: 0x0400190A RID: 6410
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400190A")]
			private int bufferNesting;

			// Token: 0x0400190B RID: 6411
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400190B")]
			private bool scalar;
		}
	}
}
