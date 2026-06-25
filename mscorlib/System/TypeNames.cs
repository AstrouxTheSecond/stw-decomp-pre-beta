using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200019B RID: 411
	[Token(Token = "0x200019B")]
	internal class TypeNames
	{
		// Token: 0x0200019C RID: 412
		[Token(Token = "0x200019C")]
		internal abstract class ATypeName : TypeName, IEquatable<TypeName>
		{
			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000F89 RID: 3977
			[Token(Token = "0x17000173")]
			public abstract string DisplayName { [Token(Token = "0x6000F89")] [Address(Slot = "6")] get; }

			// Token: 0x06000F8A RID: 3978 RVA: 0x0000C930 File Offset: 0x0000AB30
			[Token(Token = "0x6000F8A")]
			[Address(RVA = "0xFF4070", Offset = "0xFF3470", VA = "0x10FF4070", Slot = "5")]
			public bool Equals(TypeName other)
			{
				return default(bool);
			}

			// Token: 0x06000F8B RID: 3979 RVA: 0x0000C948 File Offset: 0x0000AB48
			[Token(Token = "0x6000F8B")]
			[Address(RVA = "0xFF4180", Offset = "0xFF3580", VA = "0x10FF4180", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x06000F8C RID: 3980 RVA: 0x0000C960 File Offset: 0x0000AB60
			[Token(Token = "0x6000F8C")]
			[Address(RVA = "0xFF40E0", Offset = "0xFF34E0", VA = "0x10FF40E0", Slot = "0")]
			public override bool Equals(object other)
			{
				return default(bool);
			}

			// Token: 0x06000F8D RID: 3981 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000F8D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			protected ATypeName()
			{
			}
		}
	}
}
