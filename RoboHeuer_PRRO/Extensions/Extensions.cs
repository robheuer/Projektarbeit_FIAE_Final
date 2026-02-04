using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Extensions
{
    public static class Extensions  
    {
        public static IHtmlContent DiceScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory, object uname)
        {
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);

            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var tableHeadCellUsernameDiv = new TagBuilder("div");
            tableHeadCellUsernameDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(Span4Head("Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper,"Ascent", "Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper,"Descent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(tableHeadCellUsernameDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var tableHeadCellWinDiv = new TagBuilder("div");
            tableHeadCellWinDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinDiv.InnerHtml.AppendHtml(Span4Head("Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(tableHeadCellWinDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var tableHeadCellLoseDiv = new TagBuilder("div");
            tableHeadCellLoseDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(Span4Head("Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(tableHeadCellLoseDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 5. Spalte für Draw
            var tableDraw = new TagBuilder("th");
            var tableDrawDiv = new TagBuilder("div");
            tableDrawDiv.AddCssClass("scoreboardTableHeader");
            tableDrawDiv.InnerHtml.AppendHtml(Span4Head("Draw"));
            tableDrawDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Draw"));
            tableDrawDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Draw"));
            tableDraw.InnerHtml.AppendHtml(tableDrawDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableDraw);

            // Tabellen-Header 4. Spalte für Totalscore
            var tableHeadCellScore = new TagBuilder("th");
            var tableHeadCellScoreDiv = new TagBuilder("div");
            tableHeadCellScoreDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellScoreDiv.InnerHtml.AppendHtml(Span4Head("Total Score"));
            tableHeadCellScoreDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Totalscore"));
            tableHeadCellScoreDiv.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Totalscore"));
            tableHeadCellScore.InnerHtml.AppendHtml(tableHeadCellScoreDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);

            

            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string username = (string)uname;

                if (scoreboardDto.UserName == (string)uname)
                {
                    row.AddCssClass("user");
                }

                var tdName = new TagBuilder("td");
                tdName.AddCssClass("username");
                var spanName = new TagBuilder("span");
                //spanName.AddCssClass("username");
                if (scoreboardDto.UserName == username)
                {
                    spanName.InnerHtml.Append(username);
                    tdName.InnerHtml.AppendHtml(spanName);
                    var span = new TagBuilder("span");
                    span.AddCssClass("du");
                    span.InnerHtml.Append(" (Du)");
                    tdName.InnerHtml.AppendHtml(span);
                }
                else
                {
                    spanName.InnerHtml.Append(scoreboardDto.UserName);
                    tdName.InnerHtml.AppendHtml(spanName);
                }
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    var tdWin = new TagBuilder("td");
                    tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                    row.InnerHtml.AppendHtml(tdWin);

                    var tdLose = new TagBuilder("td");
                    tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                    row.InnerHtml.AppendHtml(tdLose);

                    var tdDraw = new TagBuilder("td");
                    tdDraw.InnerHtml.Append(scoreboardDto.Draw.ToString());
                    row.InnerHtml.AppendHtml(tdDraw);

                    var tdUserScore = new TagBuilder("td");
                    tdUserScore.InnerHtml.Append(scoreboardDto.TotalUserscore.ToString());
                    row.InnerHtml.AppendHtml(tdUserScore);
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }

        public static IHtmlContent BlackjackScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory, object uname)
        {
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);

            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var tableHeadCellUsernameDiv = new TagBuilder("div");
            tableHeadCellUsernameDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(Span4Head("Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(tableHeadCellUsernameDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var tableHeadCellWinDiv = new TagBuilder("div");
            tableHeadCellWinDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinDiv.InnerHtml.AppendHtml(Span4Head("Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(tableHeadCellWinDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var tableHeadCellLoseDiv = new TagBuilder("div");
            tableHeadCellLoseDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(Span4Head("Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(tableHeadCellLoseDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 4. Spalte für Totalscore
            var tableHeadCellTotalRounds = new TagBuilder("th");
            var tableHeadCellTotalRoundsDiv = new TagBuilder("div");
            tableHeadCellTotalRoundsDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellTotalRoundsDiv.InnerHtml.AppendHtml(Span4Head("Total Rounds"));
            tableHeadCellTotalRoundsDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "TotalRounds"));
            tableHeadCellTotalRoundsDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "TotalRounds"));
            tableHeadCellTotalRounds.InnerHtml.AppendHtml(tableHeadCellTotalRoundsDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellTotalRounds);

            // Tabellen-Header 5. Spalte für WinRate
            var tableHeadCellWinRate = new TagBuilder("th");
            var tableHeadCellWinRateDiv = new TagBuilder("div");
            tableHeadCellWinRateDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(Span4Head("Win Rate"));
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "WinRate"));
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "WinRate"));
            tableHeadCellWinRate.InnerHtml.AppendHtml(tableHeadCellWinRateDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWinRate);

            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string username = (string)uname;

                if (scoreboardDto.UserName == (string)uname)
                {
                    row.AddCssClass("user");
                }

                var tdName = new TagBuilder("td");
                tdName.AddCssClass("username");
                var spanName = new TagBuilder("span");
                //spanName.AddCssClass("username");
                if (scoreboardDto.UserName == username)
                {
                    spanName.InnerHtml.Append(username);
                    tdName.InnerHtml.AppendHtml(spanName);
                    var span = new TagBuilder("span");
                    span.AddCssClass("du");
                    span.InnerHtml.Append(" (Du)");
                    tdName.InnerHtml.AppendHtml(span);
                }
                else
                {
                    spanName.InnerHtml.Append(scoreboardDto.UserName);
                    tdName.InnerHtml.AppendHtml(spanName);
                }
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    var tdWin = new TagBuilder("td");
                    tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                    row.InnerHtml.AppendHtml(tdWin);

                    var tdLose = new TagBuilder("td");
                    tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                    row.InnerHtml.AppendHtml(tdLose);

                    var tdTotalRounds = new TagBuilder("td");
                    tdTotalRounds.InnerHtml.Append(scoreboardDto.TotalRounds.ToString());
                    row.InnerHtml.AppendHtml(tdTotalRounds);

                    var tdWinRate = new TagBuilder("td");
                    tdWinRate.InnerHtml.Append($"{scoreboardDto.WinRate.ToString()} %");
                    row.InnerHtml.AppendHtml(tdWinRate);
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }


        public static IHtmlContent HangmanScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory, object uname)
        {
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);

            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var tableHeadCellUsernameDiv = new TagBuilder("div");
            tableHeadCellUsernameDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(Span4Head("Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Username"));
            tableHeadCellUsernameDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(tableHeadCellUsernameDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var tableHeadCellWinDiv = new TagBuilder("div");
            tableHeadCellWinDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinDiv.InnerHtml.AppendHtml(Span4Head("Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Win"));
            tableHeadCellWinDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(tableHeadCellWinDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var tableHeadCellLoseDiv = new TagBuilder("div");
            tableHeadCellLoseDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(Span4Head("Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Lose"));
            tableHeadCellLoseDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(tableHeadCellLoseDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 4. Spalte für Totalscore
            var tableHeadCellWinStreak = new TagBuilder("th");
            var tableHeadCellWinStreakDiv = new TagBuilder("div");
            tableHeadCellWinStreakDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinStreakDiv.InnerHtml.AppendHtml(Span4Head("WinStreak"));
            tableHeadCellWinStreakDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "WinStreak"));
            tableHeadCellWinStreakDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "WinStreak"));
            tableHeadCellWinStreak.InnerHtml.AppendHtml(tableHeadCellWinStreakDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWinStreak);

            // Tabellen-Header 5. Spalte für LongestWord
            var tableHeadCellLongestWord = new TagBuilder("th");
            var tableHeadCellLongestWordDiv = new TagBuilder("div");
            tableHeadCellLongestWordDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellLongestWordDiv.InnerHtml.AppendHtml(Span4Head("Longest Word"));
            tableHeadCellLongestWordDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "LongestWord"));
            tableHeadCellLongestWordDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "LongestWord"));
            tableHeadCellLongestWord.InnerHtml.AppendHtml(tableHeadCellLongestWordDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLongestWord);

            // Tabellen-Header 6. Spalte für WinRate
            var tableHeadCellWinRate = new TagBuilder("th");
            var tableHeadCellWinRateDiv = new TagBuilder("div");
            tableHeadCellWinRateDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(Span4Head("Win Rate"));
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "WinRate"));
            tableHeadCellWinRateDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "WinRate"));
            tableHeadCellWinRate.InnerHtml.AppendHtml(tableHeadCellWinRateDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWinRate);

            // Tabellen-Header 7. Spalte für Score
            var tableHeadCellTotalScore = new TagBuilder("th");
            var tableHeadCellTotalScoreDiv = new TagBuilder("div");
            tableHeadCellTotalScoreDiv.AddCssClass("scoreboardTableHeader");
            tableHeadCellTotalScoreDiv.InnerHtml.AppendHtml(Span4Head("Score"));
            tableHeadCellTotalScoreDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Score"));
            tableHeadCellTotalScoreDiv.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Score"));
            tableHeadCellTotalScore.InnerHtml.AppendHtml(tableHeadCellTotalScoreDiv);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellTotalScore);

            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string username = (string)uname;

                if (scoreboardDto.UserName == (string)uname)
                {
                    row.AddCssClass("user");
                }

                var tdName = new TagBuilder("td");
                tdName.AddCssClass("username");
                var spanName = new TagBuilder("span");
                //spanName.AddCssClass("username");
                if (scoreboardDto.UserName == username)
                {
                    spanName.InnerHtml.Append(username);
                    tdName.InnerHtml.AppendHtml(spanName);
                    var span = new TagBuilder("span");
                    span.AddCssClass("du");
                    span.InnerHtml.Append(" (Du)");
                    tdName.InnerHtml.AppendHtml(span);
                }
                else
                {
                    spanName.InnerHtml.Append(scoreboardDto.UserName);
                    tdName.InnerHtml.AppendHtml(spanName);
                }
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    var tdWin = new TagBuilder("td");
                    tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                    row.InnerHtml.AppendHtml(tdWin);

                    var tdLose = new TagBuilder("td");
                    tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                    row.InnerHtml.AppendHtml(tdLose);

                    var tdWinStreak = new TagBuilder("td");
                    tdWinStreak.InnerHtml.Append(scoreboardDto.WinStreak.ToString());
                    row.InnerHtml.AppendHtml(tdWinStreak);

                    var tdLongestWord = new TagBuilder("td");
                    tdLongestWord.InnerHtml.Append(scoreboardDto.LongestWord.ToString());
                    row.InnerHtml.AppendHtml(tdLongestWord);

                    var tdWinRate = new TagBuilder("td");
                    tdWinRate.InnerHtml.Append($"{scoreboardDto.WinRate.ToString()} %");
                    row.InnerHtml.AppendHtml(tdWinRate);

                    var tdScore = new TagBuilder("td");
                    tdScore.InnerHtml.Append(scoreboardDto.Score.ToString());
                    row.InnerHtml.AppendHtml(tdScore);
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }
    
        public static TagBuilder SortingButton(string gamee, IUrlHelper urlHelper, string directionn, string columnn)
        {
            var form = new TagBuilder("form");
            form.Attributes["method"] = "post";
            form.Attributes["action"] = urlHelper.Action(
                "ShowBoard", "Scoreboard", new { game = gamee, direction = directionn, column = columnn  }
                );
            form.Attributes["data-ajax"] = "true";
            form.Attributes["data-ajax-update"] = "#scoreboard";

            var formButton = new TagBuilder("button");
            formButton.AddCssClass("sortingButton");
            formButton.Attributes["type"] = "submit";
            formButton.InnerHtml.Append((directionn == "Ascent") ? "▲" : "▼");
            form.InnerHtml.AppendHtml(formButton);

            return new TagBuilder(form);
        }
    
        public static TagBuilder Span4Head(string head)
        {
            var spann = new TagBuilder("span");
            spann.AddCssClass("username");
            spann.InnerHtml.Append(head);

            return spann;
        }
        
    }
}



