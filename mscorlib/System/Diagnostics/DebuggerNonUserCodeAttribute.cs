using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Identifies a type or member that is not part of the user code for an application.</summary>
	// Token: 0x020005BF RID: 1471
	[Token(Token = "0x20005BF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x35AA0", Offset = "0x34EA0")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property)]
	[Serializable]
	public sealed class DebuggerNonUserCodeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DebuggerNonUserCodeAttribute" /> class.</summary>
		// Token: 0x06002B1A RID: 11034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B1A")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public DebuggerNonUserCodeAttribute()
		{
		}
	}
}
