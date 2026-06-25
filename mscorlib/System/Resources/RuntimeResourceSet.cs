using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001F7 RID: 503
	[Token(Token = "0x20001F7")]
	internal sealed class RuntimeResourceSet : ResourceSet, IEnumerable
	{
		// Token: 0x0600129F RID: 4767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600129F")]
		[Address(RVA = "0x69F7E0", Offset = "0x69EBE0", VA = "0x1069F7E0")]
		internal RuntimeResourceSet(string fileName)
		{
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012A0")]
		[Address(RVA = "0x69F740", Offset = "0x69EB40", VA = "0x1069F740")]
		internal RuntimeResourceSet(Stream stream)
		{
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012A1")]
		[Address(RVA = "0x69EBD0", Offset = "0x69DFD0", VA = "0x1069EBD0", Slot = "6")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A2")]
		[Address(RVA = "0x69EDA0", Offset = "0x69E1A0", VA = "0x1069EDA0", Slot = "7")]
		public override IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A3")]
		[Address(RVA = "0x69EDA0", Offset = "0x69E1A0", VA = "0x1069EDA0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A4")]
		[Address(RVA = "0x69ED20", Offset = "0x69E120", VA = "0x1069ED20")]
		private IDictionaryEnumerator GetEnumeratorHelper()
		{
			return null;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A5")]
		[Address(RVA = "0x69F5B0", Offset = "0x69E9B0", VA = "0x1069F5B0", Slot = "8")]
		public override string GetString(string key)
		{
			return null;
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A6")]
		[Address(RVA = "0x69F550", Offset = "0x69E950", VA = "0x1069F550", Slot = "9")]
		public override string GetString(string key, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A7")]
		[Address(RVA = "0x69EDB0", Offset = "0x69E1B0", VA = "0x1069EDB0", Slot = "10")]
		public override object GetObject(string key)
		{
			return null;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A8")]
		[Address(RVA = "0x69EDD0", Offset = "0x69E1D0", VA = "0x1069EDD0", Slot = "11")]
		public override object GetObject(string key, bool ignoreCase)
		{
			return null;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012A9")]
		[Address(RVA = "0x69EDF0", Offset = "0x69E1F0", VA = "0x1069EDF0")]
		private object GetObject(string key, bool ignoreCase, bool isString)
		{
			return null;
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60012AA")]
		[Address(RVA = "0x69F610", Offset = "0x69EA10", VA = "0x1069F610")]
		private object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<string, ResourceLocator> copyOfCache, bool keyInWrongCase)
		{
			return null;
		}

		// Token: 0x040009DC RID: 2524
		[Token(Token = "0x40009DC")]
		internal const int Version = 2;

		// Token: 0x040009DD RID: 2525
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009DD")]
		private Dictionary<string, ResourceLocator> _resCache;

		// Token: 0x040009DE RID: 2526
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009DE")]
		private ResourceReader _defaultReader;

		// Token: 0x040009DF RID: 2527
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40009DF")]
		private Dictionary<string, ResourceLocator> _caseInsensitiveTable;

		// Token: 0x040009E0 RID: 2528
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009E0")]
		private bool _haveReadFromReader;
	}
}
