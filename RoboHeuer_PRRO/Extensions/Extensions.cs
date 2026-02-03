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
            tableHeadCellUsername.InnerHtml.Append("Username");
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper,"Ascent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper,"Descent", "Username"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            tableHeadCellWin.InnerHtml.Append("Win");
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Win"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            tableHeadCellLose.InnerHtml.Append("Win");
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Lose"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);
            
            // Tabellen-Header 3. Spalte für Totalscore
            var tableHeadCellScore = new TagBuilder("th");
            tableHeadCellScore.InnerHtml.Append("Win");
            tableHeadCellScore.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Ascent", "Totalscore"));
            tableHeadCellScore.InnerHtml.AppendHtml(SortingButton("Dice", urlHelper, "Descent", "Totalscore"));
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
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    var tdWin = new TagBuilder("td");
                    tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                    row.InnerHtml.AppendHtml(tdWin);

                    var tdLose = new TagBuilder("td");
                    tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                    row.InnerHtml.AppendHtml(tdLose);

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
            tableHeadCellUsername.InnerHtml.Append("Username");
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Username"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            tableHeadCellWin.InnerHtml.Append("Win");
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Win"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            tableHeadCellLose.InnerHtml.Append("Win");
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "Lose"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 4. Spalte für Totalscore
            var tableHeadCellTotalRounds = new TagBuilder("th");
            tableHeadCellTotalRounds.InnerHtml.Append("Total Rounds");
            tableHeadCellTotalRounds.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "TotalRounds"));
            tableHeadCellTotalRounds.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "TotalRounds"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellTotalRounds);

            // Tabellen-Header 5. Spalte für WinRate
            var tableHeadCellWinRate = new TagBuilder("th");
            tableHeadCellWinRate.InnerHtml.Append("Win Rate");
            tableHeadCellWinRate.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Ascent", "WinRate"));
            tableHeadCellWinRate.InnerHtml.AppendHtml(SortingButton("Blackjack", urlHelper, "Descent", "WinRate"));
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
                tdName.InnerHtml.Append(scoreboardDto.UserName);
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
                    tdWinRate.InnerHtml.Append(scoreboardDto.WinRate.ToString());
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
            tableHeadCellUsername.InnerHtml.Append("Username");
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Username"));
            tableHeadCellUsername.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Username"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            tableHeadCellWin.InnerHtml.Append("Win");
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Win"));
            tableHeadCellWin.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Win"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            tableHeadCellLose.InnerHtml.Append("Win");
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Lose"));
            tableHeadCellLose.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Lose"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 4. Spalte für Totalscore
            var tableHeadCellWinStreak = new TagBuilder("th");
            tableHeadCellWinStreak.InnerHtml.Append("Win Streak");
            tableHeadCellWinStreak.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "WinStreak"));
            tableHeadCellWinStreak.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "WinStreak"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWinStreak);

            // Tabellen-Header 5. Spalte für WinRate
            var tableHeadCellTotalScore = new TagBuilder("th");
            tableHeadCellTotalScore.InnerHtml.Append("Score");
            tableHeadCellTotalScore.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Ascent", "Score"));
            tableHeadCellTotalScore.InnerHtml.AppendHtml(SortingButton("Hangman", urlHelper, "Descent", "Score"));
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellTotalScore);

            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string username = (string)uname;

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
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
            formButton.InnerHtml.Append(directionn);
            form.InnerHtml.AppendHtml(formButton);

            return new TagBuilder(form);
        }
    }
}



