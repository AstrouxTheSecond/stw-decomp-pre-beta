using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Attaches a modifier to parameters so that binding can work with parameter signatures in which the types have been modified.</summary>
	// Token: 0x02000225 RID: 549
	[Token(Token = "0x2000225")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x9660", Offset = "0x8A60")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x9660", Offset = "0x8A60")]
	[Serializable]
	public struct ParameterModifier
	{
		// Token: 0x04000AAB RID: 2731
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AAB")]
		private bool[] _byRef;
	}
}
