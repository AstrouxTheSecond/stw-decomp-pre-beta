using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Enables serialization of custom exception data in security-transparent code.</summary>
	// Token: 0x02000402 RID: 1026
	[Token(Token = "0x2000402")]
	public interface ISafeSerializationData
	{
		/// <summary>This method is called when the instance is deserialized.</summary>
		/// <param name="deserialized">An object that contains the state of the instance.</param>
		// Token: 0x06002157 RID: 8535
		[Token(Token = "0x6002157")]
		[Address(Slot = "0")]
		void CompleteDeserialization(object deserialized);
	}
}
