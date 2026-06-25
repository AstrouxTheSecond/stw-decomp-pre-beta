using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Returns detailed information about the last exception.</summary>
	// Token: 0x020000F2 RID: 242
	[Token(Token = "0x20000F2")]
	[Serializable]
	public class XmlException : SystemException
	{
		/// <summary>Initializes a new instance of the <see langword="XmlException" /> class using the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">The <see langword="SerializationInfo" /> object containing all the properties of an <see langword="XmlException" />. </param>
		/// <param name="context">The <see langword="StreamingContext" /> object containing the context information. </param>
		// Token: 0x06000BD6 RID: 3030 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0x5B6C90", Offset = "0x5B6090", VA = "0x105B6C90")]
		protected XmlException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Streams all the <see langword="XmlException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the given <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see langword="SerializationInfo" /> object. </param>
		/// <param name="context">The <see langword="StreamingContext" /> object. </param>
		// Token: 0x06000BD7 RID: 3031 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0x5B6310", Offset = "0x5B5710", VA = "0x105B6310", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlException" /> class.</summary>
		// Token: 0x06000BD8 RID: 3032 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0x5B6870", Offset = "0x5B5C70", VA = "0x105B6870")]
		public XmlException()
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlException" /> class with a specified error message.</summary>
		/// <param name="message">The error description. </param>
		// Token: 0x06000BD9 RID: 3033 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0x5B6930", Offset = "0x5B5D30", VA = "0x105B6930")]
		public XmlException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlException" /> class.</summary>
		/// <param name="message">The description of the error condition. </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that threw the <see langword="XmlException" />, if any. This value can be <see langword="null" />. </param>
		// Token: 0x06000BDA RID: 3034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDA")]
		[Address(RVA = "0x5B7050", Offset = "0x5B6450", VA = "0x105B7050")]
		public XmlException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XmlException" /> class with the specified message, inner exception, line number, and line position.</summary>
		/// <param name="message">The error description. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. This value can be <see langword="null" />. </param>
		/// <param name="lineNumber">The line number indicating where the error occurred. </param>
		/// <param name="linePosition">The line position indicating where the error occurred. </param>
		// Token: 0x06000BDB RID: 3035 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDB")]
		[Address(RVA = "0x5B6C70", Offset = "0x5B6070", VA = "0x105B6C70")]
		public XmlException(string message, Exception innerException, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDC")]
		[Address(RVA = "0x5B6600", Offset = "0x5B5A00", VA = "0x105B6600")]
		internal XmlException(string message, Exception innerException, int lineNumber, int linePosition, string sourceUri)
		{
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0x5B6A80", Offset = "0x5B5E80", VA = "0x105B6A80")]
		internal XmlException(string res, string[] args)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0x5B6F30", Offset = "0x5B6330", VA = "0x105B6F30")]
		internal XmlException(string res, string arg)
		{
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0x5B63D0", Offset = "0x5B57D0", VA = "0x105B63D0")]
		internal XmlException(string res, string arg, string sourceUri)
		{
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0x5B6AE0", Offset = "0x5B5EE0", VA = "0x105B6AE0")]
		internal XmlException(string res, string arg, IXmlLineInfo lineInfo)
		{
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE1")]
		[Address(RVA = "0x5B6550", Offset = "0x5B5950", VA = "0x105B6550")]
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo)
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE2")]
		[Address(RVA = "0x5B64A0", Offset = "0x5B58A0", VA = "0x105B64A0")]
		internal XmlException(string res, string[] args, IXmlLineInfo lineInfo, string sourceUri)
		{
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE3")]
		[Address(RVA = "0x5B67A0", Offset = "0x5B5BA0", VA = "0x105B67A0")]
		internal XmlException(string res, string arg, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE4")]
		[Address(RVA = "0x5B69B0", Offset = "0x5B5DB0", VA = "0x105B69B0")]
		internal XmlException(string res, string arg, int lineNumber, int linePosition, string sourceUri)
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE5")]
		[Address(RVA = "0x5B7070", Offset = "0x5B6470", VA = "0x105B7070")]
		internal XmlException(string res, string[] args, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x5B7000", Offset = "0x5B6400", VA = "0x105B7000")]
		internal XmlException(string res, string[] args, int lineNumber, int linePosition, string sourceUri)
		{
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE7")]
		[Address(RVA = "0x5B6C10", Offset = "0x5B6010", VA = "0x105B6C10")]
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE8")]
		[Address(RVA = "0x5B6950", Offset = "0x5B5D50", VA = "0x105B6950")]
		internal XmlException(string res, string[] args, Exception innerException, int lineNumber, int linePosition, string sourceUri)
		{
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x5B6250", Offset = "0x5B5650", VA = "0x105B6250")]
		private static string FormatUserMessage(string message, int lineNumber, int linePosition)
		{
			return null;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x5B5FF0", Offset = "0x5B53F0", VA = "0x105B5FF0")]
		private static string CreateMessage(string res, string[] args, int lineNumber, int linePosition)
		{
			return null;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x5B5C40", Offset = "0x5B5040", VA = "0x105B5C40")]
		internal static string[] BuildCharExceptionArgs(string data, int invCharIndex)
		{
			return null;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BEC")]
		[Address(RVA = "0x5B5CA0", Offset = "0x5B50A0", VA = "0x105B5CA0")]
		internal static string[] BuildCharExceptionArgs(char[] data, int length, int invCharIndex)
		{
			return null;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BED")]
		[Address(RVA = "0x5B5D10", Offset = "0x5B5110", VA = "0x105B5D10")]
		internal static string[] BuildCharExceptionArgs(char invChar, char nextChar)
		{
			return null;
		}

		/// <summary>Gets the line number indicating where the error occurred.</summary>
		/// <returns>The line number indicating where the error occurred.</returns>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00006798 File Offset: 0x00004998
		[Token(Token = "0x17000321")]
		public int LineNumber
		{
			[Token(Token = "0x6000BEE")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred.</summary>
		/// <returns>The line position indicating where the error occurred.</returns>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000067B0 File Offset: 0x000049B0
		[Token(Token = "0x17000322")]
		public int LinePosition
		{
			[Token(Token = "0x6000BEF")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets a message describing the current exception.</summary>
		/// <returns>The error message that explains the reason for the exception.</returns>
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000323")]
		public override string Message
		{
			[Token(Token = "0x6000BF0")]
			[Address(RVA = "0x5B70D0", Offset = "0x5B64D0", VA = "0x105B70D0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000324")]
		internal string ResString
		{
			[Token(Token = "0x6000BF1")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000626 RID: 1574
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000626")]
		private string res;

		// Token: 0x04000627 RID: 1575
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000627")]
		private string[] args;

		// Token: 0x04000628 RID: 1576
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000628")]
		private int lineNumber;

		// Token: 0x04000629 RID: 1577
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000629")]
		private int linePosition;

		// Token: 0x0400062A RID: 1578
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400062A")]
		[OptionalField]
		private string sourceUri;

		// Token: 0x0400062B RID: 1579
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400062B")]
		private string message;
	}
}
