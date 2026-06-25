using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the maximum length for response headers. This class cannot be inherited.</summary>
	// Token: 0x02000264 RID: 612
	[Token(Token = "0x2000264")]
	public sealed class HttpWebRequestElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.HttpWebRequestElement" /> class.</summary>
		// Token: 0x06000ED0 RID: 3792 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0x849F20", Offset = "0x849320", VA = "0x10849F20")]
		public HttpWebRequestElement()
		{
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030B")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ED1")]
			[Address(RVA = "0x849F50", Offset = "0x849350", VA = "0x10849F50", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
