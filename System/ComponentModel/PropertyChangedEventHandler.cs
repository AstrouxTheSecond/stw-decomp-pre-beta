using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Represents the method that will handle the <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> event raised when a property is changed on a component.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.ComponentModel.PropertyChangedEventArgs" /> that contains the event data.</param>
	// Token: 0x020000FA RID: 250
	// (Invoke) Token: 0x0600054A RID: 1354
	[Token(Token = "0x20000FA")]
	public delegate void PropertyChangedEventHandler(object sender, PropertyChangedEventArgs e);
}
