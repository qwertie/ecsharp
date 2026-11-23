using System;
using System.Collections.Generic;
using System.Linq;
using Loyc.Collections;
using Loyc.Syntax.Lexing;

namespace Loyc.Syntax.Les
{
	using TT = TokenType;
	using S = CodeSymbols;

	/// <summary>Parser for BLES (Basic LES), a superset of JSON and a near-subset of LESv3.
	/// The grammar is in BlesParserGrammar.les.</summary>
	/// <remarks>This class expects tokens from <see cref="BlesLexer"/> with whitespace
	/// filtered out. Normally you would call <see cref="BlesLanguageService"/> instead.</remarks>
	public partial class BlesParser : BaseParserForList<Token, int>
	{
		protected LNodeFactory F = null!; // set by Reset(), which is called from the base constructor
		protected ILiteralParser _literalParser;
		protected Les3PrecedenceMap _precMap = Les3PrecedenceMap.Default;
		Dictionary<Symbol, LNode>? _sharedTrees; // trees defined with @.treeDef

		public BlesParser(IList<Token> list, ISourceFile file, IMessageSink sink, IParsingOptions? options = null, int startIndex = 0)
			: base(list, prev => new Token((int)TT.EOF, prev.EndIndex, 0, default(NodeStyle), null), (int)TT.EOF, file, startIndex)
		{
			_literalParser = options?.LiteralParser ?? StandardLiteralHandlers.Value;
			ErrorSink = sink;
		}

		public new IMessageSink ErrorSink
		{
			get { return base.ErrorSink; }
			set { base.ErrorSink = value; F.ErrorSink = base.ErrorSink; }
		}

		protected override void Reset(IList<Token> list, Func<Token, Token> getEofToken, int eof, ISourceFile file, int startIndex = 0)
		{
			CheckParam.IsNotNull("file", file);
			base.Reset(list, getEofToken, eof, file, startIndex);
			F = new LNodeFactory(file);
		}

		/// <summary>Top-level rule: parses a list of expressions followed by EOF.</summary>
		public LNodeList Start()
		{
			var separator = default(TT);
			var list = ExprList(ref separator);
			Match((int)TT.EOF);
			_sharedTrees = null;
			return list;
		}

		// Method required by base class for error messages
		protected override string ToString(int type)
		{
			switch ((TT)type) {
				case TT.LParen: return "'('";
				case TT.RParen: return "')'";
				case TT.LBrack: return "'['";
				case TT.RBrack: return "']'";
				case TT.LBrace: return "'{'";
				case TT.RBrace: return "'}'";
				case TT.Comma:  return "','";
				case TT.Semicolon: return "';'";
			}
			return ((TT)type).ToString().Localized();
		}

		protected override void MatchError(bool inverted, IEnumerable<int> expected_)
		{
			base.MatchError(inverted, expected_);

			// If a closer or EOF was expected, skip forward to it (or to a closing brace)
			TT expected = (TT)expected_.FirstOrDefault();
			if (expected == TT.EOF || Token.IsCloser((TokenKind)expected)) {
				while ((TT)LA0 != TT.EOF && (TT)LA0 != expected && (TT)LA0 != TT.RBrace) {
					if (Token.IsOpener((TokenKind)LA0)) {
						int depth = 1;
						do {
							Skip();
							if (Token.IsCloser((TokenKind)LA0))
								depth--;
							else if (Token.IsOpener((TokenKind)LA0))
								depth++;
						} while (depth > 0 && (TT)LA0 != TT.EOF);
					}
					Skip();
				}
				if ((TT)LA0 == expected)
					Skip();
			}
		}

		// This is virtual so that a syntax highlighter can easily override and colorize it
		protected virtual LNode MarkCall(LNode n)
		{
			return n.SetBaseStyle(NodeStyle.PrefixNotation);
		}

