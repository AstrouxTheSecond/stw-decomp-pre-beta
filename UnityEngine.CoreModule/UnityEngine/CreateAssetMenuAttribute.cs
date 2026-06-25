using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000A7 RID: 167
	[Token(Token = "0x20000A7")]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class CreateAssetMenuAttribute : Attribute
	{
		// Token: 0x17000115 RID: 277
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000115")]
		public string menuName
		{
			[Token(Token = "0x60004E5")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000116 RID: 278
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000116")]
		public string fileName
		{
			[Token(Token = "0x60004E6")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000117 RID: 279
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000117")]
		public int order
		{
			[Token(Token = "0x60004E7")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public CreateAssetMenuAttribute()
		{
		}

		// Token: 0x04000369 RID: 873
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000369")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <menuName>k__BackingField;

		// Token: 0x0400036A RID: 874
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400036A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <fileName>k__BackingField;

		// Token: 0x0400036B RID: 875
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400036B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private int <order>k__BackingField;
	}
}
