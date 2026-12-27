using System;
using System.Drawing;
using System.Windows.Forms;
using MagicMouseEnhancer.Core;

namespace MagicMouseEnhancer {
    /// <summary>Settings window (built in code — no designer dependency).</summary>
    public class SettingsForm : Form {
        readonly AppController _controller;
        readonly Timer _statusTimer;

        CheckBox _enabled;
        CheckBox _natural;
        CheckBox _passthrough;
        CheckBox _hScroll;
        CheckBox _altSwipe;
        CheckBox _pinch;
        CheckBox _smartZoom;
        CheckBox _tapToClick;
        CheckBox _twoFingerMiddle;
        CheckBox _rightZone;
        CheckBox _batteryAlerts;
        CheckBox _smooth;
        CheckBox _momentum;
        CheckBox _precision;
        TrackBar _cursorSpeed;
        Label _cursorSpeedValue;
        int _origCursorSpeed = -1;
        bool _origPrecision;
        TrackBar _cursorBoost;
        Label _cursorBoostValue;
        int _origBoost = 100;
        bool _saved;
        CheckBox _autoStart;
        TrackBar _sensitivity;
        Label _sensValue;
        TrackBar _pinchSensitivity;
        Label _pinchSensValue;
        Label _statusLabel;
        ComboBox _swipeLeft;
        ComboBox _swipeRight;
        ComboBox _swipeUp;
        ComboBox _swipeDown;

        public SettingsForm(AppController controller) {
            _controller = controller;

            Text = "Magic Mouse Enhancer — настройки";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 980);
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;
            BuildUi();
            LoadValues();

            // On short screens keep the window inside the work area and scroll.
            int maxH = Screen.PrimaryScreen.WorkingArea.Height - 60;
            if (ClientSize.Height > maxH) {
                AutoScroll = true;
                ClientSize = new Size(ClientSize.Width + SystemInformation.VerticalScrollBarWidth, maxH);
            }

            _statusTimer = new Timer();
            _statusTimer.Interval = 2000;
            _statusTimer.Tick += delegate { UpdateStatus(); };
            _statusTimer.Start();
            UpdateStatus();
        }

