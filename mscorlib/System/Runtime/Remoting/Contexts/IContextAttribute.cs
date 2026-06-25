using System;
using System.Runtime.Remoting.Activation;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Contexts
{
	/// <summary>Identifies a context attribute.</summary>
	// Token: 0x02000486 RID: 1158
	[Token(Token = "0x2000486")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IContextAttribute
	{
		/// <summary>Returns context properties to the caller in the given message.</summary>
		/// <param name="msg">The <see cref="T:System.Runtime.Remoting.Activation.IConstructionCallMessage" /> to which to add the context properties.</param>
		// Token: 0x060024A0 RID: 9376
		[Token(Token = "0x60024A0")]
		[Address(Slot = "0")]
		void GetPropertiesForNewContext(IConstructionCallMessage msg);

		/// <summary>Returns a Boolean value indicating whether the specified context meets the context attribute's requirements.</summary>
		/// <param name="ctx">The context to check against the current context attribute.</param>
		/// <param name="msg">The construction call, parameters of which need to be checked against the current context.</param>
		/// <returns>
		///   <see langword="true" /> if the passed in context is okay; otherwise, <see langword="false" />.</returns>
		// Token: 0x060024A1 RID: 9377
		[Token(Token = "0x60024A1")]
		[Address(Slot = "1")]
		bool IsContextOK(Context ctx, IConstructionCallMessage msg);
	}
}
