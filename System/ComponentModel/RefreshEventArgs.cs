using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.TypeDescriptor.Refreshed" /> event.</summary>
	// Token: 0x02000104 RID: 260
	[Token(Token = "0x2000104")]
	public class RefreshEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.RefreshEventArgs" /> class with the type of component that has changed.</summary>
		/// <param name="typeChanged">The <see cref="T:System.Type" /> that changed.</param>
		// Token: 0x060005D2 RID: 1490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x84DED0", Offset = "0x84D2D0", VA = "0x1084DED0")]
		public RefreshEventArgs(Type typeChanged)
		{
		}

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003E9")]
		private Type typeChanged;
	}
}
