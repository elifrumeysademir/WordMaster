using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraCharts;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// İstatistikler: genel sayılar, son 7 günün puan grafiği (DevExpress ChartControl) ve en zor kelimeler
    /// </summary>
    public class StatsPage : PageBase
    {
        private readonly Panel _scroll = new Panel();

        public StatsPage(AppServices services) : base(services)
        {
            CreateHeader("İstatistik", "Öğrenme yolculuğunun özeti", false);
            _scroll.Bounds = new Rectangle(0, 78, Theme.WindowWidth - 2, 758 - Theme.TabBarHeight - 78);
            _scroll.AutoScroll = true;
            _scroll.BackColor = Theme.Background;
            Controls.Add(_scroll);
        }

        public override bool ShowTabBar { get { return true; } }
        public override int TabNumber { get { return 3; } }

        public override void OnNavigatedTo()
        {
            Try(LoadData, "İstatistikler yüklenemedi");
        }

        private void LoadData()
        {
            int p = Theme.PagePadding;
            int w = Theme.ContentWidth;
            OverallStats stats = Services.Stats.GetOverall(SCurrentUser.UserID);
            List<DailyPoints> days = Services.Stats.GetLastSevenDays(SCurrentUser.UserID);
            List<HardWord> hardest = Services.Stats.GetHardestWords(SCurrentUser.UserID, 4);

            _scroll.SuspendLayout();
            _scroll.Controls.Clear();

            int half = (w - Theme.Gap) / 2;
            AddTile(new Rectangle(p, 4, half, 82), IconKind.Bolt, Theme.Gold, Theme.GoldSoft, stats.TotalPoints.ToString(), "Toplam puan");
            AddTile(new Rectangle(p + half + Theme.Gap, 4, half, 82), IconKind.Check, Theme.Success, Theme.SuccessSoft, stats.LearnedWords.ToString(), "Öğrenilen kelime");
            AddTile(new Rectangle(p, 96, half, 82), IconKind.Target, Theme.Primary, Theme.DustyLavender, "%" + stats.AccuracyPercent, "Doğruluk oranı");
            AddTile(new Rectangle(p + half + Theme.Gap, 96, half, 82), IconKind.Medal, Theme.Lavender, Theme.PastelPurple, stats.QuizCount.ToString(), "Tamamlanan quiz");

            CardPanel chartCard = CreateCard(_scroll, new Rectangle(p, 190, w, 206));
            CreateLabel(chartCard, "Son 7 gün", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 14, 150, 24));
            CreateLabel(chartCard, "toplam " + days.Sum(d => d.Points) + " puan", Theme.Small, Theme.TextSecondary,
                new Rectangle(160, 14, w - 178, 24), ContentAlignment.MiddleRight);
            Rectangle chartBounds = new Rectangle(10, 42, w - 20, 150);
            try
            {
                chartCard.Controls.Add(CreateChart(days, chartBounds));
            }
            catch (Exception)
            {
                // Grafik bileşeni yüklenemezse basit sütun grafiği gösterilir
                WeekBars bars = new WeekBars { Bounds = chartBounds };
                bars.SetData(days.Select(d => d.Points).ToArray(), days.Select(d => d.DayName).ToArray());
                chartCard.Controls.Add(bars);
            }

            int rows = Math.Max(1, hardest.Count);
            CardPanel hardCard = CreateCard(_scroll, new Rectangle(p, 408, w, 52 + rows * 36 + 8));
            CreateLabel(hardCard, "En çok zorlandığın kelimeler", Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, 14, w - 36, 24));
            if (hardest.Count == 0)
            {
                CreateLabel(hardCard, "Henüz yanlış yaptığın kelime yok.", Theme.Small, Theme.TextMuted, new Rectangle(18, 50, w - 36, 30));
            }
            for (int i = 0; i < hardest.Count; i++)
            {
                int y = 48 + i * 36;
                CreateLabel(hardCard, hardest[i].EnglishWord, Theme.BodyBold, Theme.TextPrimary, new Rectangle(18, y, 120, 30));
                CreateLabel(hardCard, hardest[i].TurkishMeaning, Theme.Body, Theme.TextSecondary, new Rectangle(138, y, 130, 30));
                StatPill wrong = new StatPill
                {
                    Text = hardest[i].WrongCount.ToString(),
                    Icon = IconKind.Cross,
                    IconColor = Theme.Error,
                    FillColor = Theme.ErrorSoft,
                    TextColor = Theme.ErrorEdge,
                    Font = Theme.SmallBold,
                    Bounds = new Rectangle(w - 78, y + 1, 62, 28)
                };
                hardCard.Controls.Add(wrong);
            }

            // Her açılışta mantıksal ölçüde kurulur, sonra ekran ölçeğine büyütülür
            foreach (Control control in _scroll.Controls) Fit(control);
                        _scroll.ResumeLayout();
        }

        private void AddTile(Rectangle bounds, IconKind icon, Color iconColor, Color iconBack, string value, string caption)
        {
            CardPanel card = CreateCard(_scroll, bounds);
            CreateIconButton(card, icon, new Rectangle(14, 14, 40, 40), iconColor, iconBack, null).Cursor = Cursors.Default;
            CreateLabel(card, value, Theme.Heading, Theme.TextPrimary, new Rectangle(64, 10, bounds.Width - 72, 28));
            CreateLabel(card, caption, Theme.Small, Theme.TextSecondary, new Rectangle(64, 38, bounds.Width - 72, 20));
        }

        /// <summary>
        /// DevExpress sütun grafiği, uygulama paletiyle
        /// </summary>
        private static Control CreateChart(List<DailyPoints> days, Rectangle bounds)
        {
            ChartControl chart = new ChartControl { Bounds = bounds };
            chart.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chart.BackColor = Theme.Surface;
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;

            Series series = new Series("Puan", ViewType.Bar);
            foreach (DailyPoints day in days) series.Points.Add(new SeriesPoint(day.DayName, day.Points));
            SideBySideBarSeriesView view = (SideBySideBarSeriesView)series.View;
            view.Color = Theme.LilacMist;
            view.FillStyle.FillMode = FillMode.Solid;
            view.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            view.BarWidth = 0.55;
            series.Points[series.Points.Count - 1].Color = Theme.Amethyst;
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            series.Label.TextColor = Theme.TextSecondary;
            series.Label.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            series.Label.BackColor = Color.Transparent;
            chart.Series.Add(series);

            XYDiagram diagram = (XYDiagram)chart.Diagram;
            diagram.DefaultPane.BackColor = Theme.Surface;
            diagram.DefaultPane.BorderVisible = false;
            diagram.AxisY.Visibility = DevExpress.Utils.DefaultBoolean.False;
            diagram.AxisY.GridLines.Visible = false;
            diagram.AxisX.Color = Theme.DustyLavender;
            diagram.AxisX.Label.TextColor = Theme.TextMuted;
            diagram.AxisX.Tickmarks.Visible = false;
            diagram.AxisX.Tickmarks.MinorVisible = false;
            return chart;
        }
    }
}
