using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Razor;
using RoboHeuer_PRRO.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoboHeuer_PRRO.Extensions
{
    public static class Extensions  
    {

        public static IHtmlContent ToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory) 
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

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

                new { scoreboard = "Dice", property = "Username" }
            );
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            var tableHeadCellWin = new TagBuilder("th");

            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";
            aWin.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Dice", property = "Win" }
            );
            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            var tableHeadCellLose = new TagBuilder("th");

            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";
            aLose.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Dice", property = "Lose" }
            );
            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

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





            for ( int i = 0; i <= list.Count -1; i++)
            { 
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);


                if (list != null)
                {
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

                    if (list[0].Win != null)
                    {
                        var tdWin = new TagBuilder("td");
                        tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                        row.InnerHtml.AppendHtml(tdWin);

                        var tdLose = new TagBuilder("td");
                        tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                        row.InnerHtml.AppendHtml(tdLose);
                    }

                }

                table.InnerHtml.AppendHtml(row);
            }

            return table;
        
        }

    

    public static IHtmlContent DiceToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory)
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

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

                new { scoreboard = "Dice", property = "Username" }
            );
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            var tableHeadCellWin = new TagBuilder("th");

            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";
            aWin.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Dice", property = "Win" }
            );
            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            var tableHeadCellLose = new TagBuilder("th");

            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";
            aLose.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Dice", property = "Lose" }
            );
            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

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





            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);


                if (list != null)
                {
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

                    if (list[0].Win != null)
                    {
                        var tdWin = new TagBuilder("td");
                        tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                        row.InnerHtml.AppendHtml(tdWin);

                        var tdLose = new TagBuilder("td");
                        tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                        row.InnerHtml.AppendHtml(tdLose);
                    }

                }

                table.InnerHtml.AppendHtml(row);
            }

            return table;

        }

        public static IHtmlContent BlackjackToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list, IUrlHelperFactory urlHelperFactory)
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

            var tableHead = new TagBuilder("thead");
            tableHead.Attributes["class"] = "table head";
            table.InnerHtml.AppendHtml(tableHead);

            var tableHeadRow = new TagBuilder("tr");
            tableHead.InnerHtml.AppendHtml(tableHeadRow);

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

                new { scoreboard = "Blackjack", property = "Username" }
            );
            tableHeadCellUsername.InnerHtml.AppendHtml(aUsername);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellUsername);

            var tableHeadCellWin = new TagBuilder("th");

            var aWin = new TagBuilder("a");
            aWin.InnerHtml.Append("Win");
            aWin.Attributes["data-ajax"] = "true";
            aWin.Attributes["data-ajax-update"] = "#scoreboard";
            aWin.Attributes["method"] = "Post";
            aWin.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Blackjack", property = "Win" }
            );
            tableHeadCellWin.InnerHtml.AppendHtml(aWin);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellWin);

            var tableHeadCellLose = new TagBuilder("th");

            var aLose = new TagBuilder("a");
            aLose.InnerHtml.Append("Lose");
            aLose.Attributes["data-ajax"] = "true";
            aLose.Attributes["data-ajax-update"] = "#scoreboard";
            aLose.Attributes["method"] = "Post";
            aLose.Attributes["href"] = urlHelper.Action(
                "SortBoard",
                "Home",

                new { scoreboard = "Blackjack", property = "Lose" }
            );
            tableHeadCellLose.InnerHtml.AppendHtml(aLose);
            tableHeadRow.InnerHtml.AppendHtml(tableHeadCellLose);

            for (int i = 0; i <= list.Count - 1; i++)
            {
                var row = new TagBuilder("tr");
                var scoreboardDto = list[i];

                var tdName = new TagBuilder("td");
                tdName.InnerHtml.Append(scoreboardDto.UserName);
                row.InnerHtml.AppendHtml(tdName);


                if (list != null)
                {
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

                    if (list[0].Win != null)
                    {
                        var tdWin = new TagBuilder("td");
                        tdWin.InnerHtml.Append(scoreboardDto.Win.ToString());
                        row.InnerHtml.AppendHtml(tdWin);

                        var tdLose = new TagBuilder("td");
                        tdLose.InnerHtml.Append(scoreboardDto.Lose.ToString());
                        row.InnerHtml.AppendHtml(tdLose);
                    }

                }

                table.InnerHtml.AppendHtml(row);
            }

            return table;

        }

    }
}



