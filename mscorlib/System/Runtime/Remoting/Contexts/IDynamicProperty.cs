using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	/// <summary>Indicates that the implementing property should be registered at runtime through the <see cref="M:System.Runtime.Remoting.Contexts.Context.RegisterDynamicProperty(System.Runtime.Remoting.Contexts.IDynamicProperty,System.ContextBoundObject,System.Runtime.Remoting.Contexts.Context)" /> method.</summary>
	// Token: 0x0200048E RID: 1166
	[Token(Token = "0x200048E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDynamicProperty
	{
		/// <summary>Gets the name of the dynamic property.</summary>
		/// <returns>The name of the dynamic property.</returns>
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060024AC RID: 9388
		[Token(Token = "0x170004FE")]
		string Name { [Token(Token = "0x60024AC")] [Address(Slot = "0")] get; }
	}
}
