// Generated from BlesLexerGrammar.les by LeMP custom tool. LeMP version: 30.4.0.0
// Note: you can give command-line arguments to the tool via 'Custom Tool Namespace':
// --no-out-header       Suppress this message
// --verbose             Allow verbose messages (shown by VS as 'warnings')
// --timeout=X           Abort processing thread after X seconds (default: 10)
// --macros=FileName.dll Load macros from FileName.dll, path relative to this file 
// Use #importMacros to use macros in a given namespace, e.g. #importMacros(Loyc.LLPG);
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Loyc;
using Loyc.Syntax;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	using TT = TokenType;
	using S = CodeSymbols;

	// 0162=Unreachable code detected; 0642=Possibly mistaken empty statement;
	// 86xx=nullability (the generated code is not annotated)
	#pragma warning disable 162, 642, 8600, 8602, 8603, 8604, 8625

	// Lexer for BLES (Basic LES): JSON plus attributes, calls, prefix operators and
	// literals with type markers. The tokens are a subset of LESv3 tokens, except that
	// newlines are always whitespace, strings can use the JSON escape \/, and a string
	// can continue on the next line (a newline, spaces/tabs and '"' are skipped).
	public partial class BlesLexer
	{

		// As in LESv3, `\\` ends a single-line comment early
		private void SLComment()
		{
			int la0, la1;
			Skip();
			Skip();
			// Line 37: greedy([^\$\n\r\\] | [\\] &!{LA($LI) == '\\'})*
			for (;;) {
				la0 = LA0;
				if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '\\'))
					Skip();
				else if (la0 == '\\') {
					if (!(LA(1) == '\\'))
						Skip();
					else
						break;
				} else
					break;
			}
			// Line 37: ([\\] [\\])?
			la0 = LA0;
			if (la0 == '\\') {
				la1 = LA(1);
				if (la1 == '\\') {
					Skip();
					Skip();
				}
			}
			// line 38
			_value = WhitespaceTag.Value;
		}
		
		// Numbers ---------------------------------------------------------------

		private void DecDigits()
		{
			int la0;
			MatchRange('0', '9');
			// Line 43: ([0-9])*
			for (;;) {
				la0 = LA0;
				if (la0 >= '0' && la0 <= '9')
					Skip();
				else
					break;
			}
		}
		static readonly HashSet<int> Number_set0 = NewSetOfRanges('#', '#', 'A', 'Z', '_', '_', 'a', 'z');

		private void Number()
		{
			int la0, la1, la2;
			DecDigits();
			// Line 46: greedy([.] DecDigits)?
			la0 = LA0;
			if (la0 == '.') {
				la1 = LA(1);
				if (la1 >= '0' && la1 <= '9') {
					Skip();
					DecDigits();
				}
			}
			// Line 47: greedy([Ee] ([+\-])? DecDigits)?
			do {
				la0 = LA0;
				if (la0 == 'E' || la0 == 'e') {
					la1 = LA(1);
					if (la1 == '+' || la1 == '-') {
						la2 = LA(2);
						if (la2 >= '0' && la2 <= '9')
							goto match1;
					} else if (la1 >= '0' && la1 <= '9')
						goto match1;
				}
				break;
			match1:
				{
					Skip();
					// Line 47: ([+\-])?
					la0 = LA0;
					if (la0 == '+' || la0 == '-')
						Skip();
					DecDigits();
				}
			} while (false);
			// line 48
			_textValue = Text();
			// Line 49: (NormalId / {..})
			la0 = LA0;
			if (Number_set0.Contains(la0)) {
				// line 49
				int suffixStart = InputPosition;
				NormalId();
				// line 51
				CheckNumberSuffix(suffixStart);
				// line 52
				_value = GetTypeMarkerSymbol(Text(suffixStart), true);
			} else
				// line 53
				_value = GetTypeMarkerSymbol(UString.Empty, true);
		}
		
		// Strings ---------------------------------------------------------------

		private void DQString()
		{
			int la0, la1;
			// line 60
			_hasEscapes = false;
			Skip();
			// Line 62: ( [\\] [^\$\n\r] | &(([\r] ([\n])? | [\n]) ([\t ])* ["]) Newline ([\t ])* ["] | [^\$\n\r"\\] )*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					la1 = LA(1);
					if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
						Skip();
						Skip();
						// line 62
						_hasEscapes = true;
					} else
						break;
				} else if (la0 == '\r') {
					if (Try_DQString_Test0(0)) {
						switch (LA(1)) {
						case '\t': case '\n': case '\r': case ' ':
						case '"':
							goto match2;
						default:
							goto stop;
						}
					} else
						goto stop;
				} else if (la0 == '\n') {
					if (Try_DQString_Test0(0)) {
						la1 = LA(1);
						if (la1 == '\t' || la1 == ' ' || la1 == '"')
							goto match2;
						else
							goto stop;
					} else
						goto stop;
				} else if (!(la0 == -1 || la0 == '"'))
					Skip();
				else
					goto stop;
				continue;
			match2:
				{
					Newline();
					// Line 65: ([\t ])*
					for (;;) {
						la0 = LA0;
						if (la0 == '\t' || la0 == ' ')
							Skip();
						else
							break;
					}
					Match('"');
					// line 65
					_hasEscapes = true;
				}
			}
		stop:;
			// Line 68: (["] / {..})
			la0 = LA0;
			if (la0 == '"')
				Skip();
			else
				// line 68
				_hasEscapes = true;
			// line 69
			_textValue = GetUnescapedString(_hasEscapes);
			// line 70
			_value = GSymbol.Empty;
		}

		// Not supported, but recognized in order to report one error instead of several
		private void TQString()
		{
			int la0, la1, la2;
			Skip();
			Skip();
			Match('\'');
			// Line 75: greedy( Newline / ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} / [^\$\n\r'] )*
			for (;;) {
				la0 = LA0;
				if (la0 == '\n' || la0 == '\r')
					Newline();
				else if (la0 == '\'') {
					if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
						Skip();
					else
						break;
				} else if (la0 != -1)
					Skip();
				else
					break;
			}
			// line 78
			_textValue = CharSource.Slice(_startPosition + 3, InputPosition - _startPosition - 3).ToString();
			// Line 79: greedy(['] ['] ['])?
			la0 = LA0;
			if (la0 == '\'') {
				la1 = LA(1);
				if (la1 == '\'') {
					la2 = LA(2);
					if (la2 == '\'') {
						Skip();
						Skip();
						Skip();
					}
				}
			}
			// line 80
			Error(_startPosition - InputPosition, "Triple-quoted strings are not supported in BLES");
			// line 81
			_value = GSymbol.Empty;
		}

		private void SQChar()
		{
			int la0;
			// line 84
			_hasEscapes = false;
			Skip();
			// Line 86: ( [\\] [^\$\n\r] ([^\$\n\r'])* / (55296..56319) greedy((56320..57343))? / [^\$\n\r'\\] )
			la0 = LA0;
			if (la0 == '\\') {
				Skip();
				MatchExcept('\n', '\r');
				// Line 86: ([^\$\n\r'])*
				for (;;) {
					la0 = LA0;
					if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '\''))
						Skip();
					else
						break;
				}
				// line 86
				_hasEscapes = true;
			} else if (la0 >= 55296 && la0 <= 56319) {
				Skip();
				// Line 87: greedy((56320..57343))?
				la0 = LA0;
				if (la0 >= 56320 && la0 <= 57343)
					Skip();
			} else
				MatchExcept('\n', '\r', '\'', '\\');
			Match('\'');
			// line 91
			_textValue = GetUnescapedString(_hasEscapes);
			// line 92
			_value = _c;
		}

		private void BQString()
		{
			int la0, la1;
			// line 95
			_hasEscapes = false;
			Skip();
			// Line 96: ([\\] [^\$\n\r] | [^\$\n\r\\`])*
			for (;;) {
				la0 = LA0;
				if (la0 == '\\') {
					la1 = LA(1);
					if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
						Skip();
						Skip();
						// line 96
						_hasEscapes = true;
					} else
						break;
				} else if (!(la0 == -1 || la0 == '\n' || la0 == '\r' || la0 == '`'))
					Skip();
				else
					break;
			}
			// Line 97: ([`] / {..})
			la0 = LA0;
			if (la0 == '`')
				Skip();
			else
				// line 97
				_hasEscapes = true;
		}
		
		// Identifiers -----------------------------------------------------------

		private void IdStartChar()
		{
			Match(Number_set0);
		}

		private void IdContChar()
		{
			int la0;
			// Line 104: ( IdStartChar | [0-9] | ['] &!{LA($LI) == '\'' && LA($LI + 1) == '\''} )
			la0 = LA0;
			if (Number_set0.Contains(la0))
				IdStartChar();
			else if (la0 >= '0' && la0 <= '9')
				Skip();
			else {
				Match('\'');
				Check(!(LA(0) == '\'' && LA(0 + 1) == '\''), "Did not expect LA($LI) == '\\'' && LA($LI + 1) == '\\''");
			}
		}
		static readonly HashSet<int> NormalId_set0 = NewSetOfRanges('#', '#', '0', '9', 'A', 'Z', '_', '_', 'a', 'z');

		private void NormalId()
		{
			int la0;
			IdStartChar();
			// Line 106: (IdContChar)*
			for (;;) {
				la0 = LA0;
				if (NormalId_set0.Contains(la0))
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

		private void Id()
		{
			int la0;
			// line 108
			UString idText;
			// Line 109: (BQString | NormalId)
			la0 = LA0;
			if (la0 == '`') {
				BQString();
				// line 109
				_type = TT.BQId;
				idText = GetUnescapedString(_hasEscapes);
			} else {
				NormalId();
				// line 110
				idText = Text();
			}
			// Line 113: (DQString / {..})
			la0 = LA0;
			if (la0 == '"') {
				// line 114
				var old_startPosition_10 = _startPosition;
				try {
					_startPosition = InputPosition;
					_type = TT.Literal;
					DQString();
					// line 119
					_value = GetTypeMarkerSymbol(idText, false);
				} finally {
					_startPosition = old_startPosition_10;
				}
			} else
				// line 120
				_value = ParseIdValue(idText);
		}
		
		// Operators -------------------------------------------------------------
		static readonly HashSet<int> OpChar_set0 = NewSet('!', '%', '&', '*', '+', '-', '.', '/', ':', '<', '=', '>', '?', '^', '|', '~');

		private void OpChar()
		{
			Match(OpChar_set0);
		}

		private void Operator()
		{
			int la0;
			// Line 128: (([$])? OpChar (OpChar)* / [$])
			do {
				la0 = LA0;
				if (la0 == '$') {
					switch (LA(1)) {
					case '!': case '%': case '&': case '*':
					case '+': case '-': case '.': case '/':
					case ':': case '<': case '=': case '>':
					case '?': case '^': case '|': case '~':
						goto matchOpChar;
					default:
						Skip();
						break;
					}
				} else
					goto matchOpChar;
				break;
			matchOpChar:
				{
					// Line 128: ([$])?
					la0 = LA0;
					if (la0 == '$')
						Skip();
					OpChar();
					// Line 128: (OpChar)*
					for (;;) {
						switch (LA0) {
						case '!': case '%': case '&': case '*':
						case '+': case '-': case '.': case '/':
						case ':': case '<': case '=': case '>':
						case '?': case '^': case '|': case '~':
							OpChar();
							break;
						default:
							goto stop;
						}
					}
				stop:;
				}
			} while (false);
			// line 128
			_value = ParseOp();
		}
		
		// Token -----------------------------------------------------------------
		static readonly HashSet<int> NextToken_set0 = NewSetOfRanges('#', '#', '\'', '\'', '0', '9', 'A', 'Z', '_', '_', 'a', 'z');

		public override 
		Maybe<Token> NextToken()
		{
			int la0, la1, la2;
			// line 134
			Spaces();
			_value = null;
			_textValue = default(UString);
			if (LA0 == -1) {
				return NoValue.Value;
			}
			_startPosition = InputPosition;
			// Line 142: ( Newline / SLComment / Number / Id / DQString / TQString / SQChar / [@] [.] IdContChar (IdContChar)* / [@] [@] IdContChar (IdContChar)* / [@] / [,] / [;] / [(] / [)] / [[] / [\]] / [{] / [}] / [:] &([\-] [0-9]) / Operator )
			do {
				la0 = LA0;
				switch (la0) {
				case '\n': case '\r':
					{
						// line 142
						_type = TT.Newline;
						Newline();
						// line 142
						_value = WhitespaceTag.Value;
					}
					break;
				case '/':
					{
						la1 = LA(1);
						if (la1 == '/') {
							// line 143
							_type = TT.SLComment;
							SLComment();
						} else
							Operator();
					}
					break;
				case '0': case '1': case '2': case '3':
				case '4': case '5': case '6': case '7':
				case '8': case '9':
					{
						// line 144
						_type = TT.Literal;
						Number();
					}
					break;
				case '"':
					{
						// line 146
						_type = TT.Literal;
						DQString();
					}
					break;
				case '\'':
					{
						la1 = LA(1);
						if (la1 == '\'') {
							// line 147
							_type = TT.Literal;
							TQString();
						} else if (!(la1 == -1 || la1 == '\n' || la1 == '\r')) {
							// line 148
							_type = TT.Literal;
							SQChar();
						} else
							goto error;
					}
					break;
				case '@':
					{
						la1 = LA(1);
						if (la1 == '.') {
							la2 = LA(2);
							if (NextToken_set0.Contains(la2)) {
								// line 149
								_type = TT.TreeDef;
								Skip();
								Skip();
								IdContChar();
								// Line 149: (IdContChar)*
								for (;;) {
									la0 = LA0;
									if (NormalId_set0.Contains(la0))
										IdContChar();
									else if (la0 == '\'') {
										if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
											IdContChar();
										else
											break;
									} else
										break;
								}
								// line 149
								_value = IdToSymbol(Text().Slice(2));
							} else
								goto match10;
						} else if (la1 == '@') {
							la2 = LA(2);
							if (NextToken_set0.Contains(la2)) {
								// line 150
								_type = TT.BackRef;
								Skip();
								Skip();
								IdContChar();
								// Line 150: (IdContChar)*
								for (;;) {
									la0 = LA0;
									if (NormalId_set0.Contains(la0))
										IdContChar();
									else if (la0 == '\'') {
										if (!(LA(1) == '\'' && LA(1 + 1) == '\''))
											IdContChar();
										else
											break;
									} else
										break;
								}
								// line 150
								_value = IdToSymbol(Text().Slice(2));
							} else
								goto match10;
						} else
							goto match10;
					}
					break;
				case ',':
					{
						// line 152
						_type = TT.Comma;
						Skip();
						// line 152
						_value = S.Comma;
					}
					break;
				case ';':
					{
						// line 153
						_type = TT.Semicolon;
						Skip();
						// line 153
						_value = S.Semicolon;
					}
					break;
				case '(':
					{
						// line 154
						_type = TT.LParen;
						Skip();
					}
					break;
				case ')':
					{
						// line 155
						_type = TT.RParen;
						Skip();
					}
					break;
				case '[':
					{
						// line 156
						_type = TT.LBrack;
						Skip();
					}
					break;
				case ']':
					{
						// line 157
						_type = TT.RBrack;
						Skip();
					}
					break;
				case '{':
					{
						// line 158
						_type = TT.LBrace;
						Skip();
					}
					break;
				case '}':
					{
						// line 159
						_type = TT.RBrace;
						Skip();
					}
					break;
				case ':':
					{
						if (Try_NextToken_Test0(1)) {
							// line 161
							_type = TT.Colon;
							Skip();
							// line 161
							_value = S.Colon;
						} else
							Operator();
					}
					break;
				case '!': case '$': case '%': case '&':
				case '*': case '+': case '-': case '.':
				case '<': case '=': case '>': case '?':
				case '^': case '|': case '~':
					Operator();
					break;
				default:
					if (la0 == '#' || la0 >= 'A' && la0 <= 'Z' || la0 >= '_' && la0 <= 'z') {
						// line 145
						_type = TT.Id;
						Id();
					} else
						goto error;
					break;
				}
				break;
			match10:
				{
					// line 151
					_type = TT.At;
					Skip();
				}
				break;
			error:
				{
					MatchExcept();
					// line 163
					_type = TT.Unknown;
				}
			} while (false);
			// line 165
			Debug.Assert(InputPosition > _startPosition);
			return new Token((int) _type, _startPosition, Text(), default(NodeStyle), _value, _textValue);
		}

		private bool Try_DQString_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return DQString_Test0();
		}
		private bool DQString_Test0()
		{
			int la0;
			// Line 64: ([\r] ([\n])? | [\n])
			la0 = LA0;
			if (la0 == '\r') {
				Skip();
				// Line 64: ([\n])?
				la0 = LA0;
				if (la0 == '\n')
					Skip();
			} else if (!TryMatch('\n'))
				return false;
			// Line 64: ([\t ])*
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

		private bool Try_NextToken_Test0(int lookaheadAmt) {
			using (new SavePosition(this, lookaheadAmt))
				return NextToken_Test0();
		}
		private bool NextToken_Test0()
		{
			if (!TryMatch('-'))
				return false;
			if (!TryMatchRange('0', '9'))
				return false;
			return true;
		}
	}
}