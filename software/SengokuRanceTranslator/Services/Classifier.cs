using System.Text.RegularExpressions;

namespace SengokuRanceTranslator;

/// <summary>
/// Conservative string classification: decides whether it is translatable text
/// or something to exclude (code/diagnostics).
/// Rules are only a starting point: the flag remains editable by hand.
/// Automatic classification only produces <c>todo</c> or <c>skip</c>;
/// <c>translated</c> is reserved for strings translated by hand but
/// not yet approved.
/// </summary>
public static class Classifier
{
    private static readonly Regex Alnum = new(@"\p{L}|\p{N}", RegexOptions.Compiled);
    private static readonly Regex Japanese = new(@"[\u3040-\u30ff\u4e00-\u9fff]", RegexOptions.Compiled);

    // Paths/files and code constructs.
    private static readonly Regex PathCode = new(
        @"\\[A-Za-z0-9_\\]+$|\.jaf|\.ald|\.log|\.ogg|\.ain|\.exe|\.asd|\.csv|::|->",
        RegexOptions.Compiled);

    // Assertions/calls: "nIndex < 0", "m_sp!=0", "Foo()", "a && b", "!m_x".
    private static readonly Regex CodeLike = new(
        @"^[A-Za-z_][A-Za-z0-9_]*\s*(==|!=|<=|>=|<|>|=)|^![A-Za-z_]|&&|\|\||^[A-Za-z_][A-Za-z0-9_]*\(|\(\)",
        RegexOptions.Compiled);

    private static readonly Regex Diagnostic = new(
        @"Error|error|Failed|failed|Fail|失敗|成功|Assert|assert|デバッグ|フラグ|未対応|エラー",
        RegexOptions.Compiled);

    // Internal event/debug names in the m pool.
    private static readonly Regex InternalName = new(@"／|フラグ|デバッグ|基礎値", RegexOptions.Compiled);

    private static readonly Regex Identifier = new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

    /// <returns>
    /// (translatable, status) where status is <c>todo</c> or <c>skip</c>.
    /// A skipped string is always non-translatable, so <c>skip</c> and
    /// <c>translatable = false</c> describe the same set.
    /// </returns>
    public static (bool Translatable, string Status) Classify(char type, string value)
    {
        if (value.Length == 0) return (false, "skip");
        if (!Alnum.IsMatch(value)) return (false, "skip");
        if (PathCode.IsMatch(value)) return (false, "skip");
        if (Diagnostic.IsMatch(value)) return (false, "skip");

        if (type == 's')
        {
            if (Japanese.IsMatch(value)) return (false, "skip");   // internal names/debug
            if (Identifier.IsMatch(value)) return (false, "skip");
            if (CodeLike.IsMatch(value)) return (false, "skip");
            if (!value.Contains(' ')) return (false, "skip");       // token without spaces
            return (true, "todo");
        }

        // type == 'm'
        if (InternalName.IsMatch(value)) return (false, "skip");
        if (Japanese.IsMatch(value)) return (false, "skip"); // untranslated in English dump: internal
        return (true, "todo");
    }
}