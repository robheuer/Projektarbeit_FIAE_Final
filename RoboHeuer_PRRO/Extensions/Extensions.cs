using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Extensions
{
    public static class Extensions  
    {
        public static IHtmlContent ToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory, object currentScoreboard, object username) 
        {
            // In der View wird ein ViewBag.currentScoreboard übergeben an diess Methode
            var cs = currentScoreboard as string;

            // Tabelle erzeugen
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var aUsername = new TagBuilder("a");
            aUsername.InnerHtml.Append("Username");
            aUsername.Attributes["data-ajax"] = "true";
            aUsername.Attributes["data-ajax-update"] = "#scoreboard";
            aUsername.Attributes["method"] = "Post";
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);
            aUsername.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",
                new { scoreboard = cs, property = "Username" }
            );
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";
            aWin.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",
                new { scoreboard = cs, property = "Win" }
            );
            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";
            aLose.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",
                new { scoreboard = cs, property = "Lose" }
            );
            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            // Tabellen-Header 4. Spalte für TotalScore. Wird nur erstellt, 
            //     wenn auf der ShowScoreboard.cshtml auf "Dice" geklickt wird
            if (cs == "Dice")
            {
                var tableHeadCellScore = new TagBuilder("th");
                var aScore = new TagBuilder("a");
                aScore.InnerHtml.Append("Score");
                aScore.Attributes["data-ajax"] = "true";
                aScore.Attributes["data-ajax-update"] = "#scoreboard";
                aScore.Attributes["method"] = "Post";
                aScore.Attributes["href"] = urlHelper.Action(
                    "SortBoard",
                    "Home",
                    new { scoreboard = "Dice", property = "Score" }
                );
                tableHeadCellScore.InnerHtml.AppendHtml(aScore);
                tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);
            }
            // Tabellen-Header 4. Spalte für TotalScore. Wird nur erstellt, 
            //     wenn auf der ShowScoreboard.cshtml auf "Dice" geklickt wird
            if (cs == "Blackjack")
            {
                var tableHeadCellScore = new TagBuilder("th");
                var aScore = new TagBuilder("a");
                aScore.InnerHtml.Append("Score Ratio");
                aScore.Attributes["data-ajax"] = "true";
                aScore.Attributes["data-ajax-update"] = "#scoreboard";
                aScore.Attributes["method"] = "Post";
                aScore.Attributes["href"] = urlHelper.Action(
                    "SortBoard",
                    "Home",
                    new { scoreboard = "Blackjack", property = "Ratio" }
                );
                tableHeadCellScore.InnerHtml.AppendHtml(aScore);
                tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);
            }

            // Hier wird die Tabelle mit Tabellen-Row und Tabellen-Data gefüllt.
            //     Die Daten kommen aus der Liste
            for ( int i = 0; i <= list.Count -1; i++)
            { 
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string uname = (string)username;

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    if (list[0].Win != null)
                    {
                        var tdWin = new TagBuilder("td");
                        tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                        if (scoreboardDto.UserName == uname)
                            tdWin.Attributes["class"] = "user";
                        row.InnerHtml.AppendHtml(tdWin);

                        var tdLose = new TagBuilder("td");
                        tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                        if (scoreboardDto.UserName == uname)
                            tdLose.Attributes["class"] = "user";
                        row.InnerHtml.AppendHtml(tdLose);
                    }

                    if (list[0].TotalUserscore != null)
                    {
                        var tdUserScore = new TagBuilder("td");
                        tdUserScore.InnerHtml.Append(scoreboardDto.TotalUserscore.ToString());
                        row.InnerHtml.AppendHtml(tdUserScore);
                    }
                    else if (list[0].Score != null)
                    {
                        var tdScore = new TagBuilder("td");
                        tdScore.InnerHtml.Append(scoreboardDto.Score.ToString());
                        row.InnerHtml.AppendHtml(tdScore);
                    }
                    else if (list[0].WinRate != null)
                    {
                        var tdScore = new TagBuilder("td");
                        tdScore.InnerHtml.Append(scoreboardDto.WinRate.ToString());
                        row.InnerHtml.AppendHtml(tdScore);
                    }
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }

        public static IHtmlContent DiceScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, object uname)
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var aUsername = new TagBuilder("a");
            aUsername.InnerHtml.Append("Username");
            aUsername.Attributes["data-ajax"] = "true";
            aUsername.Attributes["data-ajax-update"] = "#scoreboard";
            aUsername.Attributes["method"] = "Post";
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";

            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";

            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

                var tableHeadCellScore = new TagBuilder("th");
                var aScore = new TagBuilder("a");
                aScore.InnerHtml.Append("Score");
                aScore.Attributes["data-ajax"] = "true";
                aScore.Attributes["data-ajax-update"] = "#scoreboard";
                aScore.Attributes["method"] = "Post";

                tableHeadCellScore.InnerHtml.AppendHtml(aScore);
                tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);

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

                        var tdUserScore = new TagBuilder("td");
                        tdUserScore.InnerHtml.Append(scoreboardDto.TotalUserscore.ToString());
                        row.InnerHtml.AppendHtml(tdUserScore);
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }

        public static IHtmlContent BlackjackScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, object uname)
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var aUsername = new TagBuilder("a");
            aUsername.InnerHtml.Append("Username");
            aUsername.Attributes["data-ajax"] = "true";
            aUsername.Attributes["data-ajax-update"] = "#scoreboard";
            aUsername.Attributes["method"] = "Post";
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";

            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";

            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            var tableHeadCellScore = new TagBuilder("th");
            var aScore = new TagBuilder("a");
            aScore.InnerHtml.Append("WinRate");
            aScore.Attributes["data-ajax"] = "true";
            aScore.Attributes["data-ajax-update"] = "#scoreboard";
            aScore.Attributes["method"] = "Post";

            tableHeadCellScore.InnerHtml.AppendHtml(aScore);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);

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

                    var tdWinRate = new TagBuilder("td");
                    tdWinRate.InnerHtml.Append(scoreboardDto.WinRate.ToString());
                    row.InnerHtml.AppendHtml(tdWinRate);
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }

        public static IHtmlContent HangmanScoreToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, object uname)
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var aUsername = new TagBuilder("a");
            aUsername.InnerHtml.Append("Username");
            aUsername.Attributes["data-ajax"] = "true";
            aUsername.Attributes["data-ajax-update"] = "#scoreboard";
            aUsername.Attributes["method"] = "Post";
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";

            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";

            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            var tableHeadCellWinStreak = new TagBuilder("th");
            var aWinStreak = new TagBuilder("a");
            aWinStreak.InnerHtml.Append("WinStreak");
            aWinStreak.Attributes["data-ajax"] = "true";
            aWinStreak.Attributes["data-ajax-update"] = "#scoreboard";
            aWinStreak.Attributes["method"] = "Post";

            tableHeadCellWinStreak.InnerHtml.AppendHtml(aWinStreak);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWinStreak);

            var tableHeadCellScore = new TagBuilder("th");
            var aScore = new TagBuilder("a");
            aScore.InnerHtml.Append("Score");
            aScore.Attributes["data-ajax"] = "true";
            aScore.Attributes["data-ajax-update"] = "#scoreboard";
            aScore.Attributes["method"] = "Post";

            tableHeadCellScore.InnerHtml.AppendHtml(aScore);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);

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

        public static IHtmlContent MakeTable<T>(this IHtmlHelper htmlHelper, List<T> scoreboardList, IUrlHelperFactory urlHelperFactory, object scoreboard, object username)
        {
            List<ScoreboardDto> list = scoreboardList.Cast<ScoreboardDto>().ToList();


            // In der View wird ein ViewBag.currentScoreboard übergeben an diess Methode
            var cs = scoreboard as string;

            // Tabelle erzeugen
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

            // Tabellen-Header 1. Spalte für Username
            var tableHeadCellUsername = new TagBuilder("th");
            var aUsername = new TagBuilder("a");
            aUsername.InnerHtml.Append("Username");
            aUsername.Attributes["data-ajax"] = "true";
            aUsername.Attributes["data-ajax-update"] = "#scoreboard";
            aUsername.Attributes["method"] = "Post";
            var urlHelper = urlHelperFactory.GetUrlHelper(htmlHelper.ViewContext);
            aUsername.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home"
                //new { scoreboard = cs, property = "Username" }
            );
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            // Tabellen-Header 2. Spalte für Win
            var tableHeadCellWin = new TagBuilder("th");
            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";
            aWin.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home"
                //new { scoreboard = cs, property = "Win" }
            );
            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            // Tabellen-Header 3. Spalte für Lose
            var tableHeadCellLose = new TagBuilder("th");
            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";
            aLose.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home"
                //new { scoreboard = cs, property = "Lose" }
            );
            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            
            // Tabellen-Header 4. Spalte für TotalScore. Wird nur erstellt, 
            //     wenn auf der ShowScoreboard.cshtml auf "Dice" geklickt wird
            if (cs == "Dice")
            {
                var tableHeadCellScore = new TagBuilder("th");
                var aScore = new TagBuilder("a");
                aScore.InnerHtml.Append("Score");
                aScore.Attributes["data-ajax"] = "true";
                aScore.Attributes["data-ajax-update"] = "#scoreboard";
                aScore.Attributes["method"] = "Post";
                aScore.Attributes["href"] = urlHelper.Action(
                    "SortBoard",
                    "Home",
                    new { scoreboard = "Dice", property = "Score" }
                );
                tableHeadCellScore.InnerHtml.AppendHtml(aScore);
                tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);
            }
            // Tabellen-Header 4. Spalte für TotalScore. Wird nur erstellt, 
            //     wenn auf der ShowScoreboard.cshtml auf "Dice" geklickt wird
            if (cs == "Blackjack")
            {
                var tableHeadCellScore = new TagBuilder("th");
                var aScore = new TagBuilder("a");
                aScore.InnerHtml.Append("Score Ratio");
                aScore.Attributes["data-ajax"] = "true";
                aScore.Attributes["data-ajax-update"] = "#scoreboard";
                aScore.Attributes["method"] = "Post";
                aScore.Attributes["href"] = urlHelper.Action(
                    "SortBoard",
                    "Home",
                    new { scoreboard = "Blackjack", property = "Ratio" }
                );
                tableHeadCellScore.InnerHtml.AppendHtml(aScore);
                tableHeadRow.InnerHtml.AppendHtml(tableHeadCellScore);
            }
            
            // Hier wird die Tabelle mit Tabellen-Row und Tabellen-Data gefüllt.
            //     Die Daten kommen aus der Liste
            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];
                string uname = (string)username;

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);

                if (list != null)
                {
                    if (list[0].Win != null)
                    {
                        var tdWin = new TagBuilder("td");
                        tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                        if (scoreboardDto.UserName == uname)
                            tdWin.Attributes["class"] = "user";
                        row.InnerHtml.AppendHtml(tdWin);

                        var tdLose = new TagBuilder("td");
                        tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                        if (scoreboardDto.UserName == uname)
                            tdLose.Attributes["class"] = "user";
                        row.InnerHtml.AppendHtml(tdLose);
                    }

                    if (list[0].TotalUserscore != null)
                    {
                        var tdUserScore = new TagBuilder("td");
                        tdUserScore.InnerHtml.Append(scoreboardDto.TotalUserscore.ToString());
                        row.InnerHtml.AppendHtml(tdUserScore);
                    }
                    else if (list[0].Score != null)
                    {
                        var tdScore = new TagBuilder("td");
                        tdScore.InnerHtml.Append(scoreboardDto.Score.ToString());
                        row.InnerHtml.AppendHtml(tdScore);
                    }
                    else if (list[0].WinRate != null)
                    {
                        var tdScore = new TagBuilder("td");
                        tdScore.InnerHtml.Append(scoreboardDto.WinRate.ToString());
                        row.InnerHtml.AppendHtml(tdScore);
                    }
                }
                table.InnerHtml.AppendHtml(row);
            }
            return table;
        }


    }
}



