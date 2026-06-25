using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200061E RID: 1566
	[Token(Token = "0x200061E")]
	internal abstract class TraceLoggingTypeInfo
	{
		// Token: 0x06002CF4 RID: 11508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CF4")]
		[Address(RVA = "0x3EA740", Offset = "0x3E9B40", VA = "0x103EA740")]
		internal TraceLoggingTypeInfo(Type dataType)
		{
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CF5")]
		[Address(RVA = "0x3EA5D0", Offset = "0x3E99D0", VA = "0x103EA5D0")]
		internal TraceLoggingTypeInfo(Type dataType, string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags)
		{
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06002CF6 RID: 11510 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006C3")]
		public string Name
		{
			[Token(Token = "0x6002CF6")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002CF7 RID: 11511 RVA: 0x000177A8 File Offset: 0x000159A8
		[Token(Token = "0x170006C4")]
		public EventLevel Level
		{
			[Token(Token = "0x6002CF7")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return EventLevel.LogAlways;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002CF8 RID: 11512 RVA: 0x000177C0 File Offset: 0x000159C0
		[Token(Token = "0x170006C5")]
		public EventOpcode Opcode
		{
			[Token(Token = "0x6002CF8")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return EventOpcode.Info;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002CF9 RID: 11513 RVA: 0x000177D8 File Offset: 0x000159D8
		[Token(Token = "0x170006C6")]
		public EventKeywords Keywords
		{
			[Token(Token = "0x6002CF9")]
			[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
			get
			{
				return EventKeywords.None;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06002CFA RID: 11514 RVA: 0x000177F0 File Offset: 0x000159F0
		[Token(Token = "0x170006C7")]
		public EventTags Tags
		{
			[Token(Token = "0x6002CFA")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return EventTags.None;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06002CFB RID: 11515 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006C8")]
		internal Type DataType
		{
			[Token(Token = "0x6002CFB")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002CFC RID: 11516
		[Token(Token = "0x6002CFC")]
		[Address(Slot = "4")]
		public abstract void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format);

		// Token: 0x06002CFD RID: 11517
		[Token(Token = "0x6002CFD")]
		[Address(Slot = "5")]
		public abstract void WriteObjectData(TraceLoggingDataCollector collector, object value);

		// Token: 0x06002CFE RID: 11518 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CFE")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0", Slot = "6")]
		public virtual object GetData(object value)
		{
			return null;
		}

		// Token: 0x0400190C RID: 6412
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400190C")]
		private readonly string name;

		// Token: 0x0400190D RID: 6413
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400190D")]
		private readonly EventKeywords keywords;

		// Token: 0x0400190E RID: 6414
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400190E")]
		private readonly EventLevel level;

		// Token: 0x0400190F RID: 6415
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400190F")]
		private readonly EventOpcode opcode;

		// Token: 0x04001910 RID: 6416
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001910")]
		private readonly EventTags tags;

		// Token: 0x04001911 RID: 6417
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001911")]
		private readonly Type dataType;
	}
}
