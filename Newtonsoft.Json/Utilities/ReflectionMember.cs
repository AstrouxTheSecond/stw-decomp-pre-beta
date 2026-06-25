using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200006B RID: 107
	[Token(Token = "0x200006B")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x17670", Offset = "0x16A70")]
	[Attribute(Name = "NullableAttribute", RVA = "0x17670", Offset = "0x16A70")]
	internal class ReflectionMember
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006A")]
		public Type MemberType
		{
			[Token(Token = "0x6000211")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000212")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006B")]
		[Attribute(Name = "NullableAttribute", RVA = "0x26800", Offset = "0x25C00")]
		public Func<object, object> Getter
		{
			[Token(Token = "0x6000213")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6000214")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x26510", Offset = "0x25910")]
			set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006C")]
		[Attribute(Name = "NullableAttribute", RVA = "0x26920", Offset = "0x25D20")]
		public Action<object, object> Setter
		{
			[Token(Token = "0x6000215")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			[param: Attribute(Name = "NullableAttribute", RVA = "0x26690", Offset = "0x25A90")]
			set
			{
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ReflectionMember()
		{
		}

		// Token: 0x0400019D RID: 413
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019D")]
		[CompilerGenerated]
		private Type <MemberType>k__BackingField;

		// Token: 0x0400019E RID: 414
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400019E")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x261B0", Offset = "0x255B0")]
		private Func<object, object> <Getter>k__BackingField;

		// Token: 0x0400019F RID: 415
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400019F")]
		[CompilerGenerated]
		[Attribute(Name = "NullableAttribute", RVA = "0x262D0", Offset = "0x256D0")]
		private Action<object, object> <Setter>k__BackingField;
	}
}
