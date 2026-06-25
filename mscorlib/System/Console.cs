using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the standard input, output, and error streams for console applications. This class cannot be inherited.</summary>
	// Token: 0x02000162 RID: 354
	[Token(Token = "0x2000162")]
	public static class Console
	{
		// Token: 0x06000E01 RID: 3585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x724E50", Offset = "0x724250", VA = "0x10724E50")]
		static Console()
		{
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0x724AC0", Offset = "0x723EC0", VA = "0x10724AC0")]
		private static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding)
		{
		}

		/// <summary>Gets the standard error output stream.</summary>
		/// <returns>A <see cref="T:System.IO.TextWriter" /> that represents the standard error output stream.</returns>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000150")]
		public static TextWriter Error
		{
			[Token(Token = "0x6000E03")]
			[Address(RVA = "0x725060", Offset = "0x724460", VA = "0x10725060")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x7246E0", Offset = "0x723AE0", VA = "0x107246E0")]
		private static Stream Open(IntPtr handle, FileAccess access, int bufferSize)
		{
			return null;
		}

		/// <summary>Acquires the standard error stream, which is set to a specified buffer size.</summary>
		/// <param name="bufferSize">The internal stream buffer size.</param>
		/// <returns>The standard error stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is less than or equal to zero.</exception>
		// Token: 0x06000E05 RID: 3589 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x724560", Offset = "0x723960", VA = "0x10724560")]
		public static Stream OpenStandardError(int bufferSize)
		{
			return null;
		}

		/// <summary>Acquires the standard input stream, which is set to a specified buffer size.</summary>
		/// <param name="bufferSize">The internal stream buffer size.</param>
		/// <returns>The standard input stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is less than or equal to zero.</exception>
		// Token: 0x06000E06 RID: 3590 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x7245E0", Offset = "0x7239E0", VA = "0x107245E0")]
		public static Stream OpenStandardInput(int bufferSize)
		{
			return null;
		}

		/// <summary>Acquires the standard output stream, which is set to a specified buffer size.</summary>
		/// <param name="bufferSize">The internal stream buffer size.</param>
		/// <returns>The standard output stream.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="bufferSize" /> is less than or equal to zero.</exception>
		// Token: 0x06000E07 RID: 3591 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x724660", Offset = "0x723A60", VA = "0x10724660")]
		public static Stream OpenStandardOutput(int bufferSize)
		{
			return null;
		}

		/// <summary>Sets the <see cref="P:System.Console.Out" /> property to the specified <see cref="T:System.IO.TextWriter" /> object.</summary>
		/// <param name="newOut">A stream that is the new standard output.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="newOut" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission.</exception>
		// Token: 0x06000E08 RID: 3592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x724A40", Offset = "0x723E40", VA = "0x10724A40")]
		public static void SetOut(TextWriter newOut)
		{
		}

		/// <summary>Writes the specified string value, followed by the current line terminator, to the standard output stream.</summary>
		/// <param name="value">The value to write.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurred.</exception>
		// Token: 0x06000E09 RID: 3593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x724DE0", Offset = "0x7241E0", VA = "0x10724DE0")]
		public static void WriteLine(string value)
		{
		}

		/// <summary>Gets or sets the encoding the console uses to read input.</summary>
		/// <returns>The encoding used to read console input.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property value in a set operation is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">An error occurred during the execution of this operation.</exception>
		/// <exception cref="T:System.Security.SecurityException">Your application does not have permission to perform this operation.</exception>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000151")]
		public static Encoding InputEncoding
		{
			[Token(Token = "0x6000E0A")]
			[Address(RVA = "0x7250B0", Offset = "0x7244B0", VA = "0x107250B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the encoding the console uses to write output.</summary>
		/// <returns>The encoding used to write console output.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property value in a set operation is <see langword="null" />.</exception>
		/// <exception cref="T:System.IO.IOException">An error occurred during the execution of this operation.</exception>
		/// <exception cref="T:System.Security.SecurityException">Your application does not have permission to perform this operation.</exception>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000152")]
		public static Encoding OutputEncoding
		{
			[Token(Token = "0x6000E0B")]
			[Address(RVA = "0x725100", Offset = "0x724500", VA = "0x10725100")]
			get
			{
				return null;
			}
		}

		/// <summary>Obtains the next character or function key pressed by the user. The pressed key is displayed in the console window.</summary>
		/// <returns>An object that describes the <see cref="T:System.ConsoleKey" /> constant and Unicode character, if any, that correspond to the pressed console key. The <see cref="T:System.ConsoleKeyInfo" /> object also describes, in a bitwise combination of <see cref="T:System.ConsoleModifiers" /> values, whether one or more Shift, Alt, or Ctrl modifier keys was pressed simultaneously with the console key.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Console.In" /> property is redirected from some stream other than the console.</exception>
		// Token: 0x06000E0C RID: 3596 RVA: 0x0000BDF0 File Offset: 0x00009FF0
		[Token(Token = "0x6000E0C")]
		[Address(RVA = "0x7248F0", Offset = "0x723CF0", VA = "0x107248F0")]
		public static ConsoleKeyInfo ReadKey()
		{
			return default(ConsoleKeyInfo);
		}

		/// <summary>Obtains the next character or function key pressed by the user. The pressed key is optionally displayed in the console window.</summary>
		/// <param name="intercept">Determines whether to display the pressed key in the console window. <see langword="true" /> to not display the pressed key; otherwise, <see langword="false" />.</param>
		/// <returns>An object that describes the <see cref="T:System.ConsoleKey" /> constant and Unicode character, if any, that correspond to the pressed console key. The <see cref="T:System.ConsoleKeyInfo" /> object also describes, in a bitwise combination of <see cref="T:System.ConsoleModifiers" /> values, whether one or more Shift, Alt, or Ctrl modifier keys was pressed simultaneously with the console key.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Console.In" /> property is redirected from some stream other than the console.</exception>
		// Token: 0x06000E0D RID: 3597 RVA: 0x0000BE08 File Offset: 0x0000A008
		[Token(Token = "0x6000E0D")]
		[Address(RVA = "0x7247E0", Offset = "0x723BE0", VA = "0x107247E0")]
		public static ConsoleKeyInfo ReadKey(bool intercept)
		{
			return default(ConsoleKeyInfo);
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E0E")]
		[Address(RVA = "0x724340", Offset = "0x723740", VA = "0x10724340")]
		internal static void DoConsoleCancelEvent()
		{
		}

		// Token: 0x040005E0 RID: 1504
		[Token(Token = "0x40005E0")]
		internal static TextWriter stdout;

		// Token: 0x040005E1 RID: 1505
		[Token(Token = "0x40005E1")]
		private static TextWriter stderr;

		// Token: 0x040005E2 RID: 1506
		[Token(Token = "0x40005E2")]
		private static TextReader stdin;

		// Token: 0x040005E3 RID: 1507
		[Token(Token = "0x40005E3")]
		private static Encoding inputEncoding;

		// Token: 0x040005E4 RID: 1508
		[Token(Token = "0x40005E4")]
		private static Encoding outputEncoding;

		// Token: 0x040005E5 RID: 1509
		[Token(Token = "0x40005E5")]
		private static ConsoleCancelEventHandler cancel_event;

		// Token: 0x040005E6 RID: 1510
		[Token(Token = "0x40005E6")]
		private static readonly Console.InternalCancelHandler cancel_handler;

		// Token: 0x02000163 RID: 355
		[Token(Token = "0x2000163")]
		private class WindowsConsole
		{
			// Token: 0x06000E0F RID: 3599
			[Token(Token = "0x6000E0F")]
			[Address(RVA = "0x73C1A0", Offset = "0x73B5A0", VA = "0x1073C1A0")]
			private static extern int GetConsoleCP();

			// Token: 0x06000E10 RID: 3600
			[Token(Token = "0x6000E10")]
			[Address(RVA = "0x73C200", Offset = "0x73B600", VA = "0x1073C200")]
			private static extern int GetConsoleOutputCP();

			// Token: 0x06000E11 RID: 3601 RVA: 0x0000BE20 File Offset: 0x0000A020
			[Token(Token = "0x6000E11")]
			[Address(RVA = "0x73C140", Offset = "0x73B540", VA = "0x1073C140")]
			private static bool DoWindowsConsoleCancelEvent(int keyCode)
			{
				return default(bool);
			}

			// Token: 0x06000E12 RID: 3602 RVA: 0x0000BE38 File Offset: 0x0000A038
			[Token(Token = "0x6000E12")]
			[Address(RVA = "0x73C260", Offset = "0x73B660", VA = "0x1073C260")]
			public static int GetInputCodePage()
			{
				return 0;
			}

			// Token: 0x06000E13 RID: 3603 RVA: 0x0000BE50 File Offset: 0x0000A050
			[Token(Token = "0x6000E13")]
			[Address(RVA = "0x73C2F0", Offset = "0x73B6F0", VA = "0x1073C2F0")]
			public static int GetOutputCodePage()
			{
				return 0;
			}

			// Token: 0x06000E14 RID: 3604 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000E14")]
			[Address(RVA = "0x73C380", Offset = "0x73B780", VA = "0x1073C380")]
			static WindowsConsole()
			{
			}

			// Token: 0x040005E7 RID: 1511
			[Token(Token = "0x40005E7")]
			public static bool ctrlHandlerAdded;

			// Token: 0x040005E8 RID: 1512
			[Token(Token = "0x40005E8")]
			private static Console.WindowsConsole.WindowsCancelHandler cancelHandler;

			// Token: 0x02000164 RID: 356
			// (Invoke) Token: 0x06000E16 RID: 3606
			[Token(Token = "0x2000164")]
			private delegate bool WindowsCancelHandler(int keyCode);
		}

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x06000E1A RID: 3610
		[Token(Token = "0x2000165")]
		private delegate void InternalCancelHandler();
	}
}
