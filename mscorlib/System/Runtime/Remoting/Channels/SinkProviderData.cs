using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>Stores sink provider data for sink providers.</summary>
	// Token: 0x0200049D RID: 1181
	[Token(Token = "0x200049D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SinkProviderData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> class.</summary>
		/// <param name="name">The name of the sink provider that the data in the current <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> object is associated with.</param>
		// Token: 0x060024DC RID: 9436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60024DC")]
		[Address(RVA = "0x5FD9C0", Offset = "0x5FCDC0", VA = "0x105FD9C0")]
		public SinkProviderData(string name)
		{
		}

		/// <summary>Gets a list of the child <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> nodes.</summary>
		/// <returns>A <see cref="T:System.Collections.IList" /> of the child <see cref="T:System.Runtime.Remoting.Channels.SinkProviderData" /> nodes.</returns>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700050C")]
		public IList Children
		{
			[Token(Token = "0x60024DD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a dictionary through which properties on the sink provider can be accessed.</summary>
		/// <returns>A dictionary through which properties on the sink provider can be accessed.</returns>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700050D")]
		public IDictionary Properties
		{
			[Token(Token = "0x60024DE")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040015A1 RID: 5537
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40015A1")]
		private string sinkName;

		// Token: 0x040015A2 RID: 5538
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40015A2")]
		private ArrayList children;

		// Token: 0x040015A3 RID: 5539
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40015A3")]
		private Hashtable properties;
	}
}
