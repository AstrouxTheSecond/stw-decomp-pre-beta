using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200019D RID: 413
	[Token(Token = "0x200019D")]
	internal class TypeIdentifiers
	{
		// Token: 0x06000F8E RID: 3982 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000F8E")]
		[Address(RVA = "0xFF43A0", Offset = "0xFF37A0", VA = "0x10FF43A0")]
		internal static TypeIdentifier FromDisplay(string displayName)
		{
			return null;
		}

		// Token: 0x0200019E RID: 414
		[Token(Token = "0x200019E")]
		private class Display : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName>
		{
			// Token: 0x06000F8F RID: 3983 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F8F")]
			[Address(RVA = "0xABBBB0", Offset = "0xABAFB0", VA = "0x10ABBBB0")]
			internal Display(string displayName)
			{
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000174")]
			public override string DisplayName
			{
				[Token(Token = "0x6000F90")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000175")]
			public string InternalName
			{
				[Token(Token = "0x6000F91")]
				[Address(RVA = "0xFF4280", Offset = "0xFF3680", VA = "0x10FF4280", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000F92 RID: 3986 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000F92")]
			[Address(RVA = "0xFF41C0", Offset = "0xFF35C0", VA = "0x10FF41C0")]
			private string GetInternalName()
			{
				return null;
			}

			// Token: 0x0400085E RID: 2142
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400085E")]
			private string displayName;

			// Token: 0x0400085F RID: 2143
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400085F")]
			private string internal_name;
		}
	}
}
