using Murbingo.Core;

namespace Murbingo.App;

/// <summary>Captures the ticket rows and active range at import so older logs survive restarts and language changes.</summary>
public sealed record TicketRoster(IReadOnlyList<Ticket> Tickets, int BallCount)
{
    /// <summary>Groups consecutive plain text and marks only the affected numbers so the host can compare each row with the sheet.</summary>
    public IEnumerable<(string Text, string ColorKey)> FormatRow(Ticket ticket)
    {
        var repeats = ticket.RepeatedNumbers.ToHashSet();
        var plain = new System.Text.StringBuilder(ticket.Name.ReplaceLineEndings(" ")).Append(" (");
        for (int i = 0; i < ticket.SourceNumbers.Count; i++)
        {
            if (i > 0)
                plain.Append(' ');
            int number = ticket.SourceNumbers[i];
            bool repeated = repeats.Contains(number);
            bool invalid = number < 1 || number > BallCount;
            if (!invalid && !repeated)
            {
                plain.Append(number);
                continue;
            }

            yield return (plain.ToString(), "logText");
            plain.Clear();
            yield return (number.ToString(), invalid ? "problemText" : "repeatedWinnerText");
            if (invalid && repeated)
                yield return ("*", "repeatedWinnerText");
        }
        yield return (plain.Append(')').ToString(), "logText");
    }
}
