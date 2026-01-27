using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Razor;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Extensions
{
    public static class Extensions  
    {

        public static IHtmlContent ToTable(this IHtmlHelper htmlHelper, List<ScoreboardDto> list) 
        {
            var table = new TagBuilder("table");
            table.Attributes["class"] = "table";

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

    }
}
