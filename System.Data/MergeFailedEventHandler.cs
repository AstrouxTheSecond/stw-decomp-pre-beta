using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Data.DataSet.MergeFailed" /> event.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The data for the event.</param>
	// Token: 0x02000068 RID: 104
	// (Invoke) Token: 0x06000603 RID: 1539
	[Token(Token = "0x2000068")]
	public delegate void MergeFailedEventHandler(object sender, MergeFailedEventArgs e);
}
