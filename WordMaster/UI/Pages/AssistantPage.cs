using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using WordMaster.Common;
using WordMaster.Models;
using WordMaster.UI.Controls;

namespace WordMaster.UI.Pages
{
    /// <summary>
    /// Kelime Asistanı: yapay zekayla sohbet. Asistan kullanıcının seviyesini ve zorlandığı kelimeleri bilir.
    /// </summary>
    public class AssistantPage : PageBase
    {
        private const int BubbleMaxWidth = 290;
        private static readonly string[] Suggestions = { "Zorlandıklarım", "Ne çalışayım?", "Kelime öğret" };
        private static readonly string[] SuggestionPrompts =
        {
            "En çok zorlandığım kelimeleri bana örnek cümlelerle ve akılda tutma ipuçlarıyla tekrar ettir.",
            "Seviyeme göre bugün hangi kelimelere odaklanmalıyım? Kısa bir çalışma planı öner.",
            "Bana seviyeme uygun, sık kullanılan bir kelimeyi anlam, örnek cümle ve ipucuyla öğret."
        };

        private readonly Panel _messages = new Panel();
        private readonly InputBox _input = new InputBox();
        private readonly IconView _send;
        private readonly CancellationTokenSource _cancel = new CancellationTokenSource();
        private int _nextY = -1;
        private bool _busy;

        public AssistantPage(AppServices services) : base(services)
        {
            CreateHeader("Kelime Asistanı", "Yapay zeka destekli · Gemini", true, 44);
            IconView clear = CreateIconButton(this, IconKind.Trash, new Rectangle(Theme.WindowWidth - 2 - 56, 20, 36, 36), Theme.TextMuted, Theme.DustyLavender, (s, e) => ConfirmClear());
            clear.BringToFront();

            _messages.Bounds = new Rectangle(0, 80, Theme.WindowWidth - 2, 758 - 80 - 132);
            _messages.AutoScroll = true;
            _messages.BackColor = Theme.Background;
            Controls.Add(_messages);

            int x = Theme.PagePadding;
            for (int i = 0; i < Suggestions.Length; i++)
            {
                int width = Theme.MeasureLogical(Suggestions[i], Theme.SmallBold).Width + 24;
                ChipButton chip = new ChipButton { Text = Suggestions[i], Bounds = new Rectangle(x, 636, width, 32), Tag = SuggestionPrompts[i] };
                chip.Click += (s, e) => Send((string)((ChipButton)s).Tag, ((ChipButton)s).Text);
                Controls.Add(chip);
                x += width + 8;
            }

            _input.Bounds = new Rectangle(Theme.PagePadding, 682, Theme.ContentWidth - 64, 54);
            _input.Placeholder = "Bir kelime ya da soru yaz...";
            _input.MaxLength = 500;
            Controls.Add(_input);
            _send = CreateIconButton(this, IconKind.Chevron, new Rectangle(Theme.PagePadding + Theme.ContentWidth - 54, 682, 54, 54), Color.White, Theme.Amethyst,
                (s, e) => Send(_input.Text, null));
        }

        public override void OnNavigatedTo()
        {
            if (_nextY > S(12)) return;
            if (!Services.Assistant.IsAvailable)
            {
                AddBubble(false, "Yapay zeka şu an kullanılamıyor: GEMINI_API_KEY ortam değişkeni bulunamadı. Anahtarı tanımlayıp uygulamayı yeniden başlat.", true);
                return;
            }

            List<ChatMessage> history = null;
            Try(() => history = Services.Assistant.GetHistory(SCurrentUser.UserID), "Sohbet geçmişi yüklenemedi");
            if (history == null || history.Count == 0)
            {
                AddBubble(false, "Merhaba " + SCurrentUser.Username + "! Ben kelime asistanınım. Bir kelimenin anlamını, kullanımını ya da iki kelimenin farkını sorabilirsin. " +
                                 "Zorlandığın kelimeleri biliyorum; istersen onlarla başlayalım.", false);
                return;
            }
            foreach (ChatMessage message in history) AddBubble(message.FromUser, message.Text, false);
        }

        private ChatBubble AddBubble(bool fromUser, string text, bool isError)
        {
            // Balonlar ekran açıkken eklenir: ölçüler ekran pikseline çevrilir (_nextY ekran pikselidir)
            if (_nextY < 0) _nextY = S(12);
            ChatBubble bubble = new ChatBubble(fromUser, text, S(BubbleMaxWidth)) { IsError = isError };
            int x = fromUser ? _messages.ClientSize.Width - S(Theme.PagePadding) - bubble.Width : S(Theme.PagePadding);
            bubble.Location = new Point(x, _nextY + _messages.AutoScrollPosition.Y);
            _messages.Controls.Add(bubble);
            _nextY += bubble.Height + S(10);
            _messages.ScrollControlIntoView(bubble);
            return bubble;
        }

        private async void Send(string text, string displayText)
        {
            if (_busy || string.IsNullOrWhiteSpace(text)) return;
            if (!Services.Assistant.IsAvailable)
            {
                Shell.ShowMessage("Yapay zeka kullanılamıyor", "GEMINI_API_KEY ortam değişkeni bulunamadı.", true);
                return;
            }

            _busy = true;
            _send.CircleColor = Theme.LilacMist;
            _input.Text = string.Empty;
            AddBubble(true, displayText ?? text.Trim(), false);
            ChatBubble thinking = AddBubble(false, "Yazıyor...", false);
            int thinkingTop = _nextY - thinking.Height - S(10);

            string reply;
            bool error = false;
            try
            {
                reply = await Services.Assistant.ChatAsync(SCurrentUser.UserID, text, _cancel.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (AiException ex)
            {
                reply = ex.Message;
                error = true;
            }
            catch (Exception ex)
            {
                reply = "Bir hata oluştu: " + ex.Message;
                error = true;
            }
            if (IsDisposed) return;

            // "Yazıyor..." balonu yanıtla değiştirilir
            _nextY = thinkingTop;
            _messages.Controls.Remove(thinking);
            thinking.Dispose();
            AddBubble(false, reply, error);

            _busy = false;
            _send.CircleColor = Theme.Amethyst;
            _input.Focus();
        }

        private void ConfirmClear()
        {
            Shell.ShowConfirm("Sohbet temizlensin mi?", "Asistanla olan tüm konuşma geçmişin silinecek.", "Temizle", true, () =>
            {
                if (!Try(() => Services.Assistant.ClearHistory(SCurrentUser.UserID), "Silinemedi")) return;
                Control[] old = new Control[_messages.Controls.Count];
                _messages.Controls.CopyTo(old, 0);
                _messages.Controls.Clear();
                foreach (Control control in old) control.Dispose();
                _nextY = S(12);
                OnNavigatedTo();
            });
        }

        public override bool HandleKey(Keys key)
        {
            if (key != Keys.Enter) return false;
            Send(_input.Text, null);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cancel.Cancel();
                _cancel.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
