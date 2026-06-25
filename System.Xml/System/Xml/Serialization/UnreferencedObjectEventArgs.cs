using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	/// <summary>Provides data for the known, but unreferenced, object found in an encoded SOAP XML stream during deserialization.</summary>
	// Token: 0x0200010F RID: 271
	[Token(Token = "0x200010F")]
	public class UnreferencedObjectEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.UnreferencedObjectEventArgs" /> class.</summary>
		/// <param name="o">The unreferenced object. </param>
		/// <param name="id">A unique string used to identify the unreferenced object. </param>
		// Token: 0x06000C86 RID: 3206 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C86")]
		[Address(RVA = "0x511530", Offset = "0x510930", VA = "0x10511530")]
		public UnreferencedObjectEventArgs(object o, string id)
		{
		}

		// Token: 0x04000690 RID: 1680
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000690")]
		private object o;

		// Token: 0x04000691 RID: 1681
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000691")]
		private string id;
	}
}
