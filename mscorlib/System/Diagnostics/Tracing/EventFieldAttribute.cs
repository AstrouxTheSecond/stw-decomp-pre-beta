using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>The <see cref="T:System.Diagnostics.Tracing.EventFieldAttribute" /> is placed on fields of user-defined types that are passed as <see cref="T:System.Diagnostics.Tracing.EventSource" /> payloads.</summary>
	// Token: 0x020005D6 RID: 1494
	[Token(Token = "0x20005D6")]
	public class EventFieldAttribute : Attribute
	{
		/// <summary>Gets or sets the user-defined <see cref="T:System.Diagnostics.Tracing.EventFieldTags" /> value that is required for fields that contain data that isn't one of the supported types.</summary>
		/// <returns>Returns <see cref="T:System.Diagnostics.Tracing.EventFieldTags" />.</returns>
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x00017178 File Offset: 0x00015378
		[Token(Token = "0x170006A5")]
		public EventFieldTags Tags
		{
			[Token(Token = "0x6002B66")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return EventFieldTags.None;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006A6")]
		internal string Name
		{
			[Token(Token = "0x6002B67")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the value that specifies how to format the value of a user-defined type.</summary>
		/// <returns>The value that specifies how to format the value of a user-defined type.</returns>
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x00017190 File Offset: 0x00015390
		[Token(Token = "0x170006A7")]
		public EventFieldFormat Format
		{
			[Token(Token = "0x6002B68")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return EventFieldFormat.Default;
			}
		}

		// Token: 0x0400186C RID: 6252
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400186C")]
		[CompilerGenerated]
		private EventFieldTags <Tags>k__BackingField;

		// Token: 0x0400186D RID: 6253
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400186D")]
		[CompilerGenerated]
		private string <Name>k__BackingField;

		// Token: 0x0400186E RID: 6254
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400186E")]
		[CompilerGenerated]
		private EventFieldFormat <Format>k__BackingField;
	}
}
