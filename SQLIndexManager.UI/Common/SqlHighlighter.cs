using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace SQLIndexManager {

  public static class SqlHighlighter {

    private static readonly HashSet<string> Keywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
      "ABORT_AFTER_WAIT", "ADD", "ALL", "ALTER", "AND", "BLOCKERS", "CLUSTERED", "COLUMNSTORE", "COLUMNSTORE_ARCHIVE",
      "COMPRESS_ALL_ROW_GROUPS", "COMPRESSION_DELAY", "CONSTRAINT", "CREATE", "DATA_COMPRESSION", "DESC", "DISABLE",
      "DROP", "FILLFACTOR", "FULLSCAN", "GO", "IN", "INCLUDE", "INDEX", "IS", "KEY", "LOB_COMPACTION", "MAX_DURATION",
      "MAXDOP", "MINUTES", "NONCLUSTERED", "NONE", "NORECOMPUTE", "NOT", "NULL", "OFF", "ON", "ONLINE", "OR",
      "PAD_INDEX", "PAGE", "PARTITION", "PARTITIONS", "PERCENT", "PRIMARY", "REBUILD", "REORGANIZE", "RESAMPLE", "ROW",
      "SAMPLE", "SELF", "SORT_IN_TEMPDB", "STATISTICS", "STATISTICS_NORECOMPUTE", "TABLE", "TRUNCATE", "UNIQUE",
      "UPDATE", "USE", "WAIT_AT_LOW_PRIORITY", "WHERE", "WITH",
      // The queries that block
      "AS", "BEGIN", "BETWEEN", "BY", "CASE", "COMMIT", "DECLARE", "DELETE", "ELSE", "END", "EXEC", "EXISTS", "FROM", "GROUP",
      "INNER", "INSERT", "INTO", "JOIN", "LEFT", "LIKE", "MERGE", "ORDER", "OUTER", "ROLLBACK", "SELECT", "SET", "THEN", "TOP",
      "TRAN", "TRANSACTION", "VALUES", "WHEN"
    };

    private static readonly Color Text     = Color.Black;
    private static readonly Color Keyword  = Color.FromArgb(0, 0, 255);
    private static readonly Color Literal  = Color.FromArgb(163, 21, 21);
    private static readonly Color Comment  = Color.FromArgb(0, 128, 0);
    private static readonly Color Operator = Color.Gray;

    public static string ToMarkup(string sql, string error = null) {
      if (string.IsNullOrEmpty(sql))
        return null;

      StringBuilder sb = new StringBuilder("<font='Consolas' size=9>");
      Color? current = null;

      for (int i = 0; i < sql.Length;) {
        int start = i;
        char ch = sql[i];
        Color color;

        if (ch == '-' && i + 1 < sql.Length && sql[i + 1] == '-') {
          i = sql.IndexOf('\n', i);
          if (i < 0) i = sql.Length;
          color = Comment;
        }
        else if (ch == '[' || ch == '\'') {
          i = QuotedEnd(sql, i, ch == '[' ? ']' : '\'');
          color = ch == '[' ? Text : Literal;
        }
        else if (char.IsLetter(ch) || ch == '_') {
          while (i < sql.Length && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_')) i++;
          color = Keywords.Contains(sql.Substring(start, i - start)) ? Keyword : Text;
        }
        else {
          i++;
          color = "(),=;".IndexOf(ch) >= 0 ? Operator : Text;
        }

        if (current != color) {
          if (current != null) sb.Append("</color>");
          sb.Append($"<color={color.R},{color.G},{color.B}>");
          current = color;
        }
        Escape(sb, sql, start, i);
      }

      sb.Append("</color>");
      if (!string.IsNullOrEmpty(error)) {
        sb.Append("\n\n");
        Escape(sb, error, 0, error.Length);
      }
      return sb.Append("</font>").ToString();
    }

    private static int QuotedEnd(string sql, int i, char close) {
      for (i++; i < sql.Length; i++) {
        if (sql[i] != close) continue;
        if (i + 1 < sql.Length && sql[i + 1] == close) { i++; continue; }
        return i + 1;
      }
      return sql.Length;
    }

    private static void Escape(StringBuilder sb, string text, int start, int end) {
      for (int i = start; i < end; i++) {
        switch (text[i]) {
          case '<':  sb.Append("&lt;"); break;
          case '>':  sb.Append("&gt;"); break;
          case '&':  sb.Append("&&"); break;
          case '\r': break;
          default:   sb.Append(text[i]); break;
        }
      }
    }

  }

}
