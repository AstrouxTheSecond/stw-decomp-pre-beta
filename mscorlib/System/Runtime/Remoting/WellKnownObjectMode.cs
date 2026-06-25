using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Defines how well-known objects are activated.</summary>
	// Token: 0x0200046F RID: 1135
	[Token(Token = "0x200046F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum WellKnownObjectMode
	{
		/// <summary>Every incoming message is serviced by the same object instance.</summary>
		// Token: 0x04001550 RID: 5456
		[Token(Token = "0x4001550")]
		Singleton = 1,
		/// <summary>Every incoming message is serviced by a new object instance.</summary>
		// Token: 0x04001551 RID: 5457
		[Token(Token = "0x4001551")]
		SingleCall
	}
}
