using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> event.</summary>
	// Token: 0x020000F9 RID: 249
	[Token(Token = "0x20000F9")]
	public class PropertyChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> class.</summary>
		/// <param name="propertyName">The name of the property that changed.</param>
		// Token: 0x06000548 RID: 1352 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x7AA020", Offset = "0x7A9420", VA = "0x107AA020")]
		public PropertyChangedEventArgs(string propertyName)
		{
		}

		// Token: 0x040003A2 RID: 930
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003A2")]
		private readonly string propertyName;
	}
}
