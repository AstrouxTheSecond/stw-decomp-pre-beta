using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies overrides of default event settings such as the log level, keywords and operation code when the <see cref="M:System.Diagnostics.Tracing.EventSource.Write``1(System.String,System.Diagnostics.Tracing.EventSourceOptions,``0)" /> method is called.</summary>
	// Token: 0x020005DB RID: 1499
	[Token(Token = "0x20005DB")]
	public struct EventSourceOptions
	{
		/// <summary>Gets or sets the event level applied to the event.</summary>
		/// <returns>The event level for the event. If not set, the default is Verbose (5).</returns>
		// Token: 0x170006AF RID: 1711
		// (set) Token: 0x06002B81 RID: 11137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006AF")]
		public EventLevel Level
		{
			[Token(Token = "0x6002B81")]
			[Address(RVA = "0x3DF310", Offset = "0x3DE710", VA = "0x103DF310")]
			set
			{
			}
		}

		/// <summary>Gets or sets the operation code to use for the specified event.</summary>
		/// <returns>The operation code to use for the specified event. If not set, the default is <see langword="Info" /> (0).</returns>
		// Token: 0x170006B0 RID: 1712
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006B0")]
		public EventOpcode Opcode
		{
			[Token(Token = "0x6002B82")]
			[Address(RVA = "0x3DF360", Offset = "0x3DE760", VA = "0x103DF360")]
			set
			{
			}
		}

		/// <summary>Gets or sets the keywords applied to the event. If this property is not set, the event's keywords will be <see langword="None" />.</summary>
		/// <returns>The keywords applied to the event, or <see langword="None" /> if no keywords are set.</returns>
		// Token: 0x170006B1 RID: 1713
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006B1")]
		public EventKeywords Keywords
		{
			[Token(Token = "0x6002B83")]
			[Address(RVA = "0x3DF2F0", Offset = "0x3DE6F0", VA = "0x103DF2F0")]
			set
			{
			}
		}

		// Token: 0x0400187D RID: 6269
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400187D")]
		internal EventKeywords keywords;

		// Token: 0x0400187E RID: 6270
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400187E")]
		internal EventTags tags;

		// Token: 0x0400187F RID: 6271
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400187F")]
		internal EventActivityOptions activityOptions;

		// Token: 0x04001880 RID: 6272
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001880")]
		internal byte level;

		// Token: 0x04001881 RID: 6273
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4001881")]
		internal byte opcode;

		// Token: 0x04001882 RID: 6274
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x4001882")]
		internal byte valuesSet;
	}
}
