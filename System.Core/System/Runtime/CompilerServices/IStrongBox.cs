using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Defines a property for accessing the value that an object references.</summary>
	// Token: 0x02000250 RID: 592
	[Token(Token = "0x2000250")]
	public interface IStrongBox
	{
		/// <summary>Gets or sets the value that an object references.</summary>
		/// <returns>The value that the object references.</returns>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000B3D RID: 2877
		// (set) Token: 0x06000B3E RID: 2878
		[Token(Token = "0x17000253")]
		object Value { [Token(Token = "0x6000B3D")] [Address(Slot = "0")] get; [Token(Token = "0x6000B3E")] [Address(Slot = "1")] set; }
	}
}
