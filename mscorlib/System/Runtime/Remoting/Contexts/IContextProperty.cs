using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	/// <summary>Gathers naming information from the context property and determines whether the new context is ok for the context property.</summary>
	// Token: 0x02000487 RID: 1159
	[Token(Token = "0x2000487")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IContextProperty
	{
		/// <summary>Gets the name of the property under which it will be added to the context.</summary>
		/// <returns>The name of the property.</returns>
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060024A2 RID: 9378
		[Token(Token = "0x170004FD")]
		string Name { [Token(Token = "0x60024A2")] [Address(Slot = "0")] get; }

		/// <summary>Called when the context is frozen.</summary>
		/// <param name="newContext">The context to freeze.</param>
		// Token: 0x060024A3 RID: 9379
		[Token(Token = "0x60024A3")]
		[Address(Slot = "1")]
		void Freeze(Context newContext);

		/// <summary>Returns a Boolean value indicating whether the context property is compatible with the new context.</summary>
		/// <param name="newCtx">The new context in which the <see cref="T:System.Runtime.Remoting.Contexts.ContextProperty" /> has been created.</param>
		/// <returns>
		///   <see langword="true" /> if the context property can coexist with the other context properties in the given context; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024A4 RID: 9380
		[Token(Token = "0x60024A4")]
		[Address(Slot = "2")]
		bool IsNewContextOK(Context newCtx);
	}
}
