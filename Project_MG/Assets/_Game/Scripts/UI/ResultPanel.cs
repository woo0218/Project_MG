using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class ResultPanel : MonoBehaviour
{
    public Text titleText;
    public Text summaryText;

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void ShowResult(RaceResultData result, int bestLapMs)
    {
        if (result == null) return;

        gameObject.SetActive(true);
        if (titleText) titleText.text = "RACE COMPLETE";

        if (!summaryText) return;

        StringBuilder builder = new StringBuilder();
        builder.AppendLine("FINAL CLASSIFICATION");
        builder.AppendLine("TOTAL TIME     " + RaceHUD.FormatMilliseconds(result.totalTimeMs));
        builder.AppendLine("BEST LAP       " + RaceHUD.FormatMilliseconds(bestLapMs));
        builder.AppendLine();
        builder.AppendLine("LAP BREAKDOWN");

        if (result.laps != null)
        {
            foreach (LapData lap in result.laps)
            {
                builder.AppendLine("LAP " + lap.lap + "          " + RaceHUD.FormatMilliseconds(lap.lapTimeMs));
                builder.AppendLine("  SECTOR 1 " + RaceHUD.FormatMilliseconds(lap.sector1Ms) +
                                   "   SECTOR 2 " + RaceHUD.FormatMilliseconds(lap.sector2Ms) +
                                   "   SECTOR 3 " + RaceHUD.FormatMilliseconds(lap.sector3Ms));
            }
        }

        builder.AppendLine();
        builder.AppendLine("SESSION");
        builder.AppendLine("clientRaceId   " + result.clientRaceId);
        builder.AppendLine("carColor       " + result.carColor);
        builder.AppendLine("clientVersion  " + result.clientVersion);
        summaryText.text = builder.ToString();
    }
}
