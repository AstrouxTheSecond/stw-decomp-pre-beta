using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.XPath
{
	/// <summary>Provides the exception thrown when an error occurs while processing an XPath expression. </summary>
	// Token: 0x020000FF RID: 255
	[Token(Token = "0x20000FF")]
	[Serializable]
	public class XPathException : SystemException
	{
		/// <summary>Uses the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects to initialize a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains all the properties of an <see cref="T:System.Xml.XPath.XPathException" />. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object. </param>
		// Token: 0x06000C2E RID: 3118 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C2E")]
		[Address(RVA = "0x37E9F0", Offset = "0x37DDF0", VA = "0x1037E9F0")]
		protected XPathException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Streams all the <see cref="T:System.Xml.XPath.XPathException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the specified <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x06000C2F RID: 3119 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C2F")]
		[Address(RVA = "0x37E790", Offset = "0x37DB90", VA = "0x1037E790", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		// Token: 0x06000C30 RID: 3120 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C30")]
		[Address(RVA = "0x37E910", Offset = "0x37DD10", VA = "0x1037E910")]
		public XPathException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class using the specified exception message and <see cref="T:System.Exception" /> object.</summary>
		/// <param name="message">The description of the error condition. </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that threw the <see cref="T:System.Xml.XPath.XPathException" />, if any. This value can be <see langword="null" />. </param>
		// Token: 0x06000C31 RID: 3121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C31")]
		[Address(RVA = "0x37E860", Offset = "0x37DC60", VA = "0x1037E860")]
		public XPathException(string message, Exception innerException)
		{
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C32")]
		[Address(RVA = "0x37E620", Offset = "0x37DA20", VA = "0x1037E620")]
		internal static XPathException Create(string res)
		{
			return null;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C33")]
		[Address(RVA = "0x37E560", Offset = "0x37D960", VA = "0x1037E560")]
		internal static XPathException Create(string res, string arg)
		{
			return null;
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x37E690", Offset = "0x37DA90", VA = "0x1037E690")]
		internal static XPathException Create(string res, string arg, string arg2)
		{
			return null;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C35")]
		[Address(RVA = "0x37EB90", Offset = "0x37DF90", VA = "0x1037EB90")]
		private XPathException(string res, string[] args)
		{
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C36")]
		[Address(RVA = "0x37E820", Offset = "0x37DC20", VA = "0x1037E820")]
		private XPathException(string res, string[] args, Exception inner)
		{
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C37")]
		[Address(RVA = "0x37E480", Offset = "0x37D880", VA = "0x1037E480")]
		private static string CreateMessage(string res, string[] args)
		{
			return null;
		}

		/// <summary>Gets the description of the error condition for this exception.</summary>
		/// <returns>The <see langword="string" /> description of the error condition for this exception.</returns>
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700032C")]
		public override string Message
		{
			[Token(Token = "0x6000C38")]
			[Address(RVA = "0x37EBD0", Offset = "0x37DFD0", VA = "0x1037EBD0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000662 RID: 1634
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000662")]
		private string res;

		// Token: 0x04000663 RID: 1635
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000663")]
		private string[] args;

		// Token: 0x04000664 RID: 1636
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000664")]
		private string message;
	}
}
