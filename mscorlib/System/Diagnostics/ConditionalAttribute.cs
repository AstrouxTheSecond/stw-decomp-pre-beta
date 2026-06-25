using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Indicates to compilers that a method call or attribute should be ignored unless a specified conditional compilation symbol is defined.</summary>
	// Token: 0x020005BC RID: 1468
	[Token(Token = "0x20005BC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x35860", Offset = "0x34C60")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	[Serializable]
	public sealed class ConditionalAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ConditionalAttribute" /> class.</summary>
		/// <param name="conditionString">A string that specifies the case-sensitive conditional compilation symbol that is associated with the attribute.</param>
		// Token: 0x06002B17 RID: 11031 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B17")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public ConditionalAttribute(string conditionString)
		{
		}

		// Token: 0x0400182E RID: 6190
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400182E")]
		private string m_conditionString;
	}
}
