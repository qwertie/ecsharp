// Generated from Les3Lexer.ecs by LeMP custom tool. LeMP version: 30.4.0.0
// Note: you can give command-line arguments to the tool via 'Custom Tool Namespace':
// --no-out-header       Suppress this message
// --verbose             Allow verbose messages (shown by VS as 'warnings')
// --timeout=X           Abort processing thread after X seconds (default: 10)
// --macros=FileName.dll Load macros from FileName.dll, path relative to this file 
// Use #importMacros to use macros in a given namespace, e.g. #importMacros(Loyc.LLPG);
using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using Loyc;	// optional (for IMessageSink, Symbol, etc.)
using Loyc.Collections;	// optional (many handy interfaces & classes)
using Loyc.Syntax.Lexing;	// For BaseLexer
namespace Loyc.Syntax.Les
{
	#pragma warning disable 162, 642, 8600, 8602, 8603, 8604, 8625
	using TT = TokenType;	// Abbreviate TokenType as TT
	using P = LesPrecedence;
	using S = CodeSymbols;

	public partial class Les3Lexer
	{
		static readonly Symbol sy_c = (Symbol) "c", sy__apos_commat = (Symbol) "'@";

		void DotIndent()
		{
			int la0, la1;
			// Line 36: ([.] ([\t] | [ ] ([ ])*))*
			for (;;) {
				la0 = LA0;
				if (la0 == '.') {
					la1 = LA(1);
					if (la1 == '\t' || la1 == ' ') {
						Skip();
						// Line 36: ([\t] | [ ] ([ ])*)
						la0 = LA0;
						if (la0 == '\t')
							Skip();
						else {
							Match(' ');
							// Line 36: ([ ])*
							for (;;) {
								la0 = LA0;
								if (la0 == ' ')
									Skip();
								else
									break;
							}
						}
					} else
						break;
				} else
					break;
			}
		}

		object Newline(bool ignoreIndent = false)
		{
			int la0;
			int ch_vert = 0;
			// Line 39: ([\r] ([\n])? | [\n])
			la0 = LA0;
			if (la0 == '\r') {
				Skip();
				// Line 39: ([\n])?
				la0 = LA0;
				if (la0 == '\n')
					Skip();
			} else
				Match('\n');
			// line 40
			AfterNewline(ignoreIndent, skipIndent: true);
			// Line 41: greedy([|])?
			la0 = LA0;
			if (la0 == '|')
				ch_vert = MatchAny();
			// line 45
			return _brackStack.Last == TokenType.LBrace && ch_vert != '|' ? null : WhitespaceTag.Value;
		}

		object SLComment()
		{
			int la0, la1;
			Skip();
			Skip();
			// Line 47: nongreedy([^\$])*
			for (;;) {
				switch (LA0) {
				case '\\':
					{
						la1 = LA(1);
						if (la1 == '\\')
							goto stop;
						else
							Skip();
					}
					break;
				case -1: case '\n': case '\r':
					goto stop;
				default:
					Skip();
					break;
				}
			}
		stop:;
			// Line 47: ([\\] [\\] | [\$\n\r] => )
			la0 = LA0;
			if (la0 == '\\') {
				Skip();
				Match('\\');
			} else { }
			// line 48
			return WhitespaceTag.Value;
		}

		object MLComment()
		{
			int la1;
			Skip();
			Skip();
			// Line 51: nongreedy( MLComment / Newline / [^\$] )*
			for (;;) {
				switch (LA0) {
				case '*':
					{
						la1 = LA(1);
						if (la1 == '/')
							goto stop;
						else
							Skip();
					}
					break;
				case -1:
					goto stop;
				case '/':
					{
						la1 = LA(1);
						if (la1 == '*')
							MLComment();
						else
							Skip();
					}
					break;
				case '\n': case '\r':
					Newline(true);
					break;
				default:
					Skip();
					break;
				}
			}
		stop:;
			Match('*');
			Match('/');
			// line 52
			return WhitespaceTag.Value;
		}
		static readonly HashSet<int> Number_set0 = NewSetOfRanges('#', '#', 'A', 'Z', '_', '_', 'a', 'z');

