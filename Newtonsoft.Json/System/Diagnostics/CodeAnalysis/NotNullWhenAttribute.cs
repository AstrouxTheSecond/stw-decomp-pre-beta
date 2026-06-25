using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	[AttributeUsage(AttributeTargets.Parameter)]
	internal sealed class NotNullWhenAttribute : Attribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x6902F0", Offset = "0x68F6F0", VA = "0x106902F0")]
		public NotNullWhenAttribute(bool returnValue)
		{
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		private readonly bool <ReturnValue>k__BackingField;
	}
}
