using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200050A RID: 1290
	[Token(Token = "0x200050A")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	internal sealed class TypeDependencyAttribute : Attribute
	{
		// Token: 0x060026BC RID: 9916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026BC")]
		[Address(RVA = "0x6A0AA0", Offset = "0x69FEA0", VA = "0x106A0AA0")]
		public TypeDependencyAttribute(string typeName)
		{
		}

		// Token: 0x0400168D RID: 5773
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400168D")]
		private string typeName;
	}
}
