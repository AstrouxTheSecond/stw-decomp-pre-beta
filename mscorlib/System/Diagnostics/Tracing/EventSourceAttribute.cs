using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Allows the event tracing for Windows (ETW) name to be defined independently of the name of the event source class.</summary>
	// Token: 0x02000633 RID: 1587
	[Token(Token = "0x2000633")]
	public sealed class EventSourceAttribute : Attribute
	{
		/// <summary>Gets or sets the name of the event source.</summary>
		/// <returns>The name of the event source.</returns>
		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E0")]
		public string Name
		{
			[Token(Token = "0x6002D62")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6002D63")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the event source identifier.</summary>
		/// <returns>The event source identifier.</returns>
		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E1")]
		public string Guid
		{
			[Token(Token = "0x6002D64")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6002D65")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the name of the localization resource file.</summary>
		/// <returns>The name of the localization resource file, or <see langword="null" /> if the localization resource file does not exist.</returns>
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006E2")]
		public string LocalizationResources
		{
			[Token(Token = "0x6002D66")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSourceAttribute" /> class.</summary>
		// Token: 0x06002D67 RID: 11623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D67")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public EventSourceAttribute()
		{
		}

		// Token: 0x04001976 RID: 6518
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001976")]
		[CompilerGenerated]
		private string <Name>k__BackingField;

		// Token: 0x04001977 RID: 6519
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001977")]
		[CompilerGenerated]
		private string <Guid>k__BackingField;

		// Token: 0x04001978 RID: 6520
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001978")]
		[CompilerGenerated]
		private string <LocalizationResources>k__BackingField;
	}
}
