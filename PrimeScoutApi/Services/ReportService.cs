// File location in the project: Services/ReportService.cs

using ClosedXML.Excel;
using PrimeScoutApi.Models.Dtos.ReportDtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PrimeScoutApi.Services
{
    // Pure rendering — takes already-built report data and turns it into
    // bytes. All the DB querying and filter logic lives in the controller;
    // this class doesn't know about EF Core at all.
    public class ReportService
    {
        public byte[] GenerateScoutPdf(ScoutReportDataDto data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("PrimeScout Scout Report").FontSize(20).Bold();

                        var scoutLine = string.IsNullOrWhiteSpace(data.Organization)
                            ? $"Scout: {data.ScoutName}"
                            : $"Scout: {data.ScoutName} ({data.Organization})";

                        col.Item().Text(scoutLine).FontSize(11);
                        col.Item().Text($"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().Text($"Filters: {data.FilterSummary}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        if (data.Athletes.Count == 0)
                        {
                            col.Item().Text("No athletes match the selected filters.").Italic();
                            return;
                        }

                        foreach (var athlete in data.Athletes)
                        {
                            col.Item().PaddingTop(12).Column(a =>
                            {
                                a.Item().Text($"{athlete.Name}  —  {athlete.Sport ?? "—"} / {athlete.Position ?? "—"}")
                                    .FontSize(13).Bold();

                                a.Item().Text(
                                    $"Region: {athlete.Region ?? "—"}   |   Tag: {athlete.Tag ?? "—"}   |   " +
                                    (athlete.Verified ? "Verified" : "Unverified"))
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);

                                a.Item().PaddingTop(4).Row(row =>
                                {
                                    row.RelativeItem().Text($"Matches: {athlete.MatchesPlayed}").Bold();
                                    row.RelativeItem().Text($"Goals: {athlete.TotalGoals}").Bold();
                                    row.RelativeItem().Text($"Assists: {athlete.TotalAssists}").Bold();
                                    row.RelativeItem().Text(
                                        $"Avg Rating: {(athlete.AverageRating.HasValue ? athlete.AverageRating.Value.ToString("0.0") : "—")}")
                                        .Bold();
                                });

                                if (athlete.MatchHistory.Count > 0)
                                {
                                    a.Item().PaddingTop(6).Table(table =>
                                    {
                                        table.ColumnsDefinition(c =>
                                        {
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(2);
                                            c.RelativeColumn(1);
                                            c.RelativeColumn(1);
                                            c.RelativeColumn(1);
                                            c.RelativeColumn(1);
                                        });

                                        table.Header(header =>
                                        {
                                            string[] headers = { "Date", "Opponent", "Type", "Goals", "Assists", "Mins", "Rating" };
                                            foreach (var h in headers)
                                                header.Cell().Element(HeaderCell).Text(h).Bold();
                                        });

                                        foreach (var m in athlete.MatchHistory)
                                        {
                                            table.Cell().Element(BodyCell).Text(m.MatchDate?.ToString("dd MMM yyyy") ?? "—");
                                            table.Cell().Element(BodyCell).Text(m.OpponentTeam ?? "—");
                                            table.Cell().Element(BodyCell).Text(m.MatchType ?? "—");
                                            table.Cell().Element(BodyCell).Text(m.Goals?.ToString() ?? "0");
                                            table.Cell().Element(BodyCell).Text(m.Assists?.ToString() ?? "0");
                                            table.Cell().Element(BodyCell).Text(m.MinutesPlayed?.ToString() ?? "—");
                                            table.Cell().Element(BodyCell).Text(m.MatchRating?.ToString("0.0") ?? "—");
                                        }

                                        static IContainer HeaderCell(IContainer c) =>
                                            c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                        static IContainer BodyCell(IContainer c) =>
                                            c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                                    });
                                }
                                else
                                {
                                    a.Item().PaddingTop(4).Text("No matches in the selected date range.")
                                        .Italic().FontSize(9);
                                }
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("PrimeScout — Confidential Scouting Report — Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateScoutExcel(ScoutReportDataDto data)
        {
            using var workbook = new XLWorkbook();

            // ---- Summary sheet: one row per athlete ----
            var summarySheet = workbook.Worksheets.Add("Summary");
            summarySheet.Cell(1, 1).Value = "PrimeScout Scout Report";
            summarySheet.Cell(1, 1).Style.Font.SetBold().Font.FontSize = 16;

            var scoutLine = string.IsNullOrWhiteSpace(data.Organization)
                ? $"Scout: {data.ScoutName}"
                : $"Scout: {data.ScoutName} ({data.Organization})";

            summarySheet.Cell(2, 1).Value = scoutLine;
            summarySheet.Cell(3, 1).Value = $"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}";
            summarySheet.Cell(4, 1).Value = $"Filters: {data.FilterSummary}";

            string[] summaryHeaders =
                { "Athlete", "Sport", "Position", "Region", "Tag", "Verified", "Matches", "Goals", "Assists", "Avg Rating" };

            const int headerRow = 6;
            for (int i = 0; i < summaryHeaders.Length; i++)
            {
                var cell = summarySheet.Cell(headerRow, i + 1);
                cell.Value = summaryHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int row = headerRow + 1;
            foreach (var athlete in data.Athletes)
            {
                summarySheet.Cell(row, 1).Value = athlete.Name;
                summarySheet.Cell(row, 2).Value = athlete.Sport;
                summarySheet.Cell(row, 3).Value = athlete.Position;
                summarySheet.Cell(row, 4).Value = athlete.Region;
                summarySheet.Cell(row, 5).Value = athlete.Tag;
                summarySheet.Cell(row, 6).Value = athlete.Verified ? "Yes" : "No";
                summarySheet.Cell(row, 7).Value = athlete.MatchesPlayed;
                summarySheet.Cell(row, 8).Value = athlete.TotalGoals;
                summarySheet.Cell(row, 9).Value = athlete.TotalAssists;
                if (athlete.AverageRating.HasValue)
                    summarySheet.Cell(row, 10).Value = Math.Round(athlete.AverageRating.Value, 1);
                row++;
            }
            summarySheet.Columns().AdjustToContents();

            // ---- One sheet per athlete: full match-by-match history ----
            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var athlete in data.Athletes)
            {
                var safeName = SanitizeSheetName(athlete.Name ?? $"Athlete {athlete.AthleteId}", usedNames);
                var sheet = workbook.Worksheets.Add(safeName);

                sheet.Cell(1, 1).Value = athlete.Name;
                sheet.Cell(1, 1).Style.Font.SetBold().Font.FontSize = 14;
                sheet.Cell(2, 1).Value = $"{athlete.Sport ?? "—"} / {athlete.Position ?? "—"}  —  {athlete.Region ?? "—"}";

                string[] headers = { "Match Date", "Opponent", "Match Type", "Goals", "Assists", "Minutes Played", "Rating", "Cards" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = sheet.Cell(4, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                    cell.Style.Font.FontColor = XLColor.White;
                }

                int r = 5;
                foreach (var m in athlete.MatchHistory)
                {
                    if (m.MatchDate.HasValue)
                        sheet.Cell(r, 1).Value = m.MatchDate.Value.ToDateTime(TimeOnly.MinValue);
                    sheet.Cell(r, 2).Value = m.OpponentTeam;
                    sheet.Cell(r, 3).Value = m.MatchType;
                    sheet.Cell(r, 4).Value = m.Goals ?? 0;
                    sheet.Cell(r, 5).Value = m.Assists ?? 0;
                    sheet.Cell(r, 6).Value = m.MinutesPlayed;
                    if (m.MatchRating.HasValue)
                        sheet.Cell(r, 7).Value = (double)m.MatchRating.Value;
                    sheet.Cell(r, 8).Value = m.Cards ?? 0;
                    r++;
                }

                sheet.Columns().AdjustToContents();
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // Excel sheet names: max 31 chars, no \ / ? * [ ] : , must be unique.
        private static string SanitizeSheetName(string name, HashSet<string> usedNames)
        {
            char[] invalid = { '\\', '/', '?', '*', '[', ']', ':' };
            var clean = new string(name.Where(c => !invalid.Contains(c)).ToArray());
            if (clean.Length > 28) clean = clean.Substring(0, 28);
            if (string.IsNullOrWhiteSpace(clean)) clean = "Athlete";

            var candidate = clean;
            int suffix = 2;
            while (!usedNames.Add(candidate))
            {
                candidate = $"{clean}_{suffix}";
                suffix++;
            }
            return candidate;
        }

        // ============================================================
        // Coach report — team match history + per-player performance
        // ============================================================

        public byte[] GenerateCoachPdf(CoachReportDataDto data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("PrimeScout Coach Report").FontSize(20).Bold();

                        var coachLine = string.IsNullOrWhiteSpace(data.Affiliation)
                            ? $"Coach: {data.CoachName}"
                            : $"Coach: {data.CoachName} ({data.Affiliation})";

                        col.Item().Text(coachLine).FontSize(11);
                        if (!string.IsNullOrWhiteSpace(data.TeamName))
                            col.Item().Text($"Team: {data.TeamName}").FontSize(11);

                        col.Item().Text($"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().Text($"Filters: {data.FilterSummary}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // ---- Team performance summary ----
                        col.Item().Text("Team Performance").FontSize(14).Bold();
                        col.Item().PaddingTop(4).Row(row =>
                        {
                            row.RelativeItem().Text($"Played: {data.MatchesPlayed}").Bold();
                            row.RelativeItem().Text($"W: {data.Wins}").Bold();
                            row.RelativeItem().Text($"D: {data.Draws}").Bold();
                            row.RelativeItem().Text($"L: {data.Losses}").Bold();
                            row.RelativeItem().Text($"GF: {data.GoalsScored}").Bold();
                            row.RelativeItem().Text($"GA: {data.GoalsConceded}").Bold();
                        });

                        if (data.RecentForm.Count > 0)
                        {
                            col.Item().PaddingTop(6).Row(row =>
                            {
                                row.AutoItem().Text("Recent Form: ").FontSize(10).Bold();
                                foreach (var result in data.RecentForm)
                                {
                                    var color = result switch
                                    {
                                        "W" => Colors.Green.Darken1,
                                        "L" => Colors.Red.Darken1,
                                        _ => Colors.Grey.Darken1
                                    };
                                    row.AutoItem().PaddingRight(4).Text(result).FontSize(11).Bold().FontColor(color);
                                }
                            });
                        }

                        // ---- Results by match type ----
                        if (data.MatchTypeBreakdown.Count > 0)
                        {
                            col.Item().PaddingTop(16).Text("Results by Match Type").FontSize(14).Bold();
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Type", "Played", "W", "D", "L", "GF", "GA" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var b in data.MatchTypeBreakdown)
                                {
                                    table.Cell().Element(BodyCell).Text(b.MatchType);
                                    table.Cell().Element(BodyCell).Text(b.Played.ToString());
                                    table.Cell().Element(BodyCell).Text(b.Wins.ToString());
                                    table.Cell().Element(BodyCell).Text(b.Draws.ToString());
                                    table.Cell().Element(BodyCell).Text(b.Losses.ToString());
                                    table.Cell().Element(BodyCell).Text(b.GoalsFor.ToString());
                                    table.Cell().Element(BodyCell).Text(b.GoalsAgainst.ToString());
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }

                        // ---- Match history table ----
                        col.Item().PaddingTop(16).Text("Match History").FontSize(14).Bold();

                        if (data.MatchHistory.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Date", "Opponent", "Type", "For", "Against", "Result", "Location" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var m in data.MatchHistory)
                                {
                                    table.Cell().Element(BodyCell).Text(m.MatchDate?.ToString("dd MMM yyyy") ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.OpponentTeam ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.MatchType ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.YourScore?.ToString() ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.OpponentScore?.ToString() ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.Result ?? "Pending");
                                    table.Cell().Element(BodyCell).Text(m.MatchLocation ?? "—");
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No matches in the selected filters.").Italic().FontSize(9);
                        }

                        // ---- Pending results — matches created but not yet recorded ----
                        if (data.PendingResults.Count > 0)
                        {
                            col.Item().PaddingTop(16).Text("Pending Results").FontSize(14).Bold();
                            col.Item().Text("Matches you've created that still need a result recorded.")
                                .FontSize(9).Italic().FontColor(Colors.Grey.Darken1);

                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Date", "Opponent", "Type", "Location" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var m in data.PendingResults)
                                {
                                    table.Cell().Element(BodyCell).Text(m.MatchDate?.ToString("dd MMM yyyy") ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.OpponentTeam ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.MatchType ?? "—");
                                    table.Cell().Element(BodyCell).Text(m.MatchLocation ?? "—");
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }

                        // ---- Player performance table ----
                        col.Item().PaddingTop(20).Text("Player Performance").FontSize(14).Bold();

                        if (data.Players.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(3);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Player", "Position", "Matches", "Goals", "Assists", "Cards", "Rating" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var p in data.Players.OrderByDescending(p => p.AverageRating))
                                {
                                    table.Cell().Element(BodyCell).Text(p.Name ?? "—");
                                    table.Cell().Element(BodyCell).Text(p.Position ?? "—");
                                    table.Cell().Element(BodyCell).Text(p.MatchesPlayed.ToString());
                                    table.Cell().Element(BodyCell).Text(p.TotalGoals.ToString());
                                    table.Cell().Element(BodyCell).Text(p.TotalAssists.ToString());
                                    table.Cell().Element(BodyCell).Text(p.TotalCards.ToString());
                                    table.Cell().Element(BodyCell).Text(p.AverageRating?.ToString("0.0") ?? "—");
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No player statistics recorded for this team yet.").Italic().FontSize(9);
                        }

                        // ---- Did not feature — squad-rotation visibility ----
                        if (data.DidNotFeature.Count > 0)
                        {
                            col.Item().PaddingTop(16).Text("Did Not Feature").FontSize(14).Bold();
                            col.Item().Text("Roster players with no recorded, verified involvement in the matches above.")
                                .FontSize(9).Italic().FontColor(Colors.Grey.Darken1);

                            col.Item().PaddingTop(6).Text(
                                string.Join("   •   ", data.DidNotFeature.Select(d => $"{d.Name} ({d.Position ?? "—"})")))
                                .FontSize(10);
                        }

                        // ---- Admin snapshot: pending verifications + squad depth ----
                        col.Item().PaddingTop(20).Text("Admin Snapshot").FontSize(14).Bold();

                        col.Item().PaddingTop(4).Text(
                            data.PendingStatVerifications > 0
                                ? $"{data.PendingStatVerifications} player-submitted stat entr" +
                                  (data.PendingStatVerifications == 1 ? "y is" : "ies are") +
                                  " still awaiting your verification."
                                : "No pending stat verifications — you're all caught up.")
                            .FontSize(10);

                        if (data.SquadDepth.Count > 0)
                        {
                            col.Item().PaddingTop(10).Text("Squad Depth by Position").FontSize(11).Bold();
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(3);
                                    c.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Position", "Players" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var d in data.SquadDepth)
                                {
                                    table.Cell().Element(BodyCell).Text(d.Position);
                                    table.Cell().Element(BodyCell).Text(d.Count.ToString());
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("PrimeScout — Coach Report — Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateCoachExcel(CoachReportDataDto data)
        {
            using var workbook = new XLWorkbook();

            // ---- Summary sheet ----
            var summarySheet = workbook.Worksheets.Add("Summary");
            summarySheet.Cell(1, 1).Value = "PrimeScout Coach Report";
            summarySheet.Cell(1, 1).Style.Font.SetBold().Font.FontSize = 16;

            var coachLine = string.IsNullOrWhiteSpace(data.Affiliation)
                ? $"Coach: {data.CoachName}"
                : $"Coach: {data.CoachName} ({data.Affiliation})";

            summarySheet.Cell(2, 1).Value = coachLine;
            summarySheet.Cell(3, 1).Value = string.IsNullOrWhiteSpace(data.TeamName) ? "" : $"Team: {data.TeamName}";
            summarySheet.Cell(4, 1).Value = $"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}";
            summarySheet.Cell(5, 1).Value = $"Filters: {data.FilterSummary}";

            summarySheet.Cell(7, 1).Value = "Played";
            summarySheet.Cell(7, 2).Value = "Wins";
            summarySheet.Cell(7, 3).Value = "Draws";
            summarySheet.Cell(7, 4).Value = "Losses";
            summarySheet.Cell(7, 5).Value = "Goals For";
            summarySheet.Cell(7, 6).Value = "Goals Against";
            for (int i = 1; i <= 6; i++)
            {
                summarySheet.Cell(7, i).Style.Font.Bold = true;
                summarySheet.Cell(7, i).Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                summarySheet.Cell(7, i).Style.Font.FontColor = XLColor.White;
            }
            summarySheet.Cell(8, 1).Value = data.MatchesPlayed;
            summarySheet.Cell(8, 2).Value = data.Wins;
            summarySheet.Cell(8, 3).Value = data.Draws;
            summarySheet.Cell(8, 4).Value = data.Losses;
            summarySheet.Cell(8, 5).Value = data.GoalsScored;
            summarySheet.Cell(8, 6).Value = data.GoalsConceded;

            if (data.RecentForm.Count > 0)
                summarySheet.Cell(10, 1).Value = $"Recent Form (most recent first): {string.Join(" - ", data.RecentForm)}";

            summarySheet.Cell(11, 1).Value = data.PendingStatVerifications > 0
                ? $"{data.PendingStatVerifications} player-submitted stat entries still awaiting verification."
                : "No pending stat verifications.";

            // ---- Results by match type (appended to the Summary sheet) ----
            if (data.MatchTypeBreakdown.Count > 0)
            {
                string[] typeHeaders = { "Type", "Played", "W", "D", "L", "GF", "GA" };
                const int typeHeaderRow = 13;
                for (int i = 0; i < typeHeaders.Length; i++)
                {
                    var cell = summarySheet.Cell(typeHeaderRow, i + 1);
                    cell.Value = typeHeaders[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                    cell.Style.Font.FontColor = XLColor.White;
                }

                int tRow = typeHeaderRow + 1;
                foreach (var b in data.MatchTypeBreakdown)
                {
                    summarySheet.Cell(tRow, 1).Value = b.MatchType;
                    summarySheet.Cell(tRow, 2).Value = b.Played;
                    summarySheet.Cell(tRow, 3).Value = b.Wins;
                    summarySheet.Cell(tRow, 4).Value = b.Draws;
                    summarySheet.Cell(tRow, 5).Value = b.Losses;
                    summarySheet.Cell(tRow, 6).Value = b.GoalsFor;
                    summarySheet.Cell(tRow, 7).Value = b.GoalsAgainst;
                    tRow++;
                }
            }

            summarySheet.Columns().AdjustToContents();

            // ---- Match history sheet ----
            var matchSheet = workbook.Worksheets.Add("Match History");
            string[] matchHeaders = { "Date", "Opponent", "Type", "Location", "For", "Against", "Result", "Notes" };
            for (int i = 0; i < matchHeaders.Length; i++)
            {
                var cell = matchSheet.Cell(1, i + 1);
                cell.Value = matchHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int mRow = 2;
            foreach (var m in data.MatchHistory)
            {
                if (m.MatchDate.HasValue)
                    matchSheet.Cell(mRow, 1).Value = m.MatchDate.Value.ToDateTime(TimeOnly.MinValue);
                matchSheet.Cell(mRow, 2).Value = m.OpponentTeam;
                matchSheet.Cell(mRow, 3).Value = m.MatchType;
                matchSheet.Cell(mRow, 4).Value = m.MatchLocation;
                matchSheet.Cell(mRow, 5).Value = m.YourScore;
                matchSheet.Cell(mRow, 6).Value = m.OpponentScore;
                matchSheet.Cell(mRow, 7).Value = m.Result ?? "Pending";
                matchSheet.Cell(mRow, 8).Value = m.MatchNotes;
                mRow++;
            }
            matchSheet.Columns().AdjustToContents();

            // ---- Player performance sheet ----
            var playerSheet = workbook.Worksheets.Add("Player Performance");
            string[] playerHeaders = { "Player", "Position", "Verified", "Matches", "Goals", "Assists", "Cards", "Avg Rating" };
            for (int i = 0; i < playerHeaders.Length; i++)
            {
                var cell = playerSheet.Cell(1, i + 1);
                cell.Value = playerHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int pRow = 2;
            foreach (var p in data.Players.OrderByDescending(p => p.AverageRating))
            {
                playerSheet.Cell(pRow, 1).Value = p.Name;
                playerSheet.Cell(pRow, 2).Value = p.Position;
                playerSheet.Cell(pRow, 3).Value = p.Verified ? "Yes" : "No";
                playerSheet.Cell(pRow, 4).Value = p.MatchesPlayed;
                playerSheet.Cell(pRow, 5).Value = p.TotalGoals;
                playerSheet.Cell(pRow, 6).Value = p.TotalAssists;
                playerSheet.Cell(pRow, 7).Value = p.TotalCards;
                if (p.AverageRating.HasValue)
                    playerSheet.Cell(pRow, 8).Value = Math.Round(p.AverageRating.Value, 1);
                pRow++;
            }
            playerSheet.Columns().AdjustToContents();

            // ---- Pending results sheet ----
            if (data.PendingResults.Count > 0)
            {
                var pendingSheet = workbook.Worksheets.Add("Pending Results");
                string[] pendingHeaders = { "Date", "Opponent", "Type", "Location", "Notes" };
                for (int i = 0; i < pendingHeaders.Length; i++)
                {
                    var cell = pendingSheet.Cell(1, i + 1);
                    cell.Value = pendingHeaders[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                    cell.Style.Font.FontColor = XLColor.White;
                }

                int prRow = 2;
                foreach (var m in data.PendingResults)
                {
                    if (m.MatchDate.HasValue)
                        pendingSheet.Cell(prRow, 1).Value = m.MatchDate.Value.ToDateTime(TimeOnly.MinValue);
                    pendingSheet.Cell(prRow, 2).Value = m.OpponentTeam;
                    pendingSheet.Cell(prRow, 3).Value = m.MatchType;
                    pendingSheet.Cell(prRow, 4).Value = m.MatchLocation;
                    pendingSheet.Cell(prRow, 5).Value = m.MatchNotes;
                    prRow++;
                }
                pendingSheet.Columns().AdjustToContents();
            }

            // ---- Did not feature / squad depth sheet ----
            if (data.DidNotFeature.Count > 0 || data.SquadDepth.Count > 0)
            {
                var squadSheet = workbook.Worksheets.Add("Squad Overview");
                int row = 1;

                if (data.DidNotFeature.Count > 0)
                {
                    squadSheet.Cell(row, 1).Value = "Did Not Feature";
                    squadSheet.Cell(row, 1).Style.Font.Bold = true;
                    row++;
                    squadSheet.Cell(row, 1).Value = "Player";
                    squadSheet.Cell(row, 2).Value = "Position";
                    squadSheet.Cell(row, 1).Style.Font.Bold = true;
                    squadSheet.Cell(row, 2).Style.Font.Bold = true;
                    row++;
                    foreach (var d in data.DidNotFeature)
                    {
                        squadSheet.Cell(row, 1).Value = d.Name;
                        squadSheet.Cell(row, 2).Value = d.Position;
                        row++;
                    }
                    row += 2;
                }

                if (data.SquadDepth.Count > 0)
                {
                    squadSheet.Cell(row, 1).Value = "Squad Depth by Position";
                    squadSheet.Cell(row, 1).Style.Font.Bold = true;
                    row++;
                    squadSheet.Cell(row, 1).Value = "Position";
                    squadSheet.Cell(row, 2).Value = "Players";
                    squadSheet.Cell(row, 1).Style.Font.Bold = true;
                    squadSheet.Cell(row, 2).Style.Font.Bold = true;
                    row++;
                    foreach (var d in data.SquadDepth)
                    {
                        squadSheet.Cell(row, 1).Value = d.Position;
                        squadSheet.Cell(row, 2).Value = d.Count;
                        row++;
                    }
                }

                squadSheet.Columns().AdjustToContents();
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        // ============================================================
        // League Admin report — standings, top scorers, fixtures
        // ============================================================

        public byte[] GenerateLeaguePdf(LeagueReportDataDto data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("PrimeScout League Report").FontSize(20).Bold();
                        col.Item().Text($"Competition: {data.CompetitionName}").FontSize(13).Bold();

                        var subLine = string.Join("   ", new[]
                        {
                            !string.IsNullOrWhiteSpace(data.Venue) ? $"Venue: {data.Venue}" : null,
                            data.StartDate is not null ? $"Started: {data.StartDate:dd MMM yyyy}" : null,
                            $"{data.TeamsJoined} teams"
                        }.Where(s => s is not null));
                        col.Item().Text(subLine).FontSize(10).FontColor(Colors.Grey.Darken1);

                        col.Item().Text($"Run by: {data.AdminName}" + (string.IsNullOrWhiteSpace(data.Organization) ? "" : $" ({data.Organization})"))
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().Text($"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().Text($"Filters: {data.FilterSummary}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().Text(
                            $"{data.CompletedFixtures} of {data.TotalFixtures} fixtures completed  •  {data.UpcomingFixturesCount} upcoming")
                            .FontSize(10).Bold();

                        // ---- Standings table ----
                        col.Item().PaddingTop(16).Text("Standings").FontSize(14).Bold();

                        if (data.Standings.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(3);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Team", "P", "W", "D", "L", "GF", "GA", "GD", "Pts", "Form", "Cards" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                int position = 1;
                                foreach (var row in data.Standings)
                                {
                                    table.Cell().Element(BodyCell).Text($"{position}. {row.TeamName}");
                                    table.Cell().Element(BodyCell).Text(row.Played.ToString());
                                    table.Cell().Element(BodyCell).Text(row.Won.ToString());
                                    table.Cell().Element(BodyCell).Text(row.Drawn.ToString());
                                    table.Cell().Element(BodyCell).Text(row.Lost.ToString());
                                    table.Cell().Element(BodyCell).Text(row.GoalsFor.ToString());
                                    table.Cell().Element(BodyCell).Text(row.GoalsAgainst.ToString());
                                    table.Cell().Element(BodyCell).Text(row.GoalDifference.ToString());
                                    table.Cell().Element(BodyCell).Text(row.Points.ToString()).Bold();
                                    table.Cell().Element(BodyCell).Text(row.Form.Count > 0 ? string.Join("", row.Form) : "—").FontSize(8);
                                    table.Cell().Element(BodyCell).Text(row.Cards.ToString());
                                    position++;
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No teams have joined this competition yet.").Italic().FontSize(9);
                        }

                        // ---- Top scorers ----
                        col.Item().PaddingTop(20).Text("Top Scorers").FontSize(14).Bold();

                        if (data.TopScorers.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(3);
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(1);
                                    c.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Player", "Team", "Goals", "Assists" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var s in data.TopScorers)
                                {
                                    table.Cell().Element(BodyCell).Text(s.Name ?? "—");
                                    table.Cell().Element(BodyCell).Text(s.TeamName ?? "—");
                                    table.Cell().Element(BodyCell).Text(s.Goals.ToString()).Bold();
                                    table.Cell().Element(BodyCell).Text(s.Assists.ToString());
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No verified goal-scoring stats recorded for this competition yet.").Italic().FontSize(9);
                        }

                        // ---- Recent results ----
                        col.Item().PaddingTop(20).Text("Recent Results").FontSize(14).Bold();

                        if (data.RecentResults.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(3);
                                    c.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Date", "Fixture", "Score" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var f in data.RecentResults)
                                {
                                    table.Cell().Element(BodyCell).Text(f.MatchDate?.ToString("dd MMM yyyy") ?? "—");
                                    table.Cell().Element(BodyCell).Text($"{f.HomeTeam} vs {f.AwayTeam}");
                                    table.Cell().Element(BodyCell).Text($"{f.HomeScore ?? 0} - {f.AwayScore ?? 0}").Bold();
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No completed fixtures in the selected filters.").Italic().FontSize(9);
                        }

                        // ---- Upcoming fixtures ----
                        col.Item().PaddingTop(20).Text("Upcoming Fixtures").FontSize(14).Bold();

                        if (data.UpcomingFixtures.Count > 0)
                        {
                            col.Item().PaddingTop(6).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(2);
                                    c.RelativeColumn(3);
                                });

                                table.Header(header =>
                                {
                                    string[] headers = { "Date", "Fixture" };
                                    foreach (var h in headers)
                                        header.Cell().Element(HeaderCell).Text(h).Bold();
                                });

                                foreach (var f in data.UpcomingFixtures)
                                {
                                    table.Cell().Element(BodyCell).Text(f.MatchDate?.ToString("dd MMM yyyy") ?? "Unscheduled");
                                    table.Cell().Element(BodyCell).Text($"{f.HomeTeam} vs {f.AwayTeam}");
                                }

                                static IContainer HeaderCell(IContainer c) =>
                                    c.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Darken1);

                                static IContainer BodyCell(IContainer c) =>
                                    c.PaddingVertical(3).BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2);
                            });
                        }
                        else
                        {
                            col.Item().Text("No upcoming fixtures in the selected filters.").Italic().FontSize(9);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("PrimeScout — League Report — Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateLeagueExcel(LeagueReportDataDto data)
        {
            using var workbook = new XLWorkbook();

            // ---- Summary sheet ----
            var summarySheet = workbook.Worksheets.Add("Summary");
            summarySheet.Cell(1, 1).Value = "PrimeScout League Report";
            summarySheet.Cell(1, 1).Style.Font.SetBold().Font.FontSize = 16;
            summarySheet.Cell(2, 1).Value = $"Competition: {data.CompetitionName}";
            summarySheet.Cell(3, 1).Value = string.IsNullOrWhiteSpace(data.Venue) ? "" : $"Venue: {data.Venue}";
            summarySheet.Cell(4, 1).Value = $"Run by: {data.AdminName}" + (string.IsNullOrWhiteSpace(data.Organization) ? "" : $" ({data.Organization})");
            summarySheet.Cell(5, 1).Value = $"Generated: {data.GeneratedOn:dd MMM yyyy HH:mm}";
            summarySheet.Cell(6, 1).Value = $"Filters: {data.FilterSummary}";
            summarySheet.Cell(7, 1).Value = $"{data.CompletedFixtures} of {data.TotalFixtures} fixtures completed, {data.UpcomingFixturesCount} upcoming, {data.TeamsJoined} teams joined.";
            summarySheet.Columns().AdjustToContents();

            // ---- Standings sheet ----
            var standingsSheet = workbook.Worksheets.Add("Standings");
            string[] standingsHeaders = { "Team", "Played", "Won", "Drawn", "Lost", "GF", "GA", "GD", "Points", "Form", "Cards" };
            for (int i = 0; i < standingsHeaders.Length; i++)
            {
                var cell = standingsSheet.Cell(1, i + 1);
                cell.Value = standingsHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int sRow = 2;
            foreach (var row in data.Standings)
            {
                standingsSheet.Cell(sRow, 1).Value = row.TeamName;
                standingsSheet.Cell(sRow, 2).Value = row.Played;
                standingsSheet.Cell(sRow, 3).Value = row.Won;
                standingsSheet.Cell(sRow, 4).Value = row.Drawn;
                standingsSheet.Cell(sRow, 5).Value = row.Lost;
                standingsSheet.Cell(sRow, 6).Value = row.GoalsFor;
                standingsSheet.Cell(sRow, 7).Value = row.GoalsAgainst;
                standingsSheet.Cell(sRow, 8).Value = row.GoalDifference;
                standingsSheet.Cell(sRow, 9).Value = row.Points;
                standingsSheet.Cell(sRow, 10).Value = row.Form.Count > 0 ? string.Join("", row.Form) : "";
                standingsSheet.Cell(sRow, 11).Value = row.Cards;
                sRow++;
            }
            standingsSheet.Columns().AdjustToContents();

            // ---- Top scorers sheet ----
            var scorersSheet = workbook.Worksheets.Add("Top Scorers");
            string[] scorerHeaders = { "Player", "Team", "Goals", "Assists" };
            for (int i = 0; i < scorerHeaders.Length; i++)
            {
                var cell = scorersSheet.Cell(1, i + 1);
                cell.Value = scorerHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int scRow = 2;
            foreach (var s in data.TopScorers)
            {
                scorersSheet.Cell(scRow, 1).Value = s.Name;
                scorersSheet.Cell(scRow, 2).Value = s.TeamName;
                scorersSheet.Cell(scRow, 3).Value = s.Goals;
                scorersSheet.Cell(scRow, 4).Value = s.Assists;
                scRow++;
            }
            scorersSheet.Columns().AdjustToContents();

            // ---- Fixtures sheet (results + upcoming together) ----
            var fixturesSheet = workbook.Worksheets.Add("Fixtures");
            string[] fixtureHeaders = { "Date", "Home", "Away", "Home Score", "Away Score", "Status" };
            for (int i = 0; i < fixtureHeaders.Length; i++)
            {
                var cell = fixturesSheet.Cell(1, i + 1);
                cell.Value = fixtureHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(6, 182, 212);
                cell.Style.Font.FontColor = XLColor.White;
            }

            int fRow = 2;
            foreach (var f in data.RecentResults.Concat(data.UpcomingFixtures))
            {
                if (f.MatchDate.HasValue)
                    fixturesSheet.Cell(fRow, 1).Value = f.MatchDate.Value.ToDateTime(TimeOnly.MinValue);
                fixturesSheet.Cell(fRow, 2).Value = f.HomeTeam;
                fixturesSheet.Cell(fRow, 3).Value = f.AwayTeam;
                fixturesSheet.Cell(fRow, 4).Value = f.HomeScore;
                fixturesSheet.Cell(fRow, 5).Value = f.AwayScore;
                fixturesSheet.Cell(fRow, 6).Value = f.FixtureStatus;
                fRow++;
            }
            fixturesSheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}