        void BuildUi() {
            int y = 16;
            bool usb = !AppController.IsFirstGenPresent();   // 1st gen has no cable: hide USB-only options

            Label title = new Label();
            title.Text = "Magic Mouse Enhancer";
            title.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            title.Location = new Point(16, y);
            title.AutoSize = true;
            Controls.Add(title);
            y += 26;

            Label subtitle = new Label();
            subtitle.Text = "Полная поддержка Apple Magic Mouse в Windows: прокрутка, горизонтальная\nпрокрутка и жесты двумя пальцами. Работает незаметно из трея.";
            subtitle.ForeColor = Color.DimGray;
            subtitle.Location = new Point(16, y);
            subtitle.AutoSize = true;
            Controls.Add(subtitle);
            y += 52;

            _statusLabel = new Label();
            _statusLabel.Location = new Point(16, y);
            _statusLabel.AutoSize = true;
            _statusLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            Controls.Add(_statusLabel);
            y += 30;

            _enabled = AddCheck("Включено (обработка прокрутки и жестов)", y); y += 26;
            _natural = AddCheck("Естественная прокрутка (как на Mac — содержимое идёт за пальцем)", y); y += 26;
            _passthrough = AddCheck("Прокруткой управляет Windows (программа добавляет только жесты)", y); y += 26;
            _hScroll = AddCheck("Свайп двумя пальцами влево/вправо → Назад/Вперёд", y); y += 26;
            _altSwipe = AddCheck("Alt + свайп вверх/вниз → действия, выбранные ниже", y); y += 26;
            _pinch = AddCheck("Щипок для масштаба (два пальца → Ctrl+колесо, только по USB)", y); if (usb) y += 26; else _pinch.Visible = false;
            _smartZoom = AddCheck("Смарт-зум (двойное касание или двойной клик → масштаб)", y); y += 26;
            _tapToClick = AddCheck("Касание одним пальцем = клик (только по USB)", y); if (usb) y += 26; else _tapToClick.Visible = false;
            _twoFingerMiddle = AddCheck("Касание двумя пальцами = средний клик (только по USB)", y); if (usb) y += 26; else _twoFingerMiddle.Visible = false;
            _rightZone = AddCheck("Правая треть поверхности = правый клик (только по USB)", y); if (usb) y += 26; else _rightZone.Visible = false;
            _batteryAlerts = AddCheck("Предупреждать о низком заряде (уведомление в трее)", y); y += 34;
            _smooth = AddCheck("Плавная прокрутка (анимация вместо прыжков по 3 строки)", y); y += 26;
            _momentum = AddCheck("Инерция (быстрый взмах — быстрее прокрутка, страница докатывается)", y); y += 34;
            _smooth.CheckedChanged += delegate { _momentum.Enabled = _smooth.Checked; };

            Label sensLabel = new Label();
            sensLabel.Text = "Скорость прокрутки:";
            sensLabel.Location = new Point(16, y + 8);
            sensLabel.AutoSize = true;
            Controls.Add(sensLabel);

            _sensitivity = new TrackBar();
            _sensitivity.Minimum = 1;
            _sensitivity.Maximum = 10;
            _sensitivity.TickFrequency = 1;
            _sensitivity.Location = new Point(150, y);
            _sensitivity.Width = 200;
            _sensitivity.TickStyle = TickStyle.BottomRight;
            _sensitivity.ValueChanged += delegate { _sensValue.Text = _sensitivity.Value.ToString(); };
            Controls.Add(_sensitivity);

            _sensValue = new Label();
            _sensValue.Location = new Point(356, y + 8);
            _sensValue.AutoSize = true;
            Controls.Add(_sensValue);
            y += 46;

            Label pinchSensLabel = new Label();
            pinchSensLabel.Text = "Скорость щипка:";
            pinchSensLabel.Location = new Point(16, y + 8);
            pinchSensLabel.AutoSize = true;
            Controls.Add(pinchSensLabel);

            _pinchSensitivity = new TrackBar();
            _pinchSensitivity.Minimum = 1;
            _pinchSensitivity.Maximum = 10;
            _pinchSensitivity.TickFrequency = 1;
            _pinchSensitivity.Location = new Point(150, y);
            _pinchSensitivity.Width = 200;
            _pinchSensitivity.TickStyle = TickStyle.BottomRight;
            _pinchSensitivity.ValueChanged += delegate { _pinchSensValue.Text = _pinchSensitivity.Value.ToString(); };
            Controls.Add(_pinchSensitivity);

            _pinchSensValue = new Label();
            _pinchSensValue.Location = new Point(356, y + 8);
            _pinchSensValue.AutoSize = true;
            Controls.Add(_pinchSensValue);
            if (usb) y += 46;
            else pinchSensLabel.Visible = _pinchSensitivity.Visible = _pinchSensValue.Visible = false;

            Label cursorLabel = new Label();
            cursorLabel.Text = "Скорость курсора:";
            cursorLabel.Location = new Point(16, y + 8);
            cursorLabel.AutoSize = true;
            Controls.Add(cursorLabel);

            _cursorSpeed = new TrackBar();
            _cursorSpeed.Minimum = PointerSettings.MinSpeed;
            _cursorSpeed.Maximum = PointerSettings.MaxSpeed;
            _cursorSpeed.TickFrequency = 1;
            _cursorSpeed.Location = new Point(150, y);
            _cursorSpeed.Width = 200;
            _cursorSpeed.TickStyle = TickStyle.BottomRight;
            _cursorSpeed.ValueChanged += delegate { _cursorSpeedValue.Text = _cursorSpeed.Value.ToString(); };
            Controls.Add(_cursorSpeed);

            _cursorSpeedValue = new Label();
            _cursorSpeedValue.Location = new Point(356, y + 8);
            _cursorSpeedValue.AutoSize = true;
            Controls.Add(_cursorSpeedValue);
            y += 46;

            _precision = AddCheck("Ускорение указателя («Повышенная точность» в Windows)", y); y += 22;
            Label cursorNote = new Label();
            cursorNote.Text = "Это настройки Windows (Параметры → Мышь), меняются только при сохранении.";
            cursorNote.ForeColor = Color.DimGray;
            cursorNote.Location = new Point(34, y);
            cursorNote.AutoSize = true;
            Controls.Add(cursorNote);
            y += 26;

            Label boostLabel = new Label();
            boostLabel.Text = "Усиление курсора:";
            boostLabel.Location = new Point(16, y + 8);
            boostLabel.AutoSize = true;
            Controls.Add(boostLabel);

            _cursorBoost = new TrackBar();
            _cursorBoost.Minimum = CursorBooster.MinPercent / 10;
            _cursorBoost.Maximum = CursorBooster.MaxPercent / 10;
            _cursorBoost.TickFrequency = 2;
            _cursorBoost.SmallChange = 1;
            _cursorBoost.LargeChange = 2;
            _cursorBoost.Location = new Point(150, y);
            _cursorBoost.Width = 200;
            _cursorBoost.TickStyle = TickStyle.BottomRight;
            _cursorBoost.ValueChanged += delegate {
                int pct = _cursorBoost.Value * 10;
                _cursorBoostValue.Text = pct == 100 ? "выкл" : pct + "%";
                _controller.Settings.CursorBoost = pct;   // live preview; reverted on Cancel
            };
            Controls.Add(_cursorBoost);

            _cursorBoostValue = new Label();
            _cursorBoostValue.Location = new Point(356, y + 8);
            _cursorBoostValue.AutoSize = true;
            Controls.Add(_cursorBoostValue);
            y += 46;

            Label boostNote = new Label();
            boostNote.Text = "Скорость сверх максимума Windows. Действует сразу — поводите мышью.";
            boostNote.ForeColor = Color.DimGray;
            boostNote.Location = new Point(34, y);
            boostNote.AutoSize = true;
            Controls.Add(boostNote);
            y += 34;

            Label gestures = new Label();
            gestures.Text = "Действия свайпов двумя пальцами";
            gestures.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            gestures.Location = new Point(16, y);
            gestures.AutoSize = true;
            Controls.Add(gestures);
            y += 26;

            Label gestureNote = new Label();
            gestureNote.Text = "Влево и вправо — просто свайп двумя пальцами. Вверх и вниз — свайп\n"
                + "с зажатой клавишей Alt, чтобы не путать его с прокруткой.";
            gestureNote.ForeColor = Color.DimGray;
            gestureNote.Location = new Point(16, y);
            gestureNote.AutoSize = true;
            Controls.Add(gestureNote);
            y += 42;

            _swipeLeft = AddComboRow("Свайп влево:", ref y);
            _swipeRight = AddComboRow("Свайп вправо:", ref y);
            _swipeUp = AddComboRow(usb ? "Свайп вверх:" : "Alt + свайп вверх:", ref y);
            _swipeDown = AddComboRow(usb ? "Свайп вниз:" : "Alt + свайп вниз:", ref y);
            y += 8;

            _autoStart = AddCheck("Запускать вместе с Windows", y);
            ClientSize = new Size(ClientSize.Width, y + 44);

            Button saveBtn = new Button();
            saveBtn.Text = "Сохранить";
            saveBtn.Size = new Size(110, 30);
            saveBtn.Location = new Point(ClientSize.Width - 240, ClientSize.Height - 48);
            saveBtn.Click += delegate { Save(); };
            Controls.Add(saveBtn);

            Button cancelBtn = new Button();
            cancelBtn.Text = "Отмена";
            cancelBtn.Size = new Size(90, 30);
            cancelBtn.Location = new Point(ClientSize.Width - 120, ClientSize.Height - 48);
            cancelBtn.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelBtn);
        }

        CheckBox AddCheck(string text, int y) {
            CheckBox cb = new CheckBox();
            cb.Text = text;
            cb.Location = new Point(16, y);
            cb.AutoSize = true;
            Controls.Add(cb);
            return cb;
        }

        ComboBox AddComboRow(string labelText, ref int y) {
            Label l = new Label();
            l.Text = labelText;
            l.Location = new Point(16, y + 4);
            l.AutoSize = true;
            Controls.Add(l);

            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Width = 240;
            cb.Location = new Point(150, y);
            GestureAction[] all = GestureActionNames.All;
            foreach (GestureAction a in all) cb.Items.Add(GestureActionNames.Name(a));
            cb.Tag = all;
            Controls.Add(cb);
            y += 30;
            return cb;
        }

        void LoadValues() {
            Settings s = _controller.Settings;
            _enabled.Checked = s.Enabled;
            _natural.Checked = s.NaturalScroll;
            _passthrough.Checked = s.WindowsScrollPassthrough;
            _hScroll.Checked = s.SwipeFromHorizontalWheel;
            _altSwipe.Checked = s.AltSwipe;
            _smooth.Checked = s.SmoothScroll;
            _momentum.Checked = s.Momentum;
            _momentum.Enabled = s.SmoothScroll;
            _origCursorSpeed = PointerSettings.GetSpeed();
            _origPrecision = PointerSettings.GetEnhancePrecision();
            if (_origCursorSpeed >= PointerSettings.MinSpeed && _origCursorSpeed <= PointerSettings.MaxSpeed) {
                _cursorSpeed.Value = _origCursorSpeed;
            } else {
                _cursorSpeed.Value = PointerSettings.DefaultSpeed;
                _cursorSpeed.Enabled = false;   // could not read: don't offer to change it
            }
            _cursorSpeedValue.Text = _cursorSpeed.Value.ToString();
            _precision.Checked = _origPrecision;
            _origBoost = s.CursorBoost;
            _cursorBoost.Value = Math.Max(_cursorBoost.Minimum, Math.Min(_cursorBoost.Maximum, s.CursorBoost / 10));
            _cursorBoostValue.Text = s.CursorBoost == 100 ? "выкл" : s.CursorBoost + "%";
            _pinch.Checked = s.PinchZoom;
            _smartZoom.Checked = s.SmartZoom;
            _tapToClick.Checked = s.TapToClick;
            _twoFingerMiddle.Checked = s.TwoFingerTapMiddle;
            _rightZone.Checked = s.RightClickZone;
            _batteryAlerts.Checked = s.BatteryAlerts;
            _sensitivity.Value = s.Sensitivity;
            _sensValue.Text = s.Sensitivity.ToString();
            _pinchSensitivity.Value = s.PinchSensitivity;
            _pinchSensValue.Text = s.PinchSensitivity.ToString();
            _autoStart.Checked = s.AutoStart;
            SelectAction(_swipeLeft, s.SwipeLeft);
            SelectAction(_swipeRight, s.SwipeRight);
            SelectAction(_swipeUp, s.SwipeUp);
            SelectAction(_swipeDown, s.SwipeDown);
        }

        static void SelectAction(ComboBox cb, GestureAction action) {
            GestureAction[] all = (GestureAction[])cb.Tag;
            for (int i = 0; i < all.Length; i++) {
                if (all[i] == action) { cb.SelectedIndex = i; return; }
            }
            cb.SelectedIndex = 0;
        }

        static GestureAction SelectedAction(ComboBox cb) {
            GestureAction[] all = (GestureAction[])cb.Tag;
            int i = cb.SelectedIndex;
            if (i < 0 || i >= all.Length) return GestureAction.None;
            return all[i];
        }

        void UpdateStatus() {
            string status = _controller.StatusText;
            bool connected = _controller.IsConnected;
            _statusLabel.Text = status;
            _statusLabel.ForeColor = connected ? Color.ForestGreen : Color.Firebrick;
        }

        void Save() {
            Settings s = _controller.Settings;
            s.Enabled = _enabled.Checked;
            s.NaturalScroll = _natural.Checked;
            s.WindowsScrollPassthrough = _passthrough.Checked;
            s.SwipeFromHorizontalWheel = _hScroll.Checked;
            s.AltSwipe = _altSwipe.Checked;
            s.SmoothScroll = _smooth.Checked;
            s.Momentum = _momentum.Checked;
            s.CursorBoost = _cursorBoost.Value * 10;
            _saved = true;
            // Windows pointer settings: touch them only if the user changed them here.
            if (_cursorSpeed.Enabled && _cursorSpeed.Value != _origCursorSpeed) {
                if (PointerSettings.SetSpeed(_cursorSpeed.Value)) Log.Info("Pointer speed set to " + _cursorSpeed.Value);
                else Log.Warn("Could not set pointer speed");
            }
            if (_precision.Checked != _origPrecision) {
                if (PointerSettings.SetEnhancePrecision(_precision.Checked)) Log.Info("Enhance pointer precision = " + _precision.Checked);
                else Log.Warn("Could not change pointer precision");
            }
            s.PinchZoom = _pinch.Checked;
            s.SmartZoom = _smartZoom.Checked;
            s.TapToClick = _tapToClick.Checked;
            s.TwoFingerTapMiddle = _twoFingerMiddle.Checked;
            s.RightClickZone = _rightZone.Checked;
            s.BatteryAlerts = _batteryAlerts.Checked;
            s.Sensitivity = _sensitivity.Value;
            s.PinchSensitivity = _pinchSensitivity.Value;
            s.SwipeLeft = SelectedAction(_swipeLeft);
            s.SwipeRight = SelectedAction(_swipeRight);
            s.SwipeUp = SelectedAction(_swipeUp);
            s.SwipeDown = SelectedAction(_swipeDown);
            s.AutoStart = _autoStart.Checked;
            s.Save();
            s.ApplyAutoStart();
            s.Reload();
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e) {
            if (!_saved) _controller.Settings.CursorBoost = _origBoost;   // undo the live preview
            if (_statusTimer != null) { try { _statusTimer.Stop(); _statusTimer.Dispose(); } catch { } }
            base.OnFormClosed(e);
        }
    }
}
