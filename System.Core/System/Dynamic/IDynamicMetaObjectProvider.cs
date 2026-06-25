using System;
using System.Linq.Expressions;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents a dynamic object, that can have its operations bound at runtime.</summary>
	// Token: 0x0200025A RID: 602
	[Token(Token = "0x200025A")]
	public interface IDynamicMetaObjectProvider
	{
		/// <summary>Returns the <see cref="T:System.Dynamic.DynamicMetaObject" /> responsible for binding operations performed on this object.</summary>
		/// <param name="parameter">The expression tree representation of the runtime value.</param>
		/// <returns>The <see cref="T:System.Dynamic.DynamicMetaObject" /> to bind this object.</returns>
		// Token: 0x06000B79 RID: 2937
		[Token(Token = "0x6000B79")]
		[Address(Slot = "0")]
		DynamicMetaObject GetMetaObject(Expression parameter);
	}
}
