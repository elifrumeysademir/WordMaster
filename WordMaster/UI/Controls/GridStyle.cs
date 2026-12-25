using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using WordMaster.Common;

namespace WordMaster.UI.Controls
{
    /// <summary>
    /// DevExpress GridControl için ortak tasarım, kolon ekleme ve dışa aktarma (Excel / PDF).
    /// Tüm tablolar aynı görünür; kod tek yerde durur.
    /// </summary>
    public static class GridStyle
    {
        static GridStyle()
        {
            // İnce, üzerine gelince beliren kaydırma çubukları (Windows'un klasik çubuğu yerine)
            DevExpress.XtraEditors.WindowsFormsSettings.ScrollUIMode = DevExpress.XtraEditors.ScrollUIMode.Touch;
        }

        public static void Apply(GridControl grid, GridView view, int rowHeight = 46)
        {
            grid.MainView = view;
            grid.ViewCollection.Add(view);
            view.GridControl = grid;
            grid.LookAndFeel.UseDefaultLookAndFeel = false;
            grid.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.OptionsView.ColumnAutoWidth = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.OptionsCustomization.AllowColumnMoving = false;
            view.OptionsCustomization.AllowGroup = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = rowHeight;
            view.ColumnPanelRowHeight = 32;
            view.OptionsView.ShowAutoFilterRow = false;
            view.OptionsMenu.EnableColumnMenu = false;

            view.Appearance.Empty.BackColor = Theme.Surface;
            view.Appearance.Row.BackColor = Theme.Surface;
            view.Appearance.Row.ForeColor = Theme.TextPrimary;
            view.Appearance.Row.Font = Theme.Body;
            view.Appearance.HeaderPanel.BackColor = Theme.Surface;
            view.Appearance.HeaderPanel.ForeColor = Theme.TextMuted;
            view.Appearance.HeaderPanel.Font = Theme.Caption;
            view.Appearance.FocusedRow.BackColor = Theme.PastelPurple;
            view.Appearance.FocusedRow.ForeColor = Theme.TextPrimary;
            view.Appearance.SelectedRow.BackColor = Theme.PastelPurple;
            view.Appearance.HideSelectionRow.BackColor = Theme.PastelPurple;
            view.Appearance.HideSelectionRow.ForeColor = Theme.TextPrimary;
            view.Appearance.HorzLine.BackColor = Theme.DustyLavender;

            // Kolon başlıkları: kenarlıksız, sade (uygulamanın tasarım diliyle uyumlu)
            view.CustomDrawColumnHeader += (sender, e) =>
            {
                e.Cache.FillRectangle(Theme.Surface, e.Bounds);
                using (Pen line = new Pen(Theme.DustyLavender)) e.Graphics.DrawLine(line, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                if (e.Column != null)
                {
                    HorzAlignment align = e.Column.AppearanceHeader.TextOptions.HAlignment;
                    TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine
                        | (align == HorzAlignment.Far ? TextFormatFlags.Right : align == HorzAlignment.Center ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left);
                    Rectangle text = new Rectangle(e.Bounds.X + Theme.S(6), e.Bounds.Y, e.Bounds.Width - Theme.S(12), e.Bounds.Height);
                    TextRenderer.DrawText(e.Graphics, e.Column.Caption, Theme.Caption, text, Theme.TextMuted, flags);
                }
                e.Handled = true;
            };
        }

        public static GridColumn AddColumn(GridView view, string field, string caption, int width, Font font, HorzAlignment align)
        {
            GridColumn column = view.Columns.AddVisible(field, caption);
            column.Width = width;
            column.AppearanceCell.Font = font;
            column.AppearanceCell.Options.UseFont = true;
            column.AppearanceCell.TextOptions.HAlignment = align;
            column.AppearanceHeader.TextOptions.HAlignment = align;
            column.OptionsColumn.AllowSort = DefaultBoolean.True;
            return column;
        }

        /// <summary>
        /// Tablonun görünen verisini Excel (.xlsx) veya PDF olarak kaydeder
        /// </summary>
        public static void Export(GridControl grid, string fileName, ShellForm shell)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Dışa aktar";
                dialog.Filter = "Excel dosyası (*.xlsx)|*.xlsx|PDF dosyası (*.pdf)|*.pdf";
                dialog.FileName = fileName + "_" + DateTime.Now.ToString("yyyy-MM-dd");
                if (dialog.ShowDialog(shell) != DialogResult.OK) return;

                try
                {
                    if (Path.GetExtension(dialog.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) grid.ExportToPdf(dialog.FileName);
                    else grid.ExportToXlsx(dialog.FileName);
                    Log.Info("Dışa aktarıldı: " + Path.GetFileName(dialog.FileName));
                    shell.ShowMessage("Dışa aktarıldı", Path.GetFileName(dialog.FileName) + " kaydedildi.", false);
                }
                catch (Exception ex)
                {
                    Log.Error("Dışa aktarma başarısız", ex);
                    shell.ShowMessage("Dışa aktarılamadı", ex.Message, true);
                }
            }
        }
    }
}
