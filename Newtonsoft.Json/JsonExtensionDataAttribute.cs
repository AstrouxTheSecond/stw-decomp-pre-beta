using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public class JsonExtensionDataAttribute : Attribute
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x1700000C")]
		public bool WriteData
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x1700000D")]
		public bool ReadData
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003C")]
		[CompilerGenerated]
		private bool <WriteData>k__BackingField;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x400003D")]
		[CompilerGenerated]
		private bool <ReadData>k__BackingField;
	}
}
