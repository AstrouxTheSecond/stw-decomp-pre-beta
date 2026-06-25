using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies a type to be passed to the <see cref="M:System.Diagnostics.Tracing.EventSource.Write``1(System.String,System.Diagnostics.Tracing.EventSourceOptions,``0)" /> method.</summary>
	// Token: 0x020005D4 RID: 1492
	[Token(Token = "0x20005D4")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public class EventDataAttribute : Attribute
	{
		/// <summary>Gets or sets the name to apply to an event if the event type or property is not explicitly named.</summary>
		/// <returns>The name to apply to the event or property.</returns>
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06002B61 RID: 11105 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006A0")]
		public string Name
		{
			[Token(Token = "0x6002B61")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x00017118 File Offset: 0x00015318
		[Token(Token = "0x170006A1")]
		internal EventLevel Level
		{
			[Token(Token = "0x6002B62")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return EventLevel.LogAlways;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x00017130 File Offset: 0x00015330
		[Token(Token = "0x170006A2")]
		internal EventOpcode Opcode
		{
			[Token(Token = "0x6002B63")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return EventOpcode.Info;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x00017148 File Offset: 0x00015348
		[Token(Token = "0x170006A3")]
		internal EventKeywords Keywords
		{
			[Token(Token = "0x6002B64")]
			[Address(RVA = "0x4263A0", Offset = "0x4257A0", VA = "0x104263A0")]
			[CompilerGenerated]
			get
			{
				return EventKeywords.None;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x00017160 File Offset: 0x00015360
		[Token(Token = "0x170006A4")]
		internal EventTags Tags
		{
			[Token(Token = "0x6002B65")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return EventTags.None;
			}
		}

		// Token: 0x04001865 RID: 6245
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001865")]
		private EventLevel level;

		// Token: 0x04001866 RID: 6246
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001866")]
		private EventOpcode opcode;

		// Token: 0x04001867 RID: 6247
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001867")]
		[CompilerGenerated]
		private string <Name>k__BackingField;

		// Token: 0x04001868 RID: 6248
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001868")]
		[CompilerGenerated]
		private EventKeywords <Keywords>k__BackingField;

		// Token: 0x04001869 RID: 6249
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001869")]
		[CompilerGenerated]
		private EventTags <Tags>k__BackingField;
	}
}
