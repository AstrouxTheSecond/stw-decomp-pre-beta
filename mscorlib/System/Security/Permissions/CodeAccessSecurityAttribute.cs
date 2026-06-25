using System;
using Cpp2IlInjected;

namespace System.Security.Permissions
{
	/// <summary>Specifies the base attribute class for code access security.</summary>
	// Token: 0x02000386 RID: 902
	[Token(Token = "0x2000386")]
	[Obsolete]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x22010", Offset = "0x21410")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x22010", Offset = "0x21410")]
	[Serializable]
	public abstract class CodeAccessSecurityAttribute : SecurityAttribute
	{
	}
}