		object Number()
		{
			int la0, la1;
			// Line 57: ([−])?
			la0 = LA0;
			if (la0 == '−')
				Skip();
			// Line 59: ( &([0] [Xx] ([.])? [0-9A-Fa-f]) HexNumber / &([0] [Bb] ([.])? [01]) BinNumber / DecNumber )
			la0 = LA0;
			if (la0 == '0') {
				if (Try_Number_Test0(0)) {
					if (Try_Number_Test1(0)) {
						switch (LA(1)) {
						case 'X': case 'x':
							HexNumber();
							break;
						case 'B': case 'b':
							BinNumber();
							break;
						default:
							DecNumber();
							break;
						}
					} else {
						la1 = LA(1);
						if (la1 == 'X' || la1 == 'x')
							HexNumber();
						else
							DecNumber();
					}
				} else if (Try_Number_Test1(0)) {
					la1 = LA(1);
					if (la1 == 'B' || la1 == 'b')
						BinNumber();
					else
						DecNumber();
				} else
					DecNumber();
			} else
				DecNumber();
			// line 62
			_textValue = Text();
			// line 63
			UString suffix = UString.Empty;
			// Line 64: (NormalId)?
			la0 = LA0;
			if (Number_set0.Contains(la0)) {
				// line 64
				int suffixStart = InputPosition;
				NormalId();
				// line 66
				suffix = Text(suffixStart);
			}
			// line 68
			return GetTypeMarkerSymbol(suffix, true);
		}

		void DecDigits()
		{
			int la0, la1;
			MatchRange('0', '9');
			// Line 70: ([0-9])*
			for (;;) {
				la0 = LA0;
				if (la0 >= '0' && la0 <= '9')
					Skip();
				else
					break;
			}
			// Line 70: greedy(['_] [0-9] ([0-9])*)*
			for (;;) {
				la0 = LA0;
				if (la0 == '\'' || la0 == '_') {
					la1 = LA(1);
					if (la1 >= '0' && la1 <= '9') {
						Skip();
						Skip();
						// Line 70: ([0-9])*
						for (;;) {
							la0 = LA0;
							if (la0 >= '0' && la0 <= '9')
								Skip();
							else
								break;
						}
					} else
						break;
				} else
					break;
			}
		}
		static readonly HashSet<int> HexDigit_set0 = NewSetOfRanges('0', '9', 'A', 'F', 'a', 'f');

		void HexDigit()
		{
			Match(HexDigit_set0);
		}

		void HexDigits()
		{
			int la0, la1;
			Skip();
			// Line 72: greedy([0-9A-Fa-f])*
			for (;;) {
				la0 = LA0;
				if (HexDigit_set0.Contains(la0))
					Skip();
				else
					break;
			}
			// Line 72: greedy(['_] [0-9A-Fa-f] greedy([0-9A-Fa-f])*)*
			for (;;) {
				la0 = LA0;
				if (la0 == '\'' || la0 == '_') {
					la1 = LA(1);
					if (HexDigit_set0.Contains(la1)) {
						Skip();
						Skip();
						// Line 72: greedy([0-9A-Fa-f])*
						for (;;) {
							la0 = LA0;
							if (HexDigit_set0.Contains(la0))
								Skip();
							else
								break;
						}
					} else
						break;
				} else
					break;
			}
		}

		void DecNumber()
		{
			int la0, la1;
			// Line 75: (DecDigits | [.] DecDigits => )
			la0 = LA0;
			if (la0 >= '0' && la0 <= '9')
				DecDigits();
			else { }
			// Line 76: ([.] DecDigits)?
			la0 = LA0;
			if (la0 == '.') {
				la1 = LA(1);
				if (la1 >= '0' && la1 <= '9') {
					Skip();
					DecDigits();
				}
			}
			// Line 77: greedy([Ee] ([+\-])? DecDigits)?
			la0 = LA0;
			if (la0 == 'E' || la0 == 'e') {
				la1 = LA(1);
				if (la1 == '+' || la1 == '-' || la1 >= '0' && la1 <= '9') {
					Skip();
					// Line 77: ([+\-])?
					la0 = LA0;
					if (la0 == '+' || la0 == '-')
						Skip();
					DecDigits();
				}
			}
		}
		static readonly HashSet<int> HexNumber_set0 = NewSetOfRanges('0', '9', 'A', 'F', 'P', 'P', 'a', 'f', 'p', 'p');

