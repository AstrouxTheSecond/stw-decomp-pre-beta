using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000641 RID: 1601
	[Token(Token = "0x2000641")]
	internal class ManifestBuilder
	{
		// Token: 0x06002DA8 RID: 11688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DA8")]
		[Address(RVA = "0x3E5E20", Offset = "0x3E5220", VA = "0x103E5E20")]
		public ManifestBuilder(string providerName, Guid providerGuid, string dllName, ResourceManager resources, EventManifestOptions flags)
		{
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DA9")]
		[Address(RVA = "0x3E2600", Offset = "0x3E1A00", VA = "0x103E2600")]
		public void AddOpcode(string name, int value)
		{
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DAA")]
		[Address(RVA = "0x3E28B0", Offset = "0x3E1CB0", VA = "0x103E28B0")]
		public void AddTask(string name, int value)
		{
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DAB")]
		[Address(RVA = "0x3E2180", Offset = "0x3E1580", VA = "0x103E2180")]
		public void AddKeyword(string name, ulong value)
		{
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DAC")]
		[Address(RVA = "0x3E4D10", Offset = "0x3E4110", VA = "0x103E4D10")]
		public void StartEvent(string eventName, EventAttribute eventAttribute)
		{
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DAD")]
		[Address(RVA = "0x3E1CC0", Offset = "0x3E10C0", VA = "0x103E1CC0")]
		public void AddEventParameter(Type type, string name)
		{
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DAE")]
		[Address(RVA = "0x3E4000", Offset = "0x3E3400", VA = "0x103E4000")]
		public void EndEvent()
		{
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DAF")]
		[Address(RVA = "0x3E3FA0", Offset = "0x3E33A0", VA = "0x103E3FA0")]
		public byte[] CreateManifest()
		{
			return null;
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170006F1")]
		public IList<string> Errors
		{
			[Token(Token = "0x6002DB0")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DB1")]
		[Address(RVA = "0x3E4C30", Offset = "0x3E4030", VA = "0x103E4C30")]
		public void ManifestError(string msg, bool runtimeCritical = false)
		{
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB2")]
		[Address(RVA = "0x3E2B90", Offset = "0x3E1F90", VA = "0x103E2B90")]
		private string CreateManifestString()
		{
			return null;
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DB3")]
		[Address(RVA = "0x3E5DA0", Offset = "0x3E51A0", VA = "0x103E5DA0")]
		private void WriteNameAndMessageAttribs(StringBuilder stringBuilder, string elementName, string name)
		{
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DB4")]
		[Address(RVA = "0x3E5BE0", Offset = "0x3E4FE0", VA = "0x103E5BE0")]
		private void WriteMessageAttrib(StringBuilder stringBuilder, string elementName, string name, string value)
		{
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB5")]
		[Address(RVA = "0x3E4430", Offset = "0x3E3830", VA = "0x103E4430")]
		internal string GetLocalizedMessage(string key, CultureInfo ci, bool etwFormat)
		{
			return null;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB6")]
		[Address(RVA = "0x3E46E0", Offset = "0x3E3AE0", VA = "0x103E46E0")]
		private static List<CultureInfo> GetSupportedCultures(ResourceManager resources)
		{
			return null;
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB7")]
		[Address(RVA = "0x3E43A0", Offset = "0x3E37A0", VA = "0x103E43A0")]
		private static string GetLevelName(EventLevel level)
		{
			return null;
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB8")]
		[Address(RVA = "0x3E4860", Offset = "0x3E3C60", VA = "0x103E4860")]
		private string GetTaskName(EventTask task, string eventName)
		{
			return null;
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DB9")]
		[Address(RVA = "0x3E4510", Offset = "0x3E3910", VA = "0x103E4510")]
		private string GetOpcodeName(EventOpcode opcode, string eventName)
		{
			return null;
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DBA")]
		[Address(RVA = "0x3E41A0", Offset = "0x3E35A0", VA = "0x103E41A0")]
		private string GetKeywords(ulong keywords, string eventName)
		{
			return null;
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DBB")]
		[Address(RVA = "0x3E4920", Offset = "0x3E3D20", VA = "0x103E4920")]
		private string GetTypeName(Type type)
		{
			return null;
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002DBC")]
		[Address(RVA = "0x3E5B70", Offset = "0x3E4F70", VA = "0x103E5B70")]
		private static void UpdateStringBuilder(ref StringBuilder stringBuilder, string eventMessage, int startIndex, int count)
		{
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002DBD")]
		[Address(RVA = "0x3E5260", Offset = "0x3E4660", VA = "0x103E5260")]
		private string TranslateToManifestConvention(string eventMessage, string evtName)
		{
			return null;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x00017D00 File Offset: 0x00015F00
		[Token(Token = "0x6002DBE")]
		[Address(RVA = "0x3E5110", Offset = "0x3E4510", VA = "0x103E5110")]
		private int TranslateIndexToManifestConvention(int idx, string evtName)
		{
			return 0;
		}

		// Token: 0x040019AB RID: 6571
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40019AB")]
		private Dictionary<int, string> opcodeTab;

		// Token: 0x040019AC RID: 6572
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40019AC")]
		private Dictionary<int, string> taskTab;

		// Token: 0x040019AD RID: 6573
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40019AD")]
		private Dictionary<ulong, string> keywordTab;

		// Token: 0x040019AE RID: 6574
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40019AE")]
		private Dictionary<string, Type> mapsTab;

		// Token: 0x040019AF RID: 6575
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40019AF")]
		private Dictionary<string, string> stringTab;

		// Token: 0x040019B0 RID: 6576
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40019B0")]
		private StringBuilder sb;

		// Token: 0x040019B1 RID: 6577
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40019B1")]
		private StringBuilder events;

		// Token: 0x040019B2 RID: 6578
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40019B2")]
		private StringBuilder templates;

		// Token: 0x040019B3 RID: 6579
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40019B3")]
		private ResourceManager resources;

		// Token: 0x040019B4 RID: 6580
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40019B4")]
		private EventManifestOptions flags;

		// Token: 0x040019B5 RID: 6581
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40019B5")]
		private IList<string> errors;

		// Token: 0x040019B6 RID: 6582
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40019B6")]
		private Dictionary<string, List<int>> perEventByteArrayArgIndices;

		// Token: 0x040019B7 RID: 6583
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40019B7")]
		private string eventName;

		// Token: 0x040019B8 RID: 6584
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40019B8")]
		private int numParams;

		// Token: 0x040019B9 RID: 6585
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40019B9")]
		private List<int> byteArrArgIndices;

		// Token: 0x02000642 RID: 1602
		[Token(Token = "0x2000642")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			// Token: 0x06002DBF RID: 11711 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002DBF")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass22_0()
			{
			}

			// Token: 0x040019BA RID: 6586
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40019BA")]
			public StringBuilder stringBuilder;

			// Token: 0x040019BB RID: 6587
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40019BB")]
			public string eventMessage;

			// Token: 0x040019BC RID: 6588
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40019BC")]
			public int writtenSoFar;
		}

		// Token: 0x02000643 RID: 1603
		[Token(Token = "0x2000643")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_1
		{
			// Token: 0x06002DC0 RID: 11712 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002DC0")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass22_1()
			{
			}

			// Token: 0x06002DC1 RID: 11713 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002DC1")]
			[Address(RVA = "0x3EAE30", Offset = "0x3EA230", VA = "0x103EAE30")]
			internal void <TranslateToManifestConvention>b__0(char ch, string escape)
			{
			}

			// Token: 0x040019BD RID: 6589
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40019BD")]
			public int i;

			// Token: 0x040019BE RID: 6590
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40019BE")]
			public ManifestBuilder.<>c__DisplayClass22_0 CS$<>8__locals1;
		}
	}
}
