using System;
using Cpp2IlInjected;

namespace System.Security.Permissions
{
	/// <summary>Specifies the base attribute class for declarative security from which <see cref="T:System.Security.Permissions.CodeAccessSecurityAttribute" /> is derived.</summary>
	// Token: 0x02000387 RID: 903
	[Token(Token = "0x2000387")]
	[Obsolete]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x22140", Offset = "0x21540")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x22140", Offset = "0x21540")]
	[Serializable]
	public abstract class SecurityAttribute : Attribute
	{
	}
}