		void HexNumber()
		{
			int la0, la1;
			Skip();
			Skip();
			// Line 81: (HexDigits | [.] HexDigits => )
			la0 = LA0;
			if (HexDigit_set0.Contains(la0))
				HexDigits();
			else { }
			// Line 82: ([.] ([Pp] | [0-9A-Fa-f]) => [.] greedy(HexDigits)? greedy([Pp] ([+\-])? DecDigits)?)?
			la0 = LA0;
			if (la0 == '.') {
				la1 = LA(1);
				if (HexNumber_set0.Contains(la1)) {
					Skip();
					// Line 83: greedy(HexDigits)?
					la0 = LA0;
					if (HexDigit_set0.Contains(la0))
						HexDigits();
					// Line 84: greedy([Pp] ([+\-])? DecDigits)?
					la0 = LA0;
					if (la0 == 'P' || la0 == 'p') {
						la1 = LA(1);
						if (la1 == '+' || la1 == '-' || la1 >= '0' && la1 <= '9') {
							Skip();
							// Line 84: ([+\-])?
							la0 = LA0;
							if (la0 == '+' || la0 == '-')
								Skip();
							DecDigits();
						}
					}
				}
			}
			// line 86
			_style = NodeStyle.HexLiteral;
		}

		void BinNumber()
		{
			int la0, la1;
			Skip();
			Skip();
			// Line 89: (DecDigits | [.] DecDigits => )
			la0 = LA0;
			if (la0 >= '0' && la0 <= '9')
				DecDigits();
			else { }
			// Line 90: ([.] DecDigits)?
			la0 = LA0;
			if (la0 == '.') {
				la1 = LA(1);
				if (la1 >= '0' && la1 <= '9') {
					Skip();
					DecDigits();
				}
			}
			// Line 91: greedy([Pp] ([+\-])? DecDigits)?
			la0 = LA0;
			if (la0 == 'P' || la0 == 'p') {
				la1 = LA(1);
				if (la1 == '+' || la1 == '-' || la1 >= '0' && la1 <= '9') {
					Skip();
					// Line 91: ([+\-])?
					la0 = LA0;
					if (la0 == '+' || la0 == '-')
						Skip();
					DecDigits();
				}
			}
			// line 92
			_style = NodeStyle.BinaryLiteral;
		}

