using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Defines the out-of-band data for a call.</summary>
	// Token: 0x020004C1 RID: 1217
	[Token(Token = "0x20004C1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class Header
	{
		/// <summary>Indicates the XML namespace that the current <see cref="T:System.Runtime.Remoting.Messaging.Header" /> belongs to.</summary>
		// Token: 0x040015FE RID: 5630
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015FE")]
		public string HeaderNamespace;

		/// <summary>Indicates whether the receiving end must understand the out-of-band data.</summary>
		// Token: 0x040015FF RID: 5631
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015FF")]
		public bool MustUnderstand;

		/// <summary>Contains the name of the <see cref="T:System.Runtime.Remoting.Messaging.Header" />.</summary>
		// Token: 0x04001600 RID: 5632
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001600")]
		public string Name;

		/// <summary>Contains the value for the <see cref="T:System.Runtime.Remoting.Messaging.Header" />.</summary>
		// Token: 0x04001601 RID: 5633
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001601")]
		public object Value;
	}
}
