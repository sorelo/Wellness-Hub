using System.Net;
using System.Text;

namespace WellnessHub.Services.Reports;

/// <summary>
/// BUILDER PATTERN (ca MyStringBuilder din laboratorul DesignPatterns): raportul este construit
/// pas cu pas printr-o interfata fluenta, iar la final se obtin doua reprezentari - HTML (email / pagina)
/// si text simplu (pentru clientii de email fara HTML).
/// </summary>
public class ReportBuilder
{
    private abstract record Block;
    private record TitleBlock(string Text, string? Subtitle) : Block;
    private record HeadingBlock(string Text) : Block;
    private record ParagraphBlock(string Text) : Block;
    private record AlertBlock(string Text, string Color) : Block;
    private record MetricsBlock(IReadOnlyList<(string Label, string Value, string? Hint)> Items) : Block;
    private record TableBlock(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows) : Block;
    private record ProgressBlock(string Label, double Value, double Max, string Unit) : Block;

    private readonly List<Block> _blocks = [];
    private string _accent = "#10b981";

    public ReportBuilder WithAccent(string color) { _accent = color; return this; }
    public ReportBuilder Title(string text, string? subtitle = null) { _blocks.Add(new TitleBlock(text, subtitle)); return this; }
    public ReportBuilder Heading(string text) { _blocks.Add(new HeadingBlock(text)); return this; }
    public ReportBuilder Paragraph(string text) { _blocks.Add(new ParagraphBlock(text)); return this; }
    public ReportBuilder Alert(string text, bool warning = false) { _blocks.Add(new AlertBlock(text, warning ? "#f59e0b" : _accent)); return this; }
    public ReportBuilder Metrics(params (string Label, string Value, string? Hint)[] items) { _blocks.Add(new MetricsBlock(items)); return this; }
    public ReportBuilder Progress(string label, double value, double max, string unit) { _blocks.Add(new ProgressBlock(label, value, max, unit)); return this; }

    public ReportBuilder Table(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        _blocks.Add(new TableBlock(headers, rows.ToList()));
        return this;
    }

    public ReportBuilder When(bool condition, Func<ReportBuilder, ReportBuilder> action) => condition ? action(this) : this;

    public string BuildHtml()
    {
        static string E(string s) => WebUtility.HtmlEncode(s);
        var sb = new StringBuilder();
        sb.Append("<div class=\"wh-report\" style=\"font-family:'Segoe UI',Arial,sans-serif;max-width:680px;margin:0 auto;color:#1f2937\">");
        foreach (var block in _blocks)
        {
            switch (block)
            {
                case TitleBlock t:
                    sb.Append($"<div style=\"background:linear-gradient(135deg,{_accent},#0ea5e9);color:#fff;padding:24px;border-radius:16px;margin-bottom:16px\">")
                      .Append($"<h1 style=\"margin:0;font-size:24px\">{E(t.Text)}</h1>");
                    if (t.Subtitle is not null) sb.Append($"<p style=\"margin:6px 0 0;opacity:.9\">{E(t.Subtitle)}</p>");
                    sb.Append("</div>");
                    break;
                case HeadingBlock h:
                    sb.Append($"<h3 style=\"margin:20px 0 8px;color:{_accent}\">{E(h.Text)}</h3>");
                    break;
                case ParagraphBlock p:
                    sb.Append($"<p style=\"line-height:1.6\">{E(p.Text)}</p>");
                    break;
                case AlertBlock a:
                    sb.Append($"<div class=\"wh-report-alert\" style=\"border-left:4px solid {a.Color};background:#f9fafb;padding:12px 16px;border-radius:8px;margin:8px 0\">{E(a.Text)}</div>");
                    break;
                case MetricsBlock m:
                    sb.Append("<table style=\"width:100%;border-collapse:separate;border-spacing:8px\"><tr>");
                    foreach (var (label, value, hint) in m.Items)
                    {
                        sb.Append("<td class=\"wh-report-card\" style=\"background:#f3f4f6;border-radius:12px;padding:12px;text-align:center;vertical-align:top\">")
                          .Append($"<div class=\"wh-report-muted\" style=\"font-size:12px;color:#6b7280;text-transform:uppercase\">{E(label)}</div>")
                          .Append($"<div class=\"wh-report-value\" style=\"font-size:22px;font-weight:700;color:#111827\">{E(value)}</div>");
                        if (hint is not null) sb.Append($"<div class=\"wh-report-muted\" style=\"font-size:12px;color:#6b7280\">{E(hint)}</div>");
                        sb.Append("</td>");
                    }
                    sb.Append("</tr></table>");
                    break;
                case ProgressBlock pr:
                    var pct = pr.Max <= 0 ? 0 : Math.Min(100, pr.Value * 100 / pr.Max);
                    var color = pr.Value > pr.Max * 1.05 ? "#ef4444" : _accent;
                    sb.Append($"<div style=\"margin:8px 0\"><div style=\"display:flex;justify-content:space-between;font-size:14px\"><span>{E(pr.Label)}</span><span><b>{pr.Value:0}</b> / {pr.Max:0} {E(pr.Unit)}</span></div>")
                      .Append($"<div class=\"wh-report-track\" style=\"background:#e5e7eb;border-radius:99px;height:10px;overflow:hidden\"><div style=\"width:{pct:0}%;background:{color};height:10px\"></div></div></div>");
                    break;
                case TableBlock tb:
                    sb.Append("<table class=\"wh-report-table\" style=\"width:100%;border-collapse:collapse;font-size:14px;margin:8px 0\"><thead><tr>");
                    foreach (var header in tb.Headers)
                        sb.Append($"<th style=\"text-align:left;padding:8px;border-bottom:2px solid {_accent}\">{E(header)}</th>");
                    sb.Append("</tr></thead><tbody>");
                    foreach (var row in tb.Rows)
                    {
                        sb.Append("<tr>");
                        foreach (var cell in row) sb.Append($"<td style=\"padding:8px;border-bottom:1px solid #e5e7eb\">{E(cell)}</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</tbody></table>");
                    break;
            }
        }
        sb.Append("<p style=\"color:#9ca3af;font-size:12px;margin-top:24px;text-align:center\">Generat automat de Wellness Hub</p></div>");
        return sb.ToString();
    }

    public string BuildText()
    {
        var sb = new StringBuilder();
        foreach (var block in _blocks)
        {
            switch (block)
            {
                case TitleBlock t:
                    sb.AppendLine(t.Text.ToUpperInvariant());
                    if (t.Subtitle is not null) sb.AppendLine(t.Subtitle);
                    sb.AppendLine(new string('=', 50));
                    break;
                case HeadingBlock h:
                    sb.AppendLine().AppendLine(h.Text).AppendLine(new string('-', h.Text.Length));
                    break;
                case ParagraphBlock p: sb.AppendLine(p.Text); break;
                case AlertBlock a: sb.AppendLine($"> {a.Text}"); break;
                case MetricsBlock m:
                    foreach (var (label, value, hint) in m.Items)
                        sb.AppendLine($"  {label}: {value}{(hint is null ? "" : $" ({hint})")}");
                    break;
                case ProgressBlock pr: sb.AppendLine($"  {pr.Label}: {pr.Value:0} / {pr.Max:0} {pr.Unit}"); break;
                case TableBlock tb:
                    sb.AppendLine("  " + string.Join(" | ", tb.Headers));
                    foreach (var row in tb.Rows) sb.AppendLine("  " + string.Join(" | ", row));
                    break;
            }
        }
        return sb.ToString();
    }
}