		void SQChar()
		{
			int la0;
			// line 102
			bool parseNeeded = false;
			Skip();
			// Line 103: ([\\] [^\$\n\r] ([^\$\n\r'])* | ((55296..56319) ((56320..57343))? / [^\$\n\r'\\]))
			la0 = LA0;
			if (la0 == '\\') {
				Skip();
				MatchExcept('\n', '\r');
				// Line 103: ([^\$\n\r'])*
				for (;;) {
					la0 = LA0;
					if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '\''))
						Skip();
					else
						break;
				}
				// line 103
				parseNeeded = true;
			} else {
				// Line 99: ((55296..56319) ((56320..57343))? / [^\$\n\r'\\])
				la0 = LA0;
				if (la0 >= 55296 && la0 <= 56319) {
					Skip();
					// Line 99: ((56320..57343))?
					la0 = LA0;
					if (la0 >= 56320 && la0 <= 57343)
						Skip();
				} else
					MatchExcept('\n', '\r', '\'', '\\');
			}
			Match('\'');
			// line 104
			_textValue = UnescapeSQStringValue(parseNeeded);
		}

		void DQString()
		{
			int la0, la1;
			// line 107
			bool parseNeeded = false;
			Skip();
			// Line 109: ( [\\] [^\$\n\r] | &(([\r] ([\n])? | [\n]) ([\t ])* ["]) Newline ([\t ])* ["] | [^\$\n\r"\\] )*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					la1 = LA(1);
					if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
						Skip();
						Skip();
						// line 109
						parseNeeded = true;
					} else
						break;
				} else if (la0 == '\n' || la0 == '\r') {
					if (Try_DQString_Test0(0)) {
						Newline(true);
						// Line 112: ([\t ])*
						for (;;) {
							la0 = LA0;
							if (la0 == '\t' || la0 == ' ')
								Skip();
							else
								break;
						}
						Match('"');
						// line 112
						parseNeeded = true;
					} else
						break;
				} else if (!(la0 == -1 || la0 == '"'))
					Skip();
				else
					break;
			}
			// Line 115: (["] / {..})
			la0 = LA0;
			if (la0 == '"')
				Skip();
			else
				// line 115
				parseNeeded = true;
			// line 116
			_textValue = GetUnescapedString(parseNeeded, isTripleQuoted: false);
		}

		void TQString()
		{
			int la0, la1, la2;
			// Line 119: (["] ["] ["] nongreedy(Newline / [^\$])* ["] ["] ["] | ['] ['] ['] nongreedy(Newline / [^\$])* ['] ['] ['])
			la0 = LA0;
			if (la0 == '"') {
				// line 119
				_style = NodeStyle.TDQStringLiteral;
				Skip();
				Match('"');
				Match('"');
				// Line 120: nongreedy(Newline / [^\$])*
				for (;;) {
					switch (LA0) {
					case '"':
						{
							la1 = LA(1);
							if (la1 == '"') {
								la2 = LA(2);
								if (la2 == '"')
									goto stop;
								else
									Skip();
							} else
								Skip();
						}
						break;
					case -1:
						goto stop;
					case '\n': case '\r':
						Newline(true);
						break;
					default:
						Skip();
						break;
					}
				}
			stop:;
				Match('"');
				Match('"');
				Match('"');
			} else {
				// line 121
				_style = NodeStyle.TQStringLiteral;
				Match('\'');
				Match('\'');
				Match('\'');
				// Line 122: nongreedy(Newline / [^\$])*
				for (;;) {
					switch (LA0) {
					case '\'':
						{
							la1 = LA(1);
							if (la1 == '\'') {
								la2 = LA(2);
								if (la2 == '\'')
									goto stop2;
								else
									Skip();
							} else
								Skip();
						}
						break;
					case -1:
						goto stop2;
					case '\n': case '\r':
						Newline(true);
						break;
					default:
						Skip();
						break;
					}
				}
			stop2:;
				Match('\'');
				Match('\'');
				Match('\'');
			}
			// line 123
			_textValue = GetUnescapedString(true, isTripleQuoted: true);
		}

		void BQString(out bool parseNeeded)
		{
			int la0;
			// line 126
			parseNeeded = false;
			Skip();
			// Line 127: ([\\] [^\$\n\r] | [^\$\n\r\\`])*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					Skip();
					MatchExcept('\n', '\r');
					// line 127
					parseNeeded = true;
				} else if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '`'))
					Skip();
				else
					break;
			}
			// Line 128: ([`])
			la0 = LA0;
			if (la0 == '`')
				Skip();
			else {
				// line 128
				parseNeeded = true;
				Error(0, "Expected closing backquote");
			}
		}
		static readonly HashSet<int> LettersOrPunc_set0 = NewSetOfRanges('!', '!', '#', '&', '*', '+', '-', ':', '<', '?', 'A', 'Z', '^', '_', 'a', 'z', '|', '|', '~', '~');

		void LettersOrPunc()
		{
			Match(LettersOrPunc_set0);
		}

		object Operator()
		{
			int la0, la1;
			object result = default(object);
			// Line 141: (([$])? ([!%&*+\-/:<-?^|~] | [.] [^0-9] =>  greedy([.])*) ([!%&*+\-/:<-?^|~] | [.] [^0-9] =>  greedy([.])*)* / [$])
			do {
				la0 = LA0;
				if (la0 == '$') {
					switch (LA(1)) {
					case '!': case '%': case '&': case '*':
					case '+': case '-': case '.': case '/':
					case ':': case '<': case '=': case '>':
					case '?': case '^': case '|': case '~':
						goto match1;
					default:
						Skip();
						break;
					}
				} else
					goto match1;
				break;
			match1:
				{
					// Line 141: ([$])?
					la0 = LA0;
					if (la0 == '$')
						Skip();
					// Line 141: ([!%&*+\-/:<-?^|~] | [.] [^0-9] =>  greedy([.])*)
					switch (LA0) {
					case '!': case '%': case '&': case '*':
					case '+': case '-': case '/': case ':':
					case '<': case '=': case '>': case '?':
					case '^': case '|': case '~':
						Skip();
						break;
					default:
						{
							Match('.');
							// Line 141: greedy([.])*
							for (;;) {
								la0 = LA0;
								if (la0 == '.')
									Skip();
								else
									break;
							}
						}
						break;
					}
					// Line 141: ([!%&*+\-/:<-?^|~] | [.] [^0-9] =>  greedy([.])*)*
					for (;;) {
						switch (LA0) {
						case '!': case '%': case '&': case '*':
						case '+': case '-': case '/': case ':':
						case '<': case '=': case '>': case '?':
						case '^': case '|': case '~':
							Skip();
							break;
						case '.':
							{
								la1 = LA(1);
								if (!(la1 >= '0' && la1 <= '9')) {
									Skip();
									// Line 141: greedy([.])*
									for (;;) {
										la0 = LA0;
										if (la0 == '.')
											Skip();
										else
											break;
									}
								} else
									goto stop;
							}
							break;
						default:
							goto stop;
						}
					}
				stop:;
				}
			} while (false);
			// line 142
			result = ParseOp(out _type);
			return result;
		}

		object SQOperator()
		{
			int la0;
			Skip();
			// Line 146: ([#A-Z_a-z] ([#A-Z_a-z])*)?
			la0 = LA0;
			if (Number_set0.Contains(la0)) {
				Skip();
				// Line 146: ([#A-Z_a-z])*
				for (;;) {
					la0 = LA0;
					if (Number_set0.Contains(la0))
						Skip();
					else
						break;
				}
				// line 146
				_type = TT.PreOrSufOp;
			}
			// line 147
			return (Symbol) Text();
		}
		static readonly HashSet<int> TreeDefOrBackRef_set0 = NewSetOfRanges('#', '#', '0', '9', 'A', 'Z', '_', '_', 'a', 'z');

		object TreeDefOrBackRef()
		{
			int la0;
			Skip();
			Skip();
			// line 151
			int idStart = InputPosition;
			IdContChar();
			// Line 152: greedy(IdContChar)*
			for (;;) {
				la0 = LA0;
				if (TreeDefOrBackRef_set0.Contains(la0))
					IdContChar();
				else if (la0 == '\'') {
					if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
						IdContChar();
					else
						break;
				} else
					break;
			}
			// line 153
			return null;
		}

		object Id()
		{
			int la0, la1, la2;
			// line 159
			UString idText;
			// Line 160: (BQString | NormalId)
			la0 = LA0;
			if (la0 == '`') {
				BQString(out bool parseNeeded);
				// line 160
				idText = GetUnescapedString(parseNeeded, false);
			} else {
				NormalId();
				// line 161
				idText = Text();
			}
			// Line 164: ((TQString / DQString) / {..})
			do {
				la0 = LA0;
				if (la0 == '"')
					goto match1;
				else if (la0 == '\'') {
					la1 = LA(1);
					if (la1 == '\'') {
						la2 = LA(2);
						if (la2 == '\'')
							goto match1;
						else
							goto match2;
					} else
						goto match2;
				} else
					goto match2;
			match1:
				{
					// line 165
					var old_startPosition_10 = _startPosition;
					try {
						_startPosition = InputPosition;
						_type = TT.Literal;
						// Line 169: (TQString / DQString)
						la0 = LA0;
						if (la0 == '"') {
							la1 = LA(1);
							if (la1 == '"') {
								la2 = LA(2);
								if (la2 == '"')
									TQString();
								else
									DQString();
							} else
								DQString();
						} else
							TQString();
						// line 170
						return GetTypeMarkerSymbol(idText, false);
					} finally {
						_startPosition = old_startPosition_10;
					}
				}
				break;
			match2:
				{
					// line 172
					if (_type != TT.BQId) {
						if (idText == "true") {
							_type = TT.Literal;
							return G.BoxedTrue;
						}
						if (idText == "false") {
							_type = TT.Literal;
							return G.BoxedFalse;
						}
						if (idText == "null") {
							_type = TT.Literal;
							return null;
						}
					}
					return (Symbol) idText;
				}
			} while (false);
		}

		void IdContChar()
		{
			int la0;
			// Line 184: ( [#A-Z_a-z] | [0-9] | ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} )
			la0 = LA0;
			if (Number_set0.Contains(la0))
				Skip();
			else if (la0 >= '0' && la0 <= '9')
				Skip();
			else {
				Match('\'');
				Check(!(LA(0) == '\'' && LA(0 + 1) == '\''), "Did not expect LA($LI) == '\\'' && LA($LI + 1) == '\\''");
			}
		}

		bool Try_ScanIdContChar(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return ScanIdContChar();
		}
		bool ScanIdContChar()
		{
			int la0;
			// Line 184: ( [#A-Z_a-z] | [0-9] | ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} )
			la0 = LA0;
			if (Number_set0.Contains(la0))
				Skip();
			else if (la0 >= '0' && la0 <= '9')
				Skip();
			else {
				if (!TryMatch('\''))
					return false;
				if (LA(0) == '\'' && LA(0 + 1) == '\'')
					return false;
			}
			return true;
		}

		private void NormalId()
		{
			int la0;
			Match(Number_set0);
			// Line 186: greedy(IdContChar)*
			for (;;) {
				la0 = LA0;
				if (TreeDefOrBackRef_set0.Contains(la0))
					IdContChar();
				else if (la0 == '\'') {
					if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
						IdContChar();
					else
						break;
				} else
					break;
			}
		}

		object Shebang()
		{
			int la0;
			Check(InputPosition == 0, "Expected InputPosition == 0");
			Skip();
			Skip();
			// Line 191: ([^\$\n\r])*
			for (;;) {
				la0 = LA0;
				if (!(la0 == -1 || la0 == '\n' || la0 == '\r'))
					Skip();
				else
					break;
			}
			// Line 191: (Newline)?
			la0 = LA0;
			if (la0 == '\n' || la0 == '\r')
				Newline();
			// line 192
			return WhitespaceTag.Value;
		}

		public override Maybe<Token> NextToken()
		{
			int la0, la1, la2, la3;
			object value = default(object);
			// Line 197: (Spaces / &{InputPosition == _lineStartAt} [.] [\t ] => DotIndent)?
			la0 = LA0;
			if (la0 == '\t' || la0 == ' ')
				Spaces();
			else if (la0 == '.') {
				if (InputPosition == _lineStartAt) {
					la1 = LA(1);
					if (la1 == '\t' || la1 == ' ')
						DotIndent();
				}
			}
			// line 199
			_startPosition = InputPosition;
			_style = 0;
			_textValue = default(UString);
			if (LA0 == -1) {
				return NoValue.Value;
			}
			// Line 206: ( Shebang / [`] => Id / Id / Newline / SLComment / MLComment / Number / TQString / DQString / SQChar / SQOperator / [,] / [;] / [(] / [)] / [[] / [\]] / [{] / [}] / [@] [.] [#A-Z_a-z] => TreeDefOrBackRef / TreeDefOrBackRef / [@] / Operator )
			do {
				switch (LA0) {
				case '#':
					{
						la1 = LA(1);
						if (la1 == '!') {
							// line 206
							_type = TT.Shebang;
							value = Shebang();
						} else
							goto matchId;
					}
					break;
				case '`':
					{
						// line 207
						_type = TT.BQId;
						value = Id();
					}
					break;
				case 'A': case 'B': case 'C': case 'D':
				case 'E': case 'F': case 'G': case 'H':
				case 'I': case 'J': case 'K': case 'L':
				case 'M': case 'N': case 'O': case 'P':
				case 'Q': case 'R': case 'S': case 'T':
				case 'U': case 'V': case 'W': case 'X':
				case 'Y': case 'Z': case '_': case 'a':
				case 'b': case 'c': case 'd': case 'e':
				case 'f': case 'g': case 'h': case 'i':
				case 'j': case 'k': case 'l': case 'm':
				case 'n': case 'o': case 'p': case 'q':
				case 'r': case 's': case 't': case 'u':
				case 'v': case 'w': case 'x': case 'y':
				case 'z':
					goto matchId;
				case '\n': case '\r':
					{
						// line 209
						_type = TT.Newline;
						value = Newline();
					}
					break;
				case '/':
					{
						la1 = LA(1);
						if (la1 == '/') {
							// line 210
							_type = TT.SLComment;
							value = SLComment();
						} else if (la1 == '*') {
							// line 211
							_type = TT.MLComment;
							value = MLComment();
						} else
							value = Operator();
					}
					break;
				case '0': case '1': case '2': case '3':
				case '4': case '5': case '6': case '7':
				case '8': case '9': case '−':
					goto matchNumber;
				case '.':
					{
						la1 = LA(1);
						if (la1 >= '0' && la1 <= '9')
							goto matchNumber;
						else
							value = Operator();
					}
					break;
				case '"':
					{
						la1 = LA(1);
						if (la1 == '"') {
							la2 = LA(2);
							if (la2 == '"') {
								la3 = LA(3);
								if (la3 != -1)
									goto matchTQString;
								else
									goto matchDQString;
							} else
								goto matchDQString;
						} else
							goto matchDQString;
					}
				case '\'':
					{
						la1 = LA(1);
						if (la1 == '\'') {
							la2 = LA(2);
							if (la2 == '\'') {
								la3 = LA(3);
								if (la3 != -1)
									goto matchTQString;
								else
									goto matchSQOperator;
							} else
								goto matchSQOperator;
						} else if (la1 == '\\') {
							la2 = LA(2);
							if (!(la2 == -1 || la2 == '\n' || la2 == '\r')) {
								la3 = LA(3);
								if (!(la3 == -1 || la3 == '\n' || la3 == '\r'))
									goto matchSQChar;
								else
									goto matchSQOperator;
							} else
								goto matchSQOperator;
						} else if (la1 >= 55296 && la1 <= 56319) {
							la2 = LA(2);
							if (la2 >= 56320 && la2 <= 57343) {
								la3 = LA(3);
								if (la3 == '\'')
									goto matchSQChar;
								else
									goto matchSQOperator;
							} else if (la2 == '\'')
								goto matchSQChar;
							else
								goto matchSQOperator;
						} else if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
							la2 = LA(2);
							if (la2 == '\'')
								goto matchSQChar;
							else
								goto matchSQOperator;
						} else
							goto matchSQOperator;
					}
				case ',':
					{
						// line 217
						_type = TT.Comma;
						Skip();
						// line 217
						value = S.Comma;
					}
					break;
				case ';':
					{
						// line 218
						_type = TT.Semicolon;
						Skip();
						// line 218
						value = S.Semicolon;
					}
					break;
				case '(':
					{
						// line 219
						_type = TT.LParen;
						Skip();
						// line 219
						_brackStack.Add(_type);
					}
					break;
				case ')':
					{
						// line 220
						_type = TT.RParen;
						Skip();
						while (_brackStack[_brackStack.Count - 1, default(TT)] == TT.LBrack)
							_brackStack.Pop();
						if (_brackStack.Count > 1 && _brackStack.Last == TT.LParen)
							_brackStack.Pop();
					}
					break;
				case '[':
					{
						// line 221
						_type = TT.LBrack;
						Skip();
						// line 221
						_brackStack.Add(_type);
					}
					break;
				case ']':
					{
						// line 222
						_type = TT.RBrack;
						Skip();
						while (_brackStack[_brackStack.Count - 1, default(TT)] == TT.LParen)
							_brackStack.Pop();
						if (_brackStack.Count > 1 && _brackStack.Last == TT.LBrack)
							_brackStack.Pop();
					}
					break;
				case '{':
					{
						// line 223
						_type = TT.LBrace;
						Skip();
						// line 223
						_brackStack.Add(_type);
					}
					break;
				case '}':
					{
						// line 224
						_type = TT.RBrace;
						Skip();
						while (_brackStack[_brackStack.Count - 1, default(TT)] != TT.LBrace)
							_brackStack.Pop();
						if (_brackStack.Count > 1 && true)
							_brackStack.Pop();
					}
					break;
				case '@':
					{
						la1 = LA(1);
						if (la1 == '.') {
							la2 = LA(2);
							if (Number_set0.Contains(la2)) {
								// line 225
								_type = TT.TreeDef;
								value = TreeDefOrBackRef();
							} else if (la2 >= '0' && la2 <= '9')
								goto matchTreeDefOrBackRef;
							else if (la2 == '\'') {
								if (!(LA(3) == '\'' && LA(3 + 1) == '\''))
									goto matchTreeDefOrBackRef;
								else
									goto match22;
							} else
								goto match22;
						} else if (la1 == '@') {
							la2 = LA(2);
							if (TreeDefOrBackRef_set0.Contains(la2))
								goto matchTreeDefOrBackRef;
							else if (la2 == '\'') {
								if (!(LA(3) == '\'' && LA(3 + 1) == '\''))
									goto matchTreeDefOrBackRef;
								else
									goto match22;
							} else
								goto match22;
						} else
							goto match22;
					}
					break;
				case '!': case '$': case '%': case '&':
				case '*': case '+': case '-': case ':':
				case '<': case '=': case '>': case '?':
				case '^': case '|': case '~':
					value = Operator();
					break;
				default:
					{
						MatchExcept();
						// line 229
						_type = TT.Unknown;
					}
					break;
				}
				break;
			matchId:
				{
					// line 208
					_type = TT.Id;
					value = Id();
				}
				break;
			matchNumber:
				{
					// line 212
					_type = TT.Literal;
					value = Number();
				}
				break;
			matchTQString:
				{
					// line 213
					_type = TT.Literal;
					TQString();
					// line 213
					value = GSymbol.Empty;
				}
				break;
			matchDQString:
				{
					// line 214
					_type = TT.Literal;
					DQString();
					// line 214
					value = GSymbol.Empty;
				}
				break;
			matchSQChar:
				{
					// line 215
					_type = TT.Literal;
					SQChar();
					// line 215
					value = sy_c;
				}
				break;
			matchSQOperator:
				{
					// line 216
					_type = TT.SingleQuote;
					value = SQOperator();
				}
				break;
			matchTreeDefOrBackRef:
				{
					// line 226
					_type = TT.BackRef;
					value = TreeDefOrBackRef();
				}
				break;
			match22:
				{
					// line 227
					_type = TT.At;
					Skip();
					// line 227
					value = sy__apos_commat;
				}
			} while (false);
			// line 231
			Debug.Assert(InputPosition > _startPosition);
			return new Token((int) _type, _startPosition, Text(), _style, value, _textValue);
		}

		public bool TDQStringLine()
		{
			int la0, la1, la2;
			// Line 241: nongreedy([^\$])*
			for (;;) {
				switch (LA0) {
				case '\n': case '\r':
					goto stop;
				case '"':
					{
						la1 = LA(1);
						if (la1 == '"') {
							la2 = LA(2);
							if (la2 == '"')
								goto stop;
							else
								Skip();
						} else
							Skip();
					}
					break;
				case -1:
					goto stop;
				default:
					Skip();
					break;
				}
			}
		stop:;
			// Line 241: (Newline | ["] ["] ["])
			la0 = LA0;
			if (la0 == '\n' || la0 == '\r') {
				Newline(true);
				// line 241
				return false;
			} else {
				Match('"');
				Match('"');
				Match('"');
				// line 241
				return true;
			}
		}

		public bool TSQStringLine()
		{
			int la0, la1, la2;
			// Line 244: nongreedy([^\$])*
			for (;;) {
				switch (LA0) {
				case '\n': case '\r':
					goto stop;
				case '\'':
					{
						la1 = LA(1);
						if (la1 == '\'') {
							la2 = LA(2);
							if (la2 == '\'')
								goto stop;
							else
								Skip();
						} else
							Skip();
					}
					break;
				case -1:
					goto stop;
				default:
					Skip();
					break;
				}
			}
		stop:;
			// Line 244: (Newline | ['] ['] ['])
			la0 = LA0;
			if (la0 == '\n' || la0 == '\r') {
				Newline(true);
				// line 244
				return false;
			} else {
				Match('\'');
				Match('\'');
				Match('\'');
				// line 244
				return true;
			}
		}

		public bool MLCommentLine(ref int nested)
		{
			int la0, la1;
			// Line 247: greedy( &{nested > 0} [*] [/] / [/] [*] / [^\$\n\r*] / [*] &!([/]) )*
			for (;;) {
				la0 = LA0;
				if (la0 == '*') {
					if (nested > 0) {
						la1 = LA(1);
						if (la1 == '/') {
							Skip();
							Skip();
							// line 247
							nested--;
						} else
							goto match4;
					} else {
						la1 = LA(1);
						if (la1 == '*')
							goto match4;
						else if (la1 == '/') {
							if (!Try_MLCommentLine_Test0(1))
								goto match4;
							else
								break;
						} else
							goto match4;
					}
				} else if (la0 == '/') {
					la1 = LA(1);
					if (la1 == '*') {
						Skip();
						Skip();
						// line 248
						nested++;
					} else
						Skip();
				} else if (!(la0 == -1 || la0 == '\n' || la0 == '\r'))
					Skip();
				else
					break;
				continue;
			match4:
				{
					Skip();
					Check(!Try_MLCommentLine_Test0(0), "Did not expect [/]");
				}
			}
			// Line 252: (Newline | [*] [/])
			la0 = LA0;
			if (la0 == '\n' || la0 == '\r') {
				Newline(true);
				// line 252
				return false;
			} else {
				Match('*');
				Match('/');
				// line 252
				return true;
			}
		}

		private bool Try_Number_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return Number_Test0();
		}
		private bool Number_Test0()
		{
			int la0;
			if (!TryMatch('0'))
				return false;
			if (!TryMatch('X', 'x'))
				return false;
			// Line 59: ([.])?
			la0 = LA0;
			if (la0 == '.')
				Skip();
			if (!TryMatch(HexDigit_set0))
				return false;
			return true;
		}

		private bool Try_Number_Test1(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return Number_Test1();
		}
		private bool Number_Test1()
		{
			int la0;
			if (!TryMatch('0'))
				return false;
			if (!TryMatch('B', 'b'))
				return false;
			// Line 60: ([.])?
			la0 = LA0;
			if (la0 == '.')
				Skip();
			if (!TryMatch('0', '1'))
				return false;
			return true;
		}

		private bool Try_DQString_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return DQString_Test0();
		}
		private bool DQString_Test0()
		{
			int la0;
			// Line 111: ([\r] ([\n])? | [\n])
			la0 = LA0;
			if (la0 == '\r') {
				Skip();
				// Line 111: ([\n])?
				la0 = LA0;
				if (la0 == '\n')
					Skip();
			} else if (!TryMatch('\n'))
				return false;
			// Line 111: ([\t ])*
			for (;;) {
				la0 = LA0;
				if (la0 == '\t' || la0 == ' ')
					Skip();
				else
					break;
			}
			if (!TryMatch('"'))
				return false;
			return true;
		}

		private bool Try_MLCommentLine_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return MLCommentLine_Test0();
		}
		private bool MLCommentLine_Test0()
		{
			if (!TryMatch('/'))
				return false;
			return true;
		}
	} ;
}	// braces around the rest of the file are optional