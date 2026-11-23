using System;
using System.Collections.Generic;
using Loyc.Collections;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	using TT = TokenType;

	/// <summary>Lexer for BLES (Basic LES), a superset of JSON and a near-subset of LESv3.
	/// The grammar is in BlesLexerGrammar.les.</summary>
	/// <seealso cref="BlesLanguageService"/>
	public partial class BlesLexer : BaseILexer<ICharSource, Token>, ILexer<Token>
	{
		public BlesLexer(UString text, IMessageSink errorSink) : this(text, "", errorSink) { }
		public BlesLexer(ICharSource text, string fileName, IMessageSink sink, int startPosition = 0)
			: base(text, fileName, startPosition) { ErrorSink = sink; }

		protected TokenType _type;     // type of the current token
		protected object? _value;      // value of the current token (type marker, if !_textValue.IsNull)
		protected UString _textValue;  // text of a literal (after unescaping)
		protected int _startPosition;  // start index of the current token
		protected bool _hasEscapes;    // whether the current string needs unescaping

		static readonly Symbol _c = (Symbol)"c";

		protected sealed override void AfterNewline() // sealed to avoid virtual call
		{
			base.AfterNewline();
		}

		// Gets the text of the current token that has been parsed so far
		protected UString Text() => CharSource.Slice(_startPosition, InputPosition - _startPosition);
		protected UString Text(int startPosition) => CharSource.Slice(startPosition, InputPosition - startPosition);

		// Gets the value of a quoted string that starts at _startPosition and ends at InputPosition
		protected UString GetUnescapedString(bool hasEscapes)
		{
			if (!hasEscapes)
				return CharSource.Slice(_startPosition + 1, InputPosition - _startPosition - 2).ToString();
			UString original = Text();
			return Les3Lexer.UnescapeQuotedString(ref original, Error,
				allowSlashEscape: true, allowLineContinuation: true);
		}

		// LESv3 supports hex and binary numbers and digit separators, as in 0x1F, 0b101 and
		// 1_000. BLES doesn't, and must not interpret them differently (e.g. as 0 with type
		// marker `_x1F`), so this reports an error if the type marker of a number looks like
		// the rest of one of those numbers. (LESv3 even treats `0bytes` as `0b` + `ytes`.)
		protected void CheckNumberSuffix(int suffixStart)
		{
			int s0 = CharSource[suffixStart], s1 = CharSource.TryGet(suffixStart + 1, '\0');
			bool isHexOrBinary = suffixStart - _startPosition == 1 && CharSource[_startPosition] == '0'
				&& ((s0 | 0x20) == 'x' || (s0 | 0x20) == 'b');
			if (isHexOrBinary || s0 == '_' && s1 >= '0' && s1 <= '9')
				Error(suffixStart - InputPosition, "BLES does not support hexadecimal or binary numbers, or '_' digit separators");
		}

		// Converts an identifier to a Symbol, or a Literal value if it is true, false or null
		protected object? ParseIdValue(UString idText)
		{
			if (_type == TT.Id) {
				if (idText == "true")  { _type = TT.Literal; return G.BoxedTrue; }
				if (idText == "false") { _type = TT.Literal; return G.BoxedFalse; }
				if (idText == "null")  { _type = TT.Literal; return null; }
			}
			return IdToSymbol(idText);
		}

		Dictionary<UString, Symbol> _idCache = new Dictionary<UString, Symbol>();
		protected Symbol IdToSymbol(UString text)
		{
			if (!_idCache.TryGetValue(text, out Symbol? sym))
				_idCache[text] = sym = (Symbol)text.ToString()!; // UString.ToString() never returns null here
			return sym;
		}

		Dictionary<Pair<UString, bool>, Symbol> _typeMarkers = new Dictionary<Pair<UString, bool>, Symbol>();
		protected Symbol GetTypeMarkerSymbol(UString typeMarker, bool isNumericLiteral)
		{
			var pair = Pair.Create(typeMarker, isNumericLiteral);
			if (!_typeMarkers.TryGetValue(pair, out Symbol? sym))
				_typeMarkers[pair] = sym = (Symbol)(isNumericLiteral ? "_" + (string)typeMarker : typeMarker)!;
			return sym;
		}

		Dictionary<UString, Pair<Symbol, TokenType>> _opCache = new Dictionary<UString, Pair<Symbol, TokenType>>();
		protected Symbol ParseOp()
		{
			UString opText = Text();
			if (!_opCache.TryGetValue(opText, out var nameAndType))
				_opCache[opText] = nameAndType = Les3Lexer.GetOperatorNameAndType(opText);
			_type = nameAndType.B;
			return nameAndType.A;
		}
	}
}
