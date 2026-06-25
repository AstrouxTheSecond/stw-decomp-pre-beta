using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x0200061B RID: 1563
	[Token(Token = "0x200061B")]
	internal class TraceLoggingEventTypes
	{
		// Token: 0x06002CD6 RID: 11478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CD6")]
		[Address(RVA = "0x3E9CC0", Offset = "0x3E90C0", VA = "0x103E9CC0")]
		internal TraceLoggingEventTypes(string name, EventTags tags, params Type[] types)
		{
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CD7")]
		[Address(RVA = "0x3E9970", Offset = "0x3E8D70", VA = "0x103E9970")]
		internal TraceLoggingEventTypes(string name, EventTags tags, ParameterInfo[] paramInfos)
		{
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002CD8")]
		[Address(RVA = "0x3E97C0", Offset = "0x3E8BC0", VA = "0x103E97C0")]
		private TraceLoggingEventTypes(EventTags tags, string defaultName, TraceLoggingTypeInfo[] typeInfos)
		{
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006BC")]
		internal string Name
		{
			[Token(Token = "0x6002CD9")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00017700 File Offset: 0x00015900
		[Token(Token = "0x170006BD")]
		internal EventTags Tags
		{
			[Token(Token = "0x6002CDA")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return EventTags.None;
			}
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CDB")]
		[Address(RVA = "0x3E93A0", Offset = "0x3E87A0", VA = "0x103E93A0")]
		internal NameInfo GetNameInfo(string name, EventTags tags)
		{
			return null;
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CDC")]
		[Address(RVA = "0x3E9520", Offset = "0x3E8920", VA = "0x103E9520")]
		private TraceLoggingTypeInfo[] MakeArray(ParameterInfo[] paramInfos)
		{
			return null;
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002CDD")]
		[Address(RVA = "0x3E9680", Offset = "0x3E8A80", VA = "0x103E9680")]
		private static TraceLoggingTypeInfo[] MakeArray(Type[] types)
		{
			return null;
		}

		// Token: 0x040018F7 RID: 6391
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40018F7")]
		internal readonly TraceLoggingTypeInfo[] typeInfos;

		// Token: 0x040018F8 RID: 6392
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40018F8")]
		internal readonly string name;

		// Token: 0x040018F9 RID: 6393
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40018F9")]
		internal readonly EventTags tags;

		// Token: 0x040018FA RID: 6394
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40018FA")]
		internal readonly byte level;

		// Token: 0x040018FB RID: 6395
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x40018FB")]
		internal readonly byte opcode;

		// Token: 0x040018FC RID: 6396
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40018FC")]
		internal readonly EventKeywords keywords;

		// Token: 0x040018FD RID: 6397
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40018FD")]
		internal readonly byte[] typeMetadata;

		// Token: 0x040018FE RID: 6398
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40018FE")]
		internal readonly int scratchSize;

		// Token: 0x040018FF RID: 6399
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40018FF")]
		internal readonly int dataCount;

		// Token: 0x04001900 RID: 6400
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001900")]
		internal readonly int pinCount;

		// Token: 0x04001901 RID: 6401
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001901")]
		private ConcurrentSet<KeyValuePair<string, EventTags>, NameInfo> nameInfos;
	}
}