		protected LNode MissingExpr(Token tok, string? error = null)
		{
			LNode missing = F.Id(S.Missing, tok.StartIndex, tok.EndIndex);
			if (error != null)
				ErrorSink.Write(Severity.Error, missing.Range, error);
			return missing;
		}

		bool IsConjoinedToken(int li) => LT(li - 1).EndIndex == LT(li).StartIndex;

		static bool IsListEnd(TT type) =>
			type == TT.Comma || type == TT.Semicolon || type == TT.EOF ||
			type == TT.RParen || type == TT.RBrack || type == TT.RBrace;

		// In LESv3, an attribute is an expression without spaces, so a call, indexer or operator
		// directly after `@attr` would be part of the attribute (see Les3Parser.Expr).
		static bool ContinuesAttributeInLes3(TT type) =>
			type == TT.LParen || type == TT.LBrack || type == TT.NormalOp || type == TT.Assignment ||
			type == TT.Dot || type == TT.Colon || type == TT.PreOrSufOp || type == TT.Not || type == TT.BQId;

		void CheckSeparator(ref TT separator, Token sep)
		{
			if (separator == default(TT))
				separator = sep.Type();
			else if (separator != sep.Type())
				Error(-1, "Unexpected separator: {0} should be {1}", ToString(sep.TypeInt), ToString((int)separator));
		}

		// Called when a separator is not followed by an expression
		void CheckForMissingItem(Token sep)
		{
			var la0 = (TT)LA0;
			if (la0 == TT.Comma || la0 == TT.Semicolon || !IsListEnd(la0))
				Error(0, "Expected an expression");
			else if (sep.Type() == TT.Comma)
				Error(-1, "A trailing comma is not allowed");
		}

		static readonly HashSet<Symbol> InfixOperators = new HashSet<Symbol> { S.Dot, S.ColonColon, S.Colon, S.QuestionMark };

		void CheckInfixOperator(Token op)
		{
			if (!InfixOperators.Contains((Symbol)op.Value!)) // operator tokens always have a Symbol value
				ErrorSink.Write(Severity.Error, F.Id(op), "BLES does not support the infix operator `{0}`", op.Value);
		}

		// An operator by itself, as in `[+]`, is an identifier
		LNode BareOperator(Token op)
		{
			// In LESv3, `[. a b]` is a list in "compact mode"
			if (op.Value == S.Dot)
				ErrorSink.Write(Severity.Error, F.Id(op), "'.' cannot be used by itself in BLES; use `'.` instead");
			return F.Id((Symbol)op.Value!, op);
		}

		Precedence InfixPrecedenceOf(Token t)
		{
			return _precMap.Find(OperatorShape.Infix, t.Value!); // operator tokens always have a Symbol value
		}

		Precedence PrefixPrecedenceOf(Token t)
		{
			var prec = _precMap.Find(OperatorShape.Prefix, t.Value!); // operator tokens always have a Symbol value
			if (prec == LesPrecedence.Illegal)
				ErrorSink.Write(Severity.Error, F.Id(t), "Operator `{0}` cannot be used as a prefix operator", t.Value);
			return prec;
		}

		void AddSharedTree(Token treeDef, LNode tree)
		{
			var id = (Symbol)treeDef.Value!; // BlesLexer always provides a Symbol
			_sharedTrees ??= new Dictionary<Symbol, LNode>();
			if (_sharedTrees.TryGetValue(id, out LNode? prev))
				ErrorSink.Error(treeDef.Range(SourceFile), "'@.{0}' was already defined at {1}", id, prev.Range.Start);
			else
				_sharedTrees[id] = tree;
		}

		LNode GetSharedTree(Token backRef)
		{
			var id = (Symbol)backRef.Value!; // BlesLexer always provides a Symbol
			if (_sharedTrees != null && _sharedTrees.TryGetValue(id, out LNode? tree))
				return tree;
			return MissingExpr(backRef, "There is no previous definition for '@.{0}'".Localized(id));
		}
	}
}
