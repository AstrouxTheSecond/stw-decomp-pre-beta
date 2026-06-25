using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Data.DataTable.ColumnChanging" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Data.DataColumnChangeEventArgs" /> that contains the event data.</param>
	// Token: 0x02000014 RID: 20
	// (Invoke) Token: 0x060000F7 RID: 247
	[Token(Token = "0x2000014")]
	public delegate void DataColumnChangeEventHandler(object sender, DataColumnChangeEventArgs e);
}
