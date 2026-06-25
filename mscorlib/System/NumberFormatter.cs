using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000181 RID: 385
	[Token(Token = "0x2000181")]
	internal sealed class NumberFormatter
	{
		// Token: 0x06000E9A RID: 3738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9A")]
		[Address(RVA = "0x837F90", Offset = "0x837390", VA = "0x10837F90")]
		private unsafe static void GetFormatterTables(out ulong* MantissaBitsTable, out int* TensExponentTable, out char* DigitLowerTable, out char* DigitUpperTable, out long* TenPowersList, out int* DecHexDigits)
		{
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9B")]
		[Address(RVA = "0x83A6D0", Offset = "0x839AD0", VA = "0x1083A6D0")]
		static NumberFormatter()
		{
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0000C1E0 File Offset: 0x0000A3E0
		[Token(Token = "0x6000E9C")]
		[Address(RVA = "0x8381D0", Offset = "0x8375D0", VA = "0x108381D0")]
		private static long GetTenPowerOf(int i)
		{
			return 0L;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9D")]
		[Address(RVA = "0x8387C0", Offset = "0x837BC0", VA = "0x108387C0")]
		private void InitDecHexDigits(uint value)
		{
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9E")]
		[Address(RVA = "0x838630", Offset = "0x837A30", VA = "0x10838630")]
		private void InitDecHexDigits(ulong value)
		{
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E9F")]
		[Address(RVA = "0x838230", Offset = "0x837630", VA = "0x10838230")]
		private void InitDecHexDigits(uint hi, ulong lo)
		{
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		[Token(Token = "0x6000EA0")]
		[Address(RVA = "0x8367B0", Offset = "0x835BB0", VA = "0x108367B0")]
		private static uint FastToDecHex(int val)
		{
			return 0U;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0000C210 File Offset: 0x0000A410
		[Token(Token = "0x6000EA1")]
		[Address(RVA = "0x83A5B0", Offset = "0x8399B0", VA = "0x1083A5B0")]
		private static uint ToDecHex(int val)
		{
			return 0U;
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0000C228 File Offset: 0x0000A428
		[Token(Token = "0x6000EA2")]
		[Address(RVA = "0x836780", Offset = "0x835B80", VA = "0x10836780")]
		private static int FastDecHexLen(int val)
		{
			return 0;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x0000C240 File Offset: 0x0000A440
		[Token(Token = "0x6000EA3")]
		[Address(RVA = "0x8366B0", Offset = "0x835AB0", VA = "0x108366B0")]
		private static int DecHexLen(uint val)
		{
			return 0;
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0000C258 File Offset: 0x0000A458
		[Token(Token = "0x6000EA4")]
		[Address(RVA = "0x8365B0", Offset = "0x8359B0", VA = "0x108365B0")]
		private int DecHexLen()
		{
			return 0;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0000C270 File Offset: 0x0000A470
		[Token(Token = "0x6000EA5")]
		[Address(RVA = "0x83A530", Offset = "0x839930", VA = "0x1083A530")]
		private static int ScaleOrder(long hi)
		{
			return 0;
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0000C288 File Offset: 0x0000A488
		[Token(Token = "0x6000EA6")]
		[Address(RVA = "0x8392A0", Offset = "0x8386A0", VA = "0x108392A0")]
		private int InitialFloatingPrecision()
		{
			return 0;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
		[Token(Token = "0x6000EA7")]
		[Address(RVA = "0x83A0E0", Offset = "0x8394E0", VA = "0x1083A0E0")]
		private static int ParsePrecision(string format)
		{
			return 0;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA8")]
		[Address(RVA = "0x83A720", Offset = "0x839B20", VA = "0x1083A720")]
		private NumberFormatter(Thread current)
		{
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EA9")]
		[Address(RVA = "0x838FD0", Offset = "0x8383D0", VA = "0x10838FD0")]
		private void Init(string format)
		{
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAA")]
		[Address(RVA = "0x838870", Offset = "0x837C70", VA = "0x10838870")]
		private void InitHex(ulong value)
		{
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAB")]
		[Address(RVA = "0x838930", Offset = "0x837D30", VA = "0x10838930")]
		private void Init(string format, int value, int defPrecision)
		{
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAC")]
		[Address(RVA = "0x8389D0", Offset = "0x837DD0", VA = "0x108389D0")]
		private void Init(string format, uint value, int defPrecision)
		{
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAD")]
		[Address(RVA = "0x838A50", Offset = "0x837E50", VA = "0x10838A50")]
		private void Init(string format, long value)
		{
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAE")]
		[Address(RVA = "0x8388B0", Offset = "0x837CB0", VA = "0x108388B0")]
		private void Init(string format, ulong value)
		{
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EAF")]
		[Address(RVA = "0x838AF0", Offset = "0x837EF0", VA = "0x10838AF0")]
		private void Init(string format, double value, int defPrecision)
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB0")]
		[Address(RVA = "0x839120", Offset = "0x838520", VA = "0x10839120")]
		private void Init(string format, decimal value)
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB1")]
		[Address(RVA = "0x83A200", Offset = "0x839600", VA = "0x1083A200")]
		private void ResetCharBuf(int size)
		{
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB2")]
		[Address(RVA = "0x83A260", Offset = "0x839660", VA = "0x1083A260")]
		private void Resize(int len)
		{
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0x8362A0", Offset = "0x8356A0", VA = "0x108362A0")]
		private void Append(char c)
		{
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x836200", Offset = "0x835600", VA = "0x10836200")]
		private void Append(char c, int cnt)
		{
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0x836330", Offset = "0x835730", VA = "0x10836330")]
		private void Append(string s)
		{
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EB6")]
		[Address(RVA = "0x8381A0", Offset = "0x8375A0", VA = "0x108381A0")]
		private NumberFormatInfo GetNumberFormatInstance(IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x1700015F RID: 351
		// (set) Token: 0x06000EB7 RID: 3767 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015F")]
		private CultureInfo CurrentCulture
		{
			[Token(Token = "0x6000EB7")]
			[Address(RVA = "0x83A850", Offset = "0x839C50", VA = "0x1083A850")]
			set
			{
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0000C2B8 File Offset: 0x0000A4B8
		[Token(Token = "0x17000160")]
		private int IntegerDigits
		{
			[Token(Token = "0x6000EB8")]
			[Address(RVA = "0x83A7E0", Offset = "0x839BE0", VA = "0x1083A7E0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		[Token(Token = "0x17000161")]
		private int DecimalDigits
		{
			[Token(Token = "0x6000EB9")]
			[Address(RVA = "0x83A7C0", Offset = "0x839BC0", VA = "0x1083A7C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
		[Token(Token = "0x17000162")]
		private bool IsFloatingSource
		{
			[Token(Token = "0x6000EBA")]
			[Address(RVA = "0x83A800", Offset = "0x839C00", VA = "0x1083A800")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0000C300 File Offset: 0x0000A500
		[Token(Token = "0x17000163")]
		private bool IsZero
		{
			[Token(Token = "0x6000EBB")]
			[Address(RVA = "0x83A840", Offset = "0x839C40", VA = "0x1083A840")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0000C318 File Offset: 0x0000A518
		[Token(Token = "0x17000164")]
		private bool IsZeroInteger
		{
			[Token(Token = "0x6000EBC")]
			[Address(RVA = "0x83A820", Offset = "0x839C20", VA = "0x1083A820")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBD")]
		[Address(RVA = "0x83A510", Offset = "0x839910", VA = "0x1083A510")]
		private void RoundPos(int pos)
		{
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0000C330 File Offset: 0x0000A530
		[Token(Token = "0x6000EBE")]
		[Address(RVA = "0x83A4E0", Offset = "0x8398E0", VA = "0x1083A4E0")]
		private bool RoundDecimal(int decimals)
		{
			return default(bool);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0000C348 File Offset: 0x0000A548
		[Token(Token = "0x6000EBF")]
		[Address(RVA = "0x83A2A0", Offset = "0x8396A0", VA = "0x1083A2A0")]
		private bool RoundBits(int shift)
		{
			return default(bool);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC0")]
		[Address(RVA = "0x83A1D0", Offset = "0x8395D0", VA = "0x1083A1D0")]
		private void RemoveTrailingZeros()
		{
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC1")]
		[Address(RVA = "0x835650", Offset = "0x834A50", VA = "0x10835650")]
		private void AddOneToDecHex()
		{
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0000C360 File Offset: 0x0000A560
		[Token(Token = "0x6000EC2")]
		[Address(RVA = "0x8355C0", Offset = "0x8349C0", VA = "0x108355C0")]
		private static uint AddOneToDecHex(uint val)
		{
			return 0U;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0000C378 File Offset: 0x0000A578
		[Token(Token = "0x6000EC3")]
		[Address(RVA = "0x836460", Offset = "0x835860", VA = "0x10836460")]
		private int CountTrailingZeros()
		{
			return 0;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0000C390 File Offset: 0x0000A590
		[Token(Token = "0x6000EC4")]
		[Address(RVA = "0x836400", Offset = "0x835800", VA = "0x10836400")]
		private static int CountTrailingZeros(uint val)
		{
			return 0;
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EC5")]
		[Address(RVA = "0x837FB0", Offset = "0x8373B0", VA = "0x10837FB0")]
		private static NumberFormatter GetInstance(IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EC6")]
		[Address(RVA = "0x83A140", Offset = "0x839540", VA = "0x1083A140")]
		private void Release()
		{
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EC7")]
		[Address(RVA = "0x839DE0", Offset = "0x8391E0", VA = "0x10839DE0")]
		public static string NumberToString(string format, uint value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x839ED0", Offset = "0x8392D0", VA = "0x10839ED0")]
		public static string NumberToString(string format, int value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EC9")]
		[Address(RVA = "0x839C40", Offset = "0x839040", VA = "0x10839C40")]
		public static string NumberToString(string format, ulong value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x839FD0", Offset = "0x8393D0", VA = "0x10839FD0")]
		public static string NumberToString(string format, long value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0x8396F0", Offset = "0x838AF0", VA = "0x108396F0")]
		public static string NumberToString(string format, float value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0x8398C0", Offset = "0x838CC0", VA = "0x108398C0")]
		public static string NumberToString(string format, double value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECD")]
		[Address(RVA = "0x839D30", Offset = "0x839130", VA = "0x10839D30")]
		public static string NumberToString(string format, decimal value, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x839350", Offset = "0x838750", VA = "0x10839350")]
		private string IntegerToString(string format, IFormatProvider fp)
		{
			return null;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x839B00", Offset = "0x838F00", VA = "0x10839B00")]
		private string NumberToString(string format, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0x836850", Offset = "0x835C50", VA = "0x10836850")]
		private string FormatCurrency(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED1")]
		[Address(RVA = "0x8372F0", Offset = "0x8366F0", VA = "0x108372F0")]
		private string FormatDecimal(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x8378F0", Offset = "0x836CF0", VA = "0x108378F0")]
		private string FormatHexadecimal(int precision)
		{
			return null;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED3")]
		[Address(RVA = "0x837690", Offset = "0x836A90", VA = "0x10837690")]
		private string FormatFixedPoint(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED4")]
		[Address(RVA = "0x837D70", Offset = "0x837170", VA = "0x10837D70")]
		private string FormatRoundtrip(double origval, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED5")]
		[Address(RVA = "0x837E90", Offset = "0x837290", VA = "0x10837E90")]
		private string FormatRoundtrip(float origval, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED6")]
		[Address(RVA = "0x8377B0", Offset = "0x836BB0", VA = "0x108377B0")]
		private string FormatGeneral(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED7")]
		[Address(RVA = "0x837A40", Offset = "0x836E40", VA = "0x10837A40")]
		private string FormatNumber(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED8")]
		[Address(RVA = "0x837BE0", Offset = "0x836FE0", VA = "0x10837BE0")]
		private string FormatPercent(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000ED9")]
		[Address(RVA = "0x837650", Offset = "0x836A50", VA = "0x10837650")]
		private string FormatExponential(int precision, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EDA")]
		[Address(RVA = "0x837380", Offset = "0x836780", VA = "0x10837380")]
		private string FormatExponential(int precision, NumberFormatInfo nfi, int expDigits)
		{
			return null;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EDB")]
		[Address(RVA = "0x836C10", Offset = "0x836010", VA = "0x10836C10")]
		private string FormatCustom(string format, NumberFormatInfo nfi)
		{
			return null;
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDC")]
		[Address(RVA = "0x83A650", Offset = "0x839A50", VA = "0x1083A650")]
		private static void ZeroTrimEnd(StringBuilder sb, bool canEmpty)
		{
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0000C3A8 File Offset: 0x0000A5A8
		[Token(Token = "0x6000EDD")]
		[Address(RVA = "0x839620", Offset = "0x838A20", VA = "0x10839620")]
		private static bool IsZeroOnly(StringBuilder sb)
		{
			return default(bool);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDE")]
		[Address(RVA = "0x835FB0", Offset = "0x8353B0", VA = "0x10835FB0")]
		private static void AppendNonNegativeNumber(StringBuilder sb, int v)
		{
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EDF")]
		[Address(RVA = "0x835EF0", Offset = "0x8352F0", VA = "0x10835EF0")]
		private void AppendIntegerString(int minLength, StringBuilder sb)
		{
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE0")]
		[Address(RVA = "0x835F60", Offset = "0x835360", VA = "0x10835F60")]
		private void AppendIntegerString(int minLength)
		{
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE1")]
		[Address(RVA = "0x835770", Offset = "0x834B70", VA = "0x10835770")]
		private void AppendDecimalString(int precision, StringBuilder sb)
		{
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE2")]
		[Address(RVA = "0x8357A0", Offset = "0x834BA0", VA = "0x108357A0")]
		private void AppendDecimalString(int precision)
		{
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE3")]
		[Address(RVA = "0x835CE0", Offset = "0x8350E0", VA = "0x10835CE0")]
		private void AppendIntegerStringWithGroupSeparator(int[] groups, string groupSeparator)
		{
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE4")]
		[Address(RVA = "0x835BA0", Offset = "0x834FA0", VA = "0x10835BA0")]
		private void AppendExponent(NumberFormatInfo nfi, int exponent, int minDigits)
		{
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE5")]
		[Address(RVA = "0x836130", Offset = "0x835530", VA = "0x10836130")]
		private void AppendOneDigit(int start)
		{
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE6")]
		[Address(RVA = "0x835980", Offset = "0x834D80", VA = "0x10835980")]
		private void AppendDigits(int start, int end)
		{
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE7")]
		[Address(RVA = "0x8357C0", Offset = "0x834BC0", VA = "0x108357C0")]
		private void AppendDigits(int start, int end, StringBuilder sb)
		{
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x8396D0", Offset = "0x838AD0", VA = "0x108396D0")]
		private void Multiply10(int count)
		{
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x836760", Offset = "0x835B60", VA = "0x10836760")]
		private void Divide10(int count)
		{
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000EEA")]
		[Address(RVA = "0x837F40", Offset = "0x837340", VA = "0x10837F40")]
		private NumberFormatter GetClone()
		{
			return null;
		}

		// Token: 0x0400061F RID: 1567
		[Token(Token = "0x400061F")]
		private unsafe static readonly ulong* MantissaBitsTable;

		// Token: 0x04000620 RID: 1568
		[Token(Token = "0x4000620")]
		private unsafe static readonly int* TensExponentTable;

		// Token: 0x04000621 RID: 1569
		[Token(Token = "0x4000621")]
		private unsafe static readonly char* DigitLowerTable;

		// Token: 0x04000622 RID: 1570
		[Token(Token = "0x4000622")]
		private unsafe static readonly char* DigitUpperTable;

		// Token: 0x04000623 RID: 1571
		[Token(Token = "0x4000623")]
		private unsafe static readonly long* TenPowersList;

		// Token: 0x04000624 RID: 1572
		[Token(Token = "0x4000624")]
		private unsafe static readonly int* DecHexDigits;

		// Token: 0x04000625 RID: 1573
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000625")]
		private NumberFormatInfo _nfi;

		// Token: 0x04000626 RID: 1574
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000626")]
		private char[] _cbuf;

		// Token: 0x04000627 RID: 1575
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000627")]
		private bool _NaN;

		// Token: 0x04000628 RID: 1576
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000628")]
		private bool _infinity;

		// Token: 0x04000629 RID: 1577
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000629")]
		private bool _isCustomFormat;

		// Token: 0x0400062A RID: 1578
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062A")]
		private bool _specifierIsUpper;

		// Token: 0x0400062B RID: 1579
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062B")]
		private bool _positive;

		// Token: 0x0400062C RID: 1580
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x400062C")]
		private char _specifier;

		// Token: 0x0400062D RID: 1581
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400062D")]
		private int _precision;

		// Token: 0x0400062E RID: 1582
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400062E")]
		private int _defPrecision;

		// Token: 0x0400062F RID: 1583
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400062F")]
		private int _digitsLen;

		// Token: 0x04000630 RID: 1584
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000630")]
		private int _offset;

		// Token: 0x04000631 RID: 1585
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000631")]
		private int _decPointPos;

		// Token: 0x04000632 RID: 1586
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000632")]
		private uint _val1;

		// Token: 0x04000633 RID: 1587
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000633")]
		private uint _val2;

		// Token: 0x04000634 RID: 1588
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000634")]
		private uint _val3;

		// Token: 0x04000635 RID: 1589
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000635")]
		private uint _val4;

		// Token: 0x04000636 RID: 1590
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000636")]
		private int _ind;

		// Token: 0x04000637 RID: 1591
		[Token(Token = "0x4000637")]
		[ThreadStatic]
		private static NumberFormatter threadNumberFormatter;

		// Token: 0x04000638 RID: 1592
		[Token(Token = "0x4000638")]
		[ThreadStatic]
		private static NumberFormatter userFormatProvider;

		// Token: 0x02000182 RID: 386
		[Token(Token = "0x2000182")]
		private class CustomInfo
		{
			// Token: 0x06000EEB RID: 3819 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000EEB")]
			[Address(RVA = "0x82D5B0", Offset = "0x82C9B0", VA = "0x1082D5B0")]
			public static void GetActiveSection(string format, ref bool positive, bool zero, ref int offset, ref int length)
			{
			}

			// Token: 0x06000EEC RID: 3820 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000EEC")]
			[Address(RVA = "0x82D880", Offset = "0x82CC80", VA = "0x1082D880")]
			public static NumberFormatter.CustomInfo Parse(string format, int offset, int length, NumberFormatInfo nfi)
			{
				return null;
			}

			// Token: 0x06000EED RID: 3821 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6000EED")]
			[Address(RVA = "0x82CFC0", Offset = "0x82C3C0", VA = "0x1082CFC0")]
			public string Format(string format, int offset, int length, NumberFormatInfo nfi, bool positive, StringBuilder sb_int, StringBuilder sb_dec, StringBuilder sb_exp)
			{
				return null;
			}

			// Token: 0x06000EEE RID: 3822 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000EEE")]
			[Address(RVA = "0x82DB90", Offset = "0x82CF90", VA = "0x1082DB90")]
			public CustomInfo()
			{
			}

			// Token: 0x04000639 RID: 1593
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000639")]
			public bool UseGroup;

			// Token: 0x0400063A RID: 1594
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400063A")]
			public int DecimalDigits;

			// Token: 0x0400063B RID: 1595
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400063B")]
			public int DecimalPointPos;

			// Token: 0x0400063C RID: 1596
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400063C")]
			public int DecimalTailSharpDigits;

			// Token: 0x0400063D RID: 1597
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400063D")]
			public int IntegerDigits;

			// Token: 0x0400063E RID: 1598
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400063E")]
			public int IntegerHeadSharpDigits;

			// Token: 0x0400063F RID: 1599
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400063F")]
			public int IntegerHeadPos;

			// Token: 0x04000640 RID: 1600
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000640")]
			public bool UseExponent;

			// Token: 0x04000641 RID: 1601
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000641")]
			public int ExponentDigits;

			// Token: 0x04000642 RID: 1602
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000642")]
			public int ExponentTailSharpDigits;

			// Token: 0x04000643 RID: 1603
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000643")]
			public bool ExponentNegativeSignOnly;

			// Token: 0x04000644 RID: 1604
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000644")]
			public int DividePlaces;

			// Token: 0x04000645 RID: 1605
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000645")]
			public int Percents;

			// Token: 0x04000646 RID: 1606
			[FieldOffset(Offset = "0x3C")]
			[Token(Token = "0x4000646")]
			public int Permilles;
		}
	}
}